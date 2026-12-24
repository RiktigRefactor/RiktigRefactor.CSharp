using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds code that looks members up by name at run time.</summary>
public static class DynamicAccess
{
    /// <summary>
    /// Refuses when a dynamically bound member access, call or named argument uses one of <paramref name="names"/>.
    /// Those bind by name at run time, so a change to which members have the name could break them, or make them bind to another member.
    /// </summary>
    /// <param name="names">Names of members, as `ISymbol.Name` has them, so a constructor is `.ctor` and an indexer `this[]`.</param>
    public static async Task<RefusalReason?> FindAsync(
        Solution solution,
        IReadOnlyList<string> names,
        CancellationToken cancellationToken)
        => (await FindAllAsync(solution, names, cancellationToken).ConfigureAwait(false)) is [var use, ..]
            ? new RefusalReason(RefusalCodes.DynamicAccessPossible, use.Message, use.Location, null)
            : null;

    /// <summary>A warning for each such use, for a refactoring that the caller allows to change what the names mean when the program runs.</summary>
    public static async Task<IReadOnlyList<Warning>> FindAllAsync(Solution solution, IReadOnlyList<string> names, CancellationToken cancellationToken)
    {
        var uses = new List<SyntaxNode>();
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var candidates = root?.DescendantNodes().Where(node => IsBindingByName(node, names)).ToList() ?? [];
            if (candidates.Count > 0)
            {
                var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
                uses.AddRange(candidates.Where(node => IsBoundDynamically(model!, node, cancellationToken)));
            }
        }

        var described = string.Join(" or ", names.Select(name => $"`{name}`"));
        return [.. uses.Select(use => new Warning(WarningCodes.DynamicAccess, $"A dynamically bound expression uses {described}, which binds by name at run time and can't be verified.", Ranges.FromSpan(use.SyntaxTree, use.Span)))];
    }

    static bool IsBindingByName(SyntaxNode node, IReadOnlyList<string> names) => node switch
    {
        MemberAccessExpressionSyntax access => names.Contains(access.Name.Identifier.ValueText),
        MemberBindingExpressionSyntax binding => names.Contains(binding.Name.Identifier.ValueText),
        InvocationExpressionSyntax { Expression: SimpleNameSyntax invoked } => names.Contains(invoked.Identifier.ValueText),
        ArgumentSyntax { NameColon: { } nameColon } => names.Contains(nameColon.Name.Identifier.ValueText),
        BaseObjectCreationExpressionSyntax => names.Contains(WellKnownMemberNames.InstanceConstructorName),
        ElementAccessExpressionSyntax => names.Contains("this[]"),
        _ => false,
    };

    static bool IsBoundDynamically(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken)
    {
        return node switch
        {
            MemberAccessExpressionSyntax access => IsDynamic(model, access.Expression, cancellationToken) || IsDynamicOperation(model, access.Parent, cancellationToken),
            MemberBindingExpressionSyntax binding => IsDynamic(model, ConditionalReceiver(binding), cancellationToken) || IsDynamicOperation(model, binding.Parent, cancellationToken),
            BaseObjectCreationExpressionSyntax or ElementAccessExpressionSyntax => IsDynamicOperation(model, node, cancellationToken),
            InvocationExpressionSyntax invocation => IsDynamicOperation(model, invocation, cancellationToken),
            ArgumentSyntax { Parent: BaseArgumentListSyntax list } => IsDynamicOperation(model, list.Parent, cancellationToken) || list.Arguments.Any(argument => IsDynamic(model, argument.Expression, cancellationToken)),
            _ => false,
        };
    }

    /// <summary>True for a call, creation or indexer access that is bound at run time, which is also the case when only its receiver or only an argument is dynamic.</summary>
    static bool IsDynamicOperation(SemanticModel model, SyntaxNode? node, CancellationToken cancellationToken)
        => node is not null && model.GetOperation(node, cancellationToken)?.Kind is OperationKind.DynamicInvocation or OperationKind.DynamicObjectCreation or OperationKind.DynamicIndexerAccess;

    static ExpressionSyntax? ConditionalReceiver(MemberBindingExpressionSyntax binding)
        => binding.Ancestors().OfType<ConditionalAccessExpressionSyntax>().FirstOrDefault()?.Expression;

    static bool IsDynamic(SemanticModel model, ExpressionSyntax? expression, CancellationToken cancellationToken)
        => expression is not null && model.GetTypeInfo(expression, cancellationToken).Type?.TypeKind == TypeKind.Dynamic;
}
