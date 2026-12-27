using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>One of the values that a function returns as a tuple.</summary>
/// <param name="Index">Its place in the tuple.</param>
/// <param name="Name">What the function or the caller at the cursor calls it.</param>
public record ReturnedValue(IMethodSymbol Function, int Index, string Name)
{
    /// <returns>The value that the cursor is on, in a <c>return</c> of the function, or where a caller receives it.</returns>
    public static ReturnedValue? Find(SemanticModel model, int position, CancellationToken cancellationToken)
    {
        var root = model.SyntaxTree.GetRoot(cancellationToken);
        var token = root.FindToken(position);
        return FindInReturn(model, token, cancellationToken) ?? FindInCaller(model, token, cancellationToken);
    }

    /// <summary>The function whose body the node is in, unless that is a lambda.</summary>
    public static SyntaxNode? FunctionAround(SyntaxNode node)
        => node.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax) is { } around and not AnonymousFunctionExpressionSyntax ? around : null;

    static ReturnedValue? FindInReturn(SemanticModel model, SyntaxToken token, CancellationToken cancellationToken)
    {
        var element = token.Parent?.AncestorsAndSelf().OfType<ArgumentSyntax>().LastOrDefault(argument => argument.Parent is TupleExpressionSyntax { Parent: ReturnStatementSyntax });
        return element?.Parent is TupleExpressionSyntax tuple && FunctionAround(tuple) is { } declaration && model.GetDeclaredSymbol(declaration, cancellationToken) is IMethodSymbol function
            ? new ReturnedValue(function, tuple.Arguments.IndexOf(element), element.Expression.ToString())
            : null;
    }

    static ReturnedValue? FindInCaller(SemanticModel model, SyntaxToken token, CancellationToken cancellationToken)
    {
        var assignment = token.Parent?.AncestorsAndSelf().OfType<AssignmentExpressionSyntax>().FirstOrDefault(candidate => candidate.Left.Span.Contains(token.Span));
        if (assignment is null || model.GetSymbolInfo(assignment.Right, cancellationToken).Symbol is not IMethodSymbol function)
        {
            return null;
        }

        var targets = ReceivedValues.TargetsOf(assignment.Left);
        var index = targets.ToList().FindIndex(target => target.Span.Contains(token.Span));
        return index < 0 ? null : new ReturnedValue((IMethodSymbol)SymbolIdentity.Normalize(function), index, token.ValueText);
    }
}
