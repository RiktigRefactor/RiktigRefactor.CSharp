using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>The calls of a method, for a refactoring that has to change every one.</summary>
public static class CallSites
{
    /// <returns>Every call, or the reason that a reference is not a call that can be bound exactly.</returns>
    public static async Task<(List<Call>? Calls, string? Problem)> FindAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        var calls = new List<Call>();
        foreach (var reference in await MethodTargets.FindReferenceLocationsAsync(solution, method, cancellationToken).ConfigureAwait(false))
        {
            var root = await reference.SourceTree!.GetRootAsync(cancellationToken).ConfigureAwait(false);
            if (root.FindNode(reference.SourceSpan) is not SimpleNameSyntax name)
            {
                return (null, "A reference to the method is not a call.");
            }

            ExpressionSyntax callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            if (callee.Parent is not InvocationExpressionSyntax invocation || invocation.Expression != callee)
            {
                return (null, "The method is used other than by calling it, such as as a delegate or in `nameof`.");
            }

            var model = (await solution.GetDocument(reference.SourceTree)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            if (model.GetOperation(invocation, cancellationToken) is not IInvocationOperation operation)
            {
                return (null, "A call can't be analyzed.");
            }

            calls.Add(new Call(invocation, operation));
        }

        return (calls, null);
    }

    /// <summary>The argument that a call passes for <paramref name="parameter"/>, or null if the call omits it, spreads it, or passes it by reference.</summary>
    public static ArgumentSyntax? ExplicitArgumentFor(Call call, IParameterSymbol parameter)
    {
        var argument = call.Operation.Arguments.FirstOrDefault(candidate => SymbolEqualityComparer.Default.Equals(candidate.Parameter?.OriginalDefinition, parameter.OriginalDefinition));
        return argument is { ArgumentKind: ArgumentKind.Explicit, Syntax: ArgumentSyntax { RefKindKeyword.RawKind: 0 } syntax } ? syntax : null;
    }

    public record Call(InvocationExpressionSyntax Invocation, IInvocationOperation Operation);
}
