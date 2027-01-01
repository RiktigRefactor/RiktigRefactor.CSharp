using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Recognizes code that may change a value that flows with the execution, such as an <c>AsyncLocal</c> or the current culture.
/// Every use of one that is not plainly a read counts.
/// </summary>
public static class AmbientWrites
{
    static readonly HashSet<string> Properties =
    [
        with(StringComparer.Ordinal),
        "System.Threading.AsyncLocal<T>.Value",
        "System.Globalization.CultureInfo.CurrentCulture", "System.Globalization.CultureInfo.CurrentUICulture",
        "System.Threading.Thread.CurrentCulture", "System.Threading.Thread.CurrentUICulture", "System.Threading.Thread.CurrentPrincipal",
        "System.Diagnostics.Activity.Current", "System.Transactions.Transaction.Current", "System.Web.HttpContext.Current",
        "Microsoft.AspNetCore.Http.IHttpContextAccessor.HttpContext", "Microsoft.AspNetCore.Http.HttpContextAccessor.HttpContext",
    ];

    static readonly HashSet<string> Methods =
    [
        with(StringComparer.Ordinal),
        "System.Threading.SynchronizationContext.SetSynchronizationContext",
        "System.Threading.ExecutionContext.SuppressFlow", "System.Threading.ExecutionContext.RestoreFlow", "System.Threading.ExecutionContext.Restore",
        "System.Threading.AsyncFlowControl.Undo", "System.Threading.AsyncFlowControl.Dispose",
        "System.Diagnostics.Activity.Start", "System.Diagnostics.Activity.Stop", "System.Diagnostics.Activity.Dispose",
        "System.Transactions.TransactionScope.Dispose",
        "System.Runtime.Remoting.Messaging.CallContext.LogicalSetData", "System.Runtime.Remoting.Messaging.CallContext.SetData", "System.Runtime.Remoting.Messaging.CallContext.FreeNamedDataSlot",
    ];

    /// <summary>Methods of logging and tracing libraries whose result ends what they begin when it is disposed.</summary>
    static readonly HashSet<string> NamesOfMethodsThatBeginScopes = [with(StringComparer.Ordinal), "BeginScope", "StartActivity", "PushProperty", "PushProperties", "PushScope", "PushNestedState"];

    static readonly HashSet<string> TypesThatAreScopes = [with(StringComparer.Ordinal), "System.Transactions.TransactionScope", "System.Diagnostics.Activity", "System.Threading.AsyncFlowControl"];

    static readonly HashSet<string> NamesOfProperties = [.. Properties.Select(LastPart)];

    static readonly HashSet<string> NamesOfMethods = [.. Methods.Select(LastPart), .. NamesOfMethodsThatBeginScopes];

    /// <summary>Methods whose names say little: they count only where the workspace names a type that has them.</summary>
    static readonly HashSet<string> CommonNames = [with(StringComparer.Ordinal), "Start", "Stop", "Dispose", "Undo", "Restore"];

    static readonly HashSet<string> TypesWithCommonNames = [with(StringComparer.Ordinal), "Activity", "ActivitySource", "StartActivity", "TransactionScope", "ExecutionContext", "AsyncFlowControl", "SuppressFlow"];

    /// <summary>True if some code of the workspace may write such a value.</summary>
    public static async Task<bool> AreInWorkspaceAsync(Solution solution, CancellationToken cancellationToken)
    {
        var candidates = new List<(Document Document, SyntaxNode Node, bool IsCommon)>();
        var hasTypesWithCommonNames = false;
        foreach (var project in solution.Projects)
        {
            foreach (var document in await project.GetDocumentsWithGeneratedAsync(cancellationToken).ConfigureAwait(false))
            {
                if (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is not { } root)
                {
                    continue;
                }

                foreach (var token in root.DescendantTokens().Where(token => token.IsKind(SyntaxKind.IdentifierToken)))
                {
                    hasTypesWithCommonNames |= TypesWithCommonNames.Contains(token.ValueText);
                    if (token.Parent is SimpleNameSyntax name && MayBeWrite(name))
                    {
                        candidates.Add((document, name, CommonNames.Contains(name.Identifier.ValueText)));
                    }
                }
            }
        }

        foreach (var (document, node, isCommon) in candidates.Where(candidate => !candidate.IsCommon || hasTypesWithCommonNames))
        {
            var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            if (IsAmbient(node, model, cancellationToken))
            {
                return true;
            }
        }

        return false;
    }

    static bool MayBeWrite(SimpleNameSyntax name)
    {
        var text = name.Identifier.ValueText;
        return text == "TransactionScope" || NamesOfMethods.Contains(text) || (NamesOfProperties.Contains(text) && !IsPlainlyRead(WholeAccess(name)));
    }

    static bool IsAmbient(SyntaxNode node, SemanticModel model, CancellationToken cancellationToken)
    {
        var info = model.GetSymbolInfo(node, cancellationToken);
        return new[] { info.Symbol }.Concat(info.CandidateSymbols).Any(symbol => symbol switch
        {
            IPropertySymbol property => Properties.Contains(NameOf(property)),
            IMethodSymbol { MethodKind: MethodKind.Constructor } constructor => TypesThatAreScopes.Contains(constructor.ContainingType.ToDisplayString()),
            IMethodSymbol method => Methods.Contains(NameOf(method)) || NamesOfMethodsThatBeginScopes.Contains(method.Name),
            ITypeSymbol type => TypesThatAreScopes.Contains(type.ToDisplayString()),
            _ => false,
        });
    }

