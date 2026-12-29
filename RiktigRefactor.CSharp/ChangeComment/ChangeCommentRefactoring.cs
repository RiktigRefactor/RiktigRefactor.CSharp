using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>Change Comment: replaces one whole comment with another one, and proves that the program stays the same.</summary>
public static class ChangeCommentRefactoring
{
    /// <param name="selection">Exactly one whole comment; whitespace at either end does not matter.</param>
    /// <param name="newText">The new comment with its delimiters, on one line or several.</param>
    public static Task<RefactoringResult> ChangeAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selection,
        string newText,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Change Comment", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : CommentChange.RunAsync(solution, documentId, selection, newText, allowCallerInfoChanges, cancellationToken);
}
