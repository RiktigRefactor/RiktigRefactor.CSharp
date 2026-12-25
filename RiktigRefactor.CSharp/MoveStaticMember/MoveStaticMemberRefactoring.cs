using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Move Static Member: moves a static method, field, property, event or constant to another type, and updates every reference.
/// </summary>
public static class MoveStaticMemberRefactoring
{
    /// <summary>Compiler errors that mean the moved member collides with a declaration in the target, or that something can't be accessed from its new place.</summary>
    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0102"] = RefusalCodes.ConflictingDeclaration,
        ["CS0111"] = RefusalCodes.ConflictingDeclaration,
        ["CS0542"] = RefusalCodes.ConflictingDeclaration,
        ["CS0122"] = RefusalCodes.Inaccessible,
        ["CS0271"] = RefusalCodes.Inaccessible,
        ["CS0272"] = RefusalCodes.Inaccessible,
        ["CS1540"] = RefusalCodes.Inaccessible,
    };

    /// <param name="target">The destination type's namespace-qualified name, such as <c>Shop.Pricing</c>.</param>
    /// <param name="createTarget">True to create the target as a static class in a file of its own, next to the member's, if no type has its name.</param>
    /// <param name="allowCallerInfoChanges">True to make the move, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> MoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string target,
        bool widenAccessibility = false,
        bool createTarget = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => MoveInOneCopyAsync(separated, copies[0], position, target, widenAccessibility, createTarget, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> MoveInOneCopyAsync(Solution solution, DocumentId documentId, int position, string target, bool widenAccessibility, bool createTarget, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var unsupportedWorkspace = await InterceptorLocations.FindAsync(solution, cancellationToken).ConfigureAwait(false);
        if (unsupportedWorkspace is not null)
        {
            return RefactoringResult.Refuse(unsupportedWorkspace);
        }

        var (plan, refusal) = await MoveStaticMemberPlanner.PlanAsync(solution, documentId, position, target, checkPreconditions: true, widenAccessibility, createTarget, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        if (plan!.DelegateIdentityChange is { } identityRefusal)
        {
            return RefactoringResult.Refuse(identityRefusal);
        }

        var result = await RewriteAndVerify.RunStrictlyAsync(
            solution,
            plan.Edits,
            plan.CreatedDocuments,
            (name, _) => plan.ReplacedQualifiers.Any(replaced => replaced.Span.Contains(name.Span) && solution.GetDocumentId(name.SyntaxTree) == replaced.Document),
            RefusalCodesForErrors,
            allowCallerInfoChanges,
            cancellationToken).ConfigureAwait(false);
        if (result.Status == RefactoringStatus.Success)
        {
            return (result with { Warnings = [.. plan.Warnings, .. result.Warnings] })
                .WithWarnings(FrameworkUse.FindWarnings(plan.Member))
                .WithWarnings(OutsideVisibility.FindWarnings([plan.Member], "where its uses are not updated, and would no longer find it in the type it was in"));
        }

        if (!widenAccessibility && result.Reasons is [{ Code: RefusalCodes.Inaccessible } reason])
        {
            return RefactoringResult.Refuse(reason with { Suggestion = "Widen accessibility as part of the move (`--widen-accessibility`)." });
        }

        return result;
    }
}
