using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>Remove Comment: deletes one whole comment, and proves that the program stays the same.</summary>
public static class RemoveCommentRefactoring
{
    /// <param name="selection">Exactly one whole comment; whitespace at either end does not matter.</param>
    public static Task<RefactoringResult> RemoveAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selection,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Remove Comment", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : CommentChange.RunAsync(solution, documentId, selection, null, allowCallerInfoChanges, cancellationToken);
}
