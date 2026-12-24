using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>
/// Checks that every call passes the same argument for each parameter as before, through the same conversion, and leaves out the same ones.
/// Binding alone does not show it: when parameters have the same type, a call that was missed or changed wrongly still binds to the same function.
/// </summary>
public class ArgumentCheck
{
    readonly RewrittenSolution _rewrite;
    readonly ReorderedFunction _before;
    readonly ReorderedFunction _after;
    readonly ParameterOrder _order;

    ArgumentCheck(RewrittenSolution rewrite, ReorderedFunction before, ReorderedFunction after, ParameterOrder order)
    {
        this._rewrite = rewrite;
        this._before = before;
        this._after = after;
        this._order = order;
    }

    public static async Task<RefusalReason?> FindProblemAsync(RewrittenSolution rewrite, IMethodSymbol function, ParameterOrder order, IReadOnlyList<FunctionCall> oldCalls, CancellationToken cancellationToken)
    {
        var location = SymbolIdentity.PreferredSourceLocation(rewrite.OldSolution, function)!;
        var document = SymbolIdentity.RegularDocumentId(rewrite.OldSolution, location.SourceTree)!;
        if (rewrite.MapOld(document, location.SourceSpan.Start) is not var (newDocument, newStart))
        {
            return Failed(null, "The declaration of the function could not be found after the change.");
        }

        var before = ReorderedFunction.Create(rewrite.OldSolution, function);
        var after = before with { Solution = rewrite.NewSolution, Id = SymbolIdentity.SourceId(function, newDocument, newStart) };
        var (references, refusal) = await FunctionReferences.FindAsync(after, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return refusal;
        }

        var check = new ArgumentCheck(rewrite, before, after, order);
        return check.FindChangedCall(oldCalls, references!.Calls) ?? await check.FindOtherChangeAsync(cancellationToken).ConfigureAwait(false);
    }

    RefusalReason? FindChangedCall(IReadOnlyList<FunctionCall> oldCalls, IReadOnlyList<FunctionCall> newCalls)
    {
        var remaining = newCalls.ToDictionary(call => (call.Document, call.Node.GetLastToken().SpanStart, call.Node.Kind()));
        foreach (var call in oldCalls)
        {
            if (this._rewrite.MapOld(call.Document, call.Node.GetLastToken().SpanStart) is not var (document, start) || !remaining.Remove((document, start, call.Node.Kind()), out var changed))
            {
                return Failed(call.Node, "A call of the function would call something else.");
            }

            var expected = Describe(call, index => index, position => this._rewrite.MapOld(call.Document, position)?.Start);
            var actual = Describe(changed, index => this._order.OldIndexes[index], position => position);
            if (!expected.SequenceEqual(actual, StringComparer.Ordinal))
            {
                return Failed(call.Node, "An argument of this call would reach another parameter, or be converted differently.");
            }
        }

        return remaining.Count == 0
            ? null
            : new RefusalReason(RefusalCodes.BindingWouldChange, "Code that called another function would call the changed one.", Ranges.FromLocation(remaining.Values.First().Node.GetLocation()), null);
    }

    /// <summary>For each parameter, in the old order: how it is passed, and which code passes it.</summary>
    static IEnumerable<string> Describe(FunctionCall call, Func<int, int> oldIndexOf, Func<int, int?> newPositionOf)
    {
        return call.Operations
            .Select(operation => (Index: oldIndexOf(ArgumentPlan.ParameterIndexOf(operation)), operation))
            .OrderBy(pair => pair.Index)
            .Select(pair => $"{pair.Index} {pair.operation.ArgumentKind} {string.Join(',', CodeOf(pair.operation))}");

        IEnumerable<string> CodeOf(IArgumentOperation operation)
            => call.Arguments.Where(argument => call.OperationOf(argument) == operation)
                .Select(argument => $"{newPositionOf(argument.Expression.SpanStart)}-{newPositionOf(argument.Expression.GetLastToken().SpanStart)}");
    }

    /// <summary>Compares everything the compiler chose in the whole solution, with the arguments of the calls in the old order of the parameters.</summary>
    async Task<RefusalReason?> FindOtherChangeAsync(CancellationToken cancellationToken)
        => await DispatchVerifier.FindChangeAsync(this._rewrite.OldSolution, this._rewrite.NewSolution, this._rewrite.MapOld, cancellationToken).ConfigureAwait(false)
            ?? await OperationVerifier.FindChangeAsync(
                this._rewrite.OldSolution,
                this._rewrite.NewSolution,
                this._rewrite.MapOld,
                new OperationDescriber(this._rewrite.OldSolution, this._rewrite.MapOld, operation => DescribeArgument(operation, this._before, index => index)),
                new OperationDescriber(this._rewrite.NewSolution, (document, start) => (document, start), operation => DescribeArgument(operation, this._after, OldIndexOf)),
                operation => Flatten(operation, this._before, index => index),
                operation => Flatten(operation, this._after, OldIndexOf),
                cancellationToken).ConfigureAwait(false)
            ?? await GeneratedFiles.FindEditedAsync(this._rewrite.OldSolution, this._rewrite.NewSolution, RefusalCodes.GeneratedCode, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(this._rewrite.OldSolution, this._rewrite.NewSolution, cancellationToken).ConfigureAwait(false);

    int OldIndexOf(int newIndex) => this._order.OldIndexes[newIndex];

    static IEnumerable<IOperation> Flatten(IOperation operation, ReorderedFunction function, Func<int, int> oldIndexOf)
        => OperationDescriber.Flatten(operation, parent => IsCallOf(parent, function)
            ? parent.ChildOperations.OrderBy(child => child is IArgumentOperation argument ? oldIndexOf(ArgumentPlan.ParameterIndexOf(argument)) : -1)
            : parent.ChildOperations);

    static string? DescribeArgument(IOperation operation, ReorderedFunction function, Func<int, int> oldIndexOf)
        => operation is IArgumentOperation argument && IsCallOf(operation.Parent, function)
            ? $"argument {oldIndexOf(ArgumentPlan.ParameterIndexOf(argument))} {argument.ArgumentKind} {argument.Parameter!.RefKind}"
            : null;

    static bool IsCallOf(IOperation? operation, ReorderedFunction function) => FunctionReferences.CallOf(operation) is var (called, _) && function.Is(called);

    static RefusalReason Failed(SyntaxNode? node, string message)
        => new(RefusalCodes.InternalVerificationFailed, message, node is null ? null : Ranges.FromSpan(node.SyntaxTree, node.Span), "Please report this as a bug.");
}
