using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks that the compiler makes the same choices for all the code of a solution after a change that only renames or moves declarations.
/// The binding verifiers compare names; this also compares what has no name in the source (see <see cref="OperationDescriber"/>).
/// </summary>
public static class OperationVerifier
{
    /// <param name="map">Where an original token is now, by its start; null if it is gone.</param>
    /// <param name="compareStrings">False when constant strings may change by design.</param>
    public static Task<RefusalReason?> FindChangeAsync(
        Solution oldSolution,
        Solution newSolution,
        Func<DocumentId, int, (DocumentId Document, int Start)?> map,
        bool compareStrings,
        CancellationToken cancellationToken)
        => FindChangeAsync(
            oldSolution,
            newSolution,
            map,
            new OperationDescriber(oldSolution, map, compareStrings: compareStrings),
            new OperationDescriber(newSolution, (document, start) => (document, start), compareStrings: compareStrings),
            OperationDescriber.Flatten,
            OperationDescriber.Flatten,
            cancellationToken);

    /// <summary>For a change that gives some operations other parts, or another order, which the describers and the ways to list the operations take away.</summary>
    /// <param name="map">Where an original token is now, by its start; null if it is gone.</param>
    public static async Task<RefusalReason?> FindChangeAsync(
        Solution oldSolution,
        Solution newSolution,
        Func<DocumentId, int, (DocumentId Document, int Start)?> map,
        OperationDescriber before,
        OperationDescriber after,
        Func<IOperation, IEnumerable<IOperation>> flattenOld,
        Func<IOperation, IEnumerable<IOperation>> flattenNew,
        CancellationToken cancellationToken)
    {
        foreach (var oldDocument in oldSolution.Projects.SelectMany(project => project.Documents))
        {
            var oldModel = (await oldDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            foreach (var oldRoot in OperationDescriber.Roots(oldModel, cancellationToken))
            {
                var newRoot = await FindNewRootAsync(newSolution, oldDocument.Id, oldRoot, map, cancellationToken).ConfigureAwait(false);
                if (newRoot is null)
                {
                    return Changed(oldRoot);
                }

                if (FindFirstDifference(flattenOld(oldRoot), flattenNew(newRoot), before, after) is { } different)
                {
                    return Changed(different);
                }
            }
        }

        return null;
    }

    /// <returns>The first operation of <paramref name="oldOperations"/> that has no equal counterpart, the last one if there are more new operations, or null.</returns>
    public static IOperation? FindFirstDifference(IEnumerable<IOperation> oldOperations, IEnumerable<IOperation> newOperations, OperationDescriber before, OperationDescriber after)
    {
        using var remaining = newOperations.GetEnumerator();
        IOperation? last = null;
        foreach (var oldOperation in oldOperations)
        {
            last = oldOperation;
            if (!remaining.MoveNext() || before.Describe(oldOperation) != after.Describe(remaining.Current))
            {
                return oldOperation;
            }
        }

        return remaining.MoveNext() ? last ?? remaining.Current : null;
    }

    /// <summary>A change can write a qualifier before the first token of a piece of code, but the last token survives, so it identifies the code.</summary>
    static async Task<IOperation?> FindNewRootAsync(Solution newSolution, DocumentId oldDocument, IOperation oldRoot, Func<DocumentId, int, (DocumentId Document, int Start)?> map, CancellationToken cancellationToken)
    {
        if (oldRoot.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.CompilationUnitSyntax)
        {
            var sameDocument = (await newSolution.GetDocument(oldDocument)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            return sameDocument.GetOperation(await sameDocument.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false), cancellationToken);
        }

        if (map(oldDocument, oldRoot.Syntax.GetLastToken().SpanStart) is not var (document, start))
        {
            return null;
        }

        var model = (await newSolution.GetDocument(document)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var lastToken = root.FindToken(start);
        return lastToken.Parent!.AncestorsAndSelf()
            .Where(node => node.RawKind == oldRoot.Syntax.RawKind && node.GetLastToken() == lastToken)
            .Select(node => model.GetOperation(node, cancellationToken))
            .FirstOrDefault(operation => operation is not null && OperationDescriber.IsRoot(operation));
    }

    public static RefusalReason Changed(IOperation operation)
    {
        var text = operation.Syntax.ToString().Trim();
        var shown = CutAtSixty(text);
        return new RefusalReason(
            RefusalCodes.BindingWouldChange,
            $"The compiler would choose a different constructor, operator, conversion, constant or member for `{shown}`.",
            Ranges.FromSpan(operation.Syntax.SyntaxTree, operation.Syntax.Span),
            null);
    }

    private static string CutAtSixty(string text) => text.Length <= 60 ? text : text[..60] + "...";
}
