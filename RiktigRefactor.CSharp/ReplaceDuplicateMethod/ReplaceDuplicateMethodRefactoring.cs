using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>
/// Replace duplicate method with call: given two methods that are identical after binding, retargets every reference from the duplicate to the method to keep, and deletes the duplicate.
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

    public static async Task<RefactoringResult> ReplaceAsync(
        Solution solution,
        DocumentId keepDocumentId,
        int keepPosition,
        DocumentId duplicateDocumentId,
        int duplicatePosition,
        bool widenAccessibility = false,
        CancellationToken cancellationToken = default)
    {
        var (plan, refusal) = await ReplaceDuplicateMethodPlanner.PlanAsync(solution, keepDocumentId, keepPosition, duplicateDocumentId, duplicatePosition, checkPreconditions: true, widenAccessibility, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var result = await RewriteAndVerify.RunAsync(
            solution,
            plan!.Edits,
            (name, _) => plan.RemovedNames.Any(removed => removed.Span.Contains(name.Identifier.Span) && solution.GetDocumentId(name.SyntaxTree) == removed.Document),
            RefusalCodesForErrors,
            allowCallerInfoChanges: false,
            cancellationToken).ConfigureAwait(false);
        if (result.Status == RefactoringStatus.Success)
        {
            return result with { Warnings = plan.Warnings };
        }

        if (!widenAccessibility && result.Reasons is [{ Code: RefusalCodes.Inaccessible } reason])
        {
            return RefactoringResult.Refuse(reason with { Suggestion = "Widen the kept method's accessibility as part of the change (`--widen-accessibility`)." });
        }

        return result;
    }
}
