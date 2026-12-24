using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>Refactors a file that several projects compile, such as a file of a project with several target frameworks, which is loaded as a project for each.</summary>
public static class EveryProject
{
    /// <summary>
    /// Refactors in the document and in every other project's copy of its file, and refuses unless all succeed with the same edits.
    /// The code can mean something else in each project, so the change must be safe, and the same, in all.
    /// </summary>
    /// <param name="refactorInDocument">Refactors in one document, changing no other. The solution it is given has the other copies as files of their own, which stay as they are.</param>
    public static async Task<RefactoringResult> RefactorAsync(Solution solution, DocumentId documentId, Func<Solution, DocumentId, Task<RefactoringResult>> refactorInDocument, CancellationToken cancellationToken)
    {
        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        var copies = solution.GetDocument(documentId)?.GetLinkedDocumentIds() ?? [];
        var result = await refactorInDocument(WithoutLinks(solution, copies), documentId).ConfigureAwait(false);
        foreach (var copy in copies)
        {
            if (result.Status != RefactoringStatus.Success)
            {
                return result;
            }

            var inCopy = await refactorInDocument(WithoutLinks(solution, copies.Where(other => other != copy).Append(documentId)), copy).ConfigureAwait(false);
            if (inCopy.Status != RefactoringStatus.Success)
            {
                return inCopy;
            }

            if (!result.Edits.SequenceEqual(inCopy.Edits))
            {
                return RefactoringResult.Refuse(RefusalCodes.BindingWouldChange, "The file is shared by several projects, and would have to be changed differently in each.");
            }

            result = result with { Warnings = [.. result.Warnings.Union(inCopy.Warnings)] };
        }

        return copies.IsEmpty || result.Status != RefactoringStatus.Success
            ? result
            : result with { NewSolution = await WithTextInEveryProjectAsync(solution, [documentId, .. copies], result.NewSolution!.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false) };
    }

    static Solution WithoutLinks(Solution solution, IEnumerable<DocumentId> copies)
        => copies.Aggregate(solution, (unlinked, copy) => unlinked.WithDocumentFilePath(copy, null));

    static async Task<Solution> WithTextInEveryProjectAsync(Solution solution, IEnumerable<DocumentId> copies, Document changed, CancellationToken cancellationToken)
    {
        var text = await changed.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return copies.Aggregate(solution, (current, copy) => current.WithDocumentText(copy, text));
    }
}