    /// <summary>True if the operation itself changes such a value.</summary>
    /// <param name="mayBeginScopes">Whether a scope that a `using` ends is no change: it is not one for the caller of the function that has the `using`.</param>
    public static bool IsWrite(IOperation operation, bool mayBeginScopes) => operation switch
    {
        IPropertyReferenceOperation { Property: { } property } => Properties.Contains(NameOf(property)) && !(operation.Syntax is ExpressionSyntax expression && IsPlainlyRead(WholeAccess(expression))),
        IInvocationOperation { TargetMethod: { } method } => Methods.Contains(NameOf(method)) || (NamesOfMethodsThatBeginScopes.Contains(method.Name) && !(mayBeginScopes && IsEndedByUsing(operation))),
        IObjectCreationOperation { Type: { } type } => type.ToDisplayString() == "System.Transactions.TransactionScope" && !(mayBeginScopes && IsEndedByUsing(operation)),
        IMethodReferenceOperation { Method: { } method } => Methods.Contains(NameOf(method)) || NamesOfMethodsThatBeginScopes.Contains(method.Name),
        IUsingOperation use => EndsScope(use.Resources, mayBeginScopes),
        IUsingDeclarationOperation use => EndsScope(use.DeclarationGroup, mayBeginScopes),
        _ => false,
    };

    /// <summary>A `using` can end a scope that something else began.</summary>
    static bool EndsScope(IOperation resources, bool mayBeginScopes)
        => ResourcesOf(resources).Any(resource => resource.Type is { } type && TypesThatAreScopes.Contains(type.ToDisplayString())
            && !(mayBeginScopes && WithoutConversions(resource) is IObjectCreationOperation or IInvocationOperation));

    /// <summary>The values that a `using` disposes.</summary>
    public static IEnumerable<IOperation> ResourcesOf(IOperation resources)
        => resources is IVariableDeclarationGroupOperation group
            ? group.Declarations.SelectMany(declaration => declaration.Declarators).Select(declarator => (declarator.Initializer ?? (declarator.Parent as IVariableDeclarationOperation)?.Initializer)?.Value).OfType<IOperation>()
            : [resources];

    static IOperation WithoutConversions(IOperation operation) => operation is IConversionOperation conversion ? WithoutConversions(conversion.Operand) : operation;

    static bool IsEndedByUsing(IOperation operation)
    {
        var holder = operation.Parent;
        while (holder is IConversionOperation or IParenthesizedOperation or IVariableInitializerOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation)
        {
            holder = holder.Parent;
        }

        return holder is IUsingOperation or IUsingDeclarationOperation;
    }

    static ExpressionSyntax WholeAccess(ExpressionSyntax expression) => expression.Parent switch
    {
        MemberAccessExpressionSyntax access when access.Name == expression => WholeAccess(access),
        MemberBindingExpressionSyntax binding => WholeAccess(binding),
        ConditionalAccessExpressionSyntax conditional when conditional.WhenNotNull == expression => WholeAccess(conditional),
        ParenthesizedExpressionSyntax parenthesized => WholeAccess(parenthesized),
        PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed => WholeAccess(suppressed),
        _ => expression,
    };

    /// <summary>True for the places where only the value is used. Any other, also one that a new version of the language adds, is not known to be one.</summary>
    static bool IsPlainlyRead(ExpressionSyntax expression) => expression.Parent switch
    {
        MemberAccessExpressionSyntax or ConditionalAccessExpressionSyntax or ElementAccessExpressionSyntax or InvocationExpressionSyntax => true,
        ArgumentSyntax { Parent: TupleExpressionSyntax tuple } => IsPlainlyRead(tuple),
        ArgumentSyntax argument => argument.RefKindKeyword.IsKind(SyntaxKind.None),
        AssignmentExpressionSyntax assignment => assignment.Right == expression && !IsMemberName(assignment, expression),
        ParenthesizedExpressionSyntax parenthesized => IsPlainlyRead(parenthesized),
        BinaryExpressionSyntax or ConditionalExpressionSyntax or CastExpressionSyntax or AwaitExpressionSyntax or IsPatternExpressionSyntax or SwitchExpressionSyntax or SwitchExpressionArmSyntax or ThrowExpressionSyntax => true,
        PrefixUnaryExpressionSyntax prefix => prefix.Kind() is SyntaxKind.LogicalNotExpression or SyntaxKind.UnaryMinusExpression or SyntaxKind.UnaryPlusExpression or SyntaxKind.BitwiseNotExpression,
        EqualsValueClauseSyntax or ReturnStatementSyntax or ArrowExpressionClauseSyntax or InterpolationSyntax or LambdaExpressionSyntax or ThrowStatementSyntax or YieldStatementSyntax => true,
        IfStatementSyntax or WhileStatementSyntax or DoStatementSyntax or SwitchStatementSyntax or LockStatementSyntax => true,
        CommonForEachStatementSyntax loop => loop.Expression == expression,
        InitializerExpressionSyntax or ExpressionElementSyntax or AnonymousObjectMemberDeclaratorSyntax or SubpatternSyntax or NameColonSyntax or ExpressionColonSyntax => true,
        _ => false,
    };

    static bool IsMemberName(AssignmentExpressionSyntax assignment, ExpressionSyntax expression) => assignment.Left == expression;

    static string NameOf(ISymbol member) => $"{member.OriginalDefinition.ContainingType?.ToDisplayString()}.{member.Name}";

    static string LastPart(string name) => name[(name.LastIndexOf('.') + 1)..];
}
