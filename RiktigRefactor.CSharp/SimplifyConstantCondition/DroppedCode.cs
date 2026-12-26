using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.SimplifyConstantCondition;

/// <summary>
/// Finds what code that never runs still does for the code around it, by being there:
/// it can make its function an iterator, give a lambda its type, keep a field in a type, or decide which object a delegate belongs to.
/// </summary>
public static class DroppedCode
{
    public static RefusalReason? FindProblem(SemanticModel model, StatementSyntax ifStatement, StatementSyntax dropped, CancellationToken cancellationToken)
    {
        var function = ifStatement.Ancestors().First(node => IsFunction(node) || node is CompilationUnitSyntax);
        var member = ifStatement.Ancestors().OfType<MemberDeclarationSyntax>().First();
        return FindOnlyYield(function, dropped)
            ?? FindReturnThatGivesType(function, dropped)
            ?? FindOnlyUseOfField(model, member, dropped, cancellationToken)
            ?? FindDelegate(model, member, dropped, cancellationToken);
    }

    static bool IsFunction(SyntaxNode node) => node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax;

    static IEnumerable<SyntaxNode> OwnCode(SyntaxNode function) => function.DescendantNodesAndSelf(node => node == function || !IsFunction(node));

    /// <summary>Without any `yield`, a function that returns a sequence runs when it is called, and not when the sequence is read.</summary>
    static RefusalReason? FindOnlyYield(SyntaxNode function, StatementSyntax dropped)
    {
        if (OwnCode(dropped).FirstOrDefault(node => node is YieldStatementSyntax) is not { } yielding)
        {
            return null;
        }

        var hasOther = OwnCode(function).Any(node => node is YieldStatementSyntax && !dropped.Contains(node));
        return hasOther && !function.ContainsDirectives
            ? null
            : CursorContext.RefuseAt(yielding, RefusalCodes.UnsupportedConstruct, "This `yield` never runs, but it may be the only one that makes the function an iterator, in some configuration.");
    }

    /// <summary>The compiler infers the type of a lambda, and that of the `Main` of top-level statements, from every `return` in it.</summary>
    static RefusalReason? FindReturnThatGivesType(SyntaxNode function, StatementSyntax dropped)
        => function is AnonymousFunctionExpressionSyntax or CompilationUnitSyntax && OwnCode(dropped).FirstOrDefault(node => node is ReturnStatementSyntax { Expression: not null }) is { } returning
            ? CursorContext.RefuseAt(returning, RefusalCodes.UnsupportedConstruct, "This `return` never runs, but the compiler infers from it what the function returns.")
            : null;

    /// <summary>A type has a field for a parameter of its primary constructor that a member uses, and for a property that uses `field`; a struct is compared by its fields.</summary>
    static RefusalReason? FindOnlyUseOfField(SemanticModel model, MemberDeclarationSyntax member, StatementSyntax dropped, CancellationToken cancellationToken)
    {
        if (member.Parent is not TypeDeclarationSyntax type)
        {
            return null;
        }

        var staying = type.DescendantNodes().Where(node => !dropped.Contains(node) && !IsOnlyNamed(node)).ToList();
        foreach (var node in dropped.DescendantNodes().Where(node => !IsOnlyNamed(node)))
        {
            if (node is FieldExpressionSyntax && !staying.Any(other => other is FieldExpressionSyntax && member.Contains(other)))
            {
                return CursorContext.RefuseAt(node, RefusalCodes.UnsupportedConstruct, "This code never runs, but its `field` is the only one of the property, which has a field only because of it.");
            }

            if (node is IdentifierNameSyntax name
                && model.GetSymbolInfo(name, cancellationToken).Symbol is IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor } constructor } parameter
                && constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) is TypeDeclarationSyntax
                && !staying.OfType<IdentifierNameSyntax>().Any(other => other.Identifier.ValueText == name.Identifier.ValueText && IsInBody(other) && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(other, cancellationToken).Symbol, parameter)))
            {
                return CursorContext.RefuseAt(name, RefusalCodes.CapturedVariable, $"This code never runs, but the type may have a field for the parameter `{name}` only because of it.");
            }
        }

        return null;
    }

    /// <summary>`nameof` makes a string of the name, and uses nothing that has it.</summary>
    static bool IsOnlyNamed(SyntaxNode node)
        => node.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).Any(ancestor => ancestor is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } });

    /// <summary>An initializer uses a parameter of the primary constructor without keeping it in a field.</summary>
    static bool IsInBody(SyntaxNode node) => node.Ancestors().Any(ancestor => ancestor is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or PropertyDeclarationSyntax { ExpressionBody: not null });

    static RefusalReason? FindDelegate(SemanticModel model, MemberDeclarationSyntax member, StatementSyntax dropped, CancellationToken cancellationToken)
        => (LostCaptures.FindDelegate(model, member is GlobalStatementSyntax ? member.Parent! : member, [dropped], null, cancellationToken)
            ?? LostCaptures.FindDelegateSharingThis(model, member, dropped.Span, cancellationToken)) is { } function
            ? CursorContext.RefuseAt(function, RefusalCodes.MethodIdentityObservable, "Which delegates of this function are equal depends on what the code that never runs captures.")
            : null;
}
