using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>
/// Replace Duplicate Method with Call: given two methods that are identical after binding, retargets every reference from the duplicate to the method to keep, and deletes the duplicate.
/// </summary>
public static class ReplaceDuplicateMethodRefactoring
{
    /// <summary>Compiler errors that mean a retargeted reference can't access the kept method.</summary>
    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0122"] = RefusalCodes.Inaccessible,
        ["CS0271"] = RefusalCodes.Inaccessible,
        ["CS0272"] = RefusalCodes.Inaccessible,
        ["CS1540"] = RefusalCodes.Inaccessible,
    };

    /// <param name="allowCallerInfoChanges">True to make the change, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> ReplaceAsync(
        Solution solution,
        DocumentId keepDocumentId,
        int keepPosition,
        DocumentId duplicateDocumentId,
        int duplicatePosition,
        bool widenAccessibility = false,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Replace Duplicate Method with Call", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [keepDocumentId, duplicateDocumentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [keepDocumentId, duplicateDocumentId],
            (separated, copies) => ReplaceInOneCopyAsync(separated, copies[0], keepPosition, copies[1], duplicatePosition, widenAccessibility, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> ReplaceInOneCopyAsync(Solution solution, DocumentId keepDocumentId, int keepPosition, DocumentId duplicateDocumentId, int duplicatePosition, bool widenAccessibility, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var (plan, refusal) = await ReplaceDuplicateMethodPlanner.PlanAsync(solution, keepDocumentId, keepPosition, duplicateDocumentId, duplicatePosition, checkPreconditions: true, widenAccessibility, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var result = await RewriteAndVerify.RunAsync(
            solution,
            plan!.Edits,
            [],
            (name, _) => plan.RemovedNames.Any(removed => removed.Span.Contains(name.Identifier.Span) && solution.GetDocumentId(name.SyntaxTree) == removed.Document),
            RefusalCodesForErrors,
            allowCallerInfoChanges,
            plan.CallerInfoChangesInDuplicate,
            cancellationToken).ConfigureAwait(false);
        if (result.Status == RefactoringStatus.Success)
        {
            return result with { Warnings = [.. plan.Warnings, .. result.Warnings] };
        }

        if (!widenAccessibility && result.Reasons is [{ Code: RefusalCodes.Inaccessible } reason])
        {
            return RefactoringResult.Refuse(reason with { Suggestion = "Widen the kept method's accessibility as part of the change (`--widen-accessibility`)." });
        }

        return result;
    }
}
