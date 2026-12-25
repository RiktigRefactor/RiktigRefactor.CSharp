using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ConvertToInstanceMethod;

/// <summary>
/// Convert Static Method to Instance Method: turns a static method into an instance method on the type of one of its parameters, which becomes <c>this</c>.
/// </summary>
public static class ConvertToInstanceMethodRefactoring
{
    /// <summary>Compiler errors that mean the method collides with a declaration in its new type, or that something can't be accessed from its new place.</summary>
    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0111"] = RefusalCodes.ConflictingDeclaration,
        ["CS0102"] = RefusalCodes.ConflictingDeclaration,
        ["CS0122"] = RefusalCodes.Inaccessible,
        ["CS0271"] = RefusalCodes.Inaccessible,
        ["CS0272"] = RefusalCodes.Inaccessible,
    };

    /// <param name="receiverName">The name of the parameter that becomes the receiver.</param>
    /// <param name="allowCallerInfoChanges">True to make the change, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> MoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string receiverName,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Convert Static Method to Instance Method", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => MoveInOneCopyAsync(separated, copies[0], position, receiverName, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> MoveInOneCopyAsync(Solution solution, DocumentId documentId, int position, string receiverName, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var (plan, refusal) = await ConvertToInstanceMethodPlanner.PlanAsync(solution, documentId, position, receiverName, checkPreconditions: true, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var result = await RewriteAndVerify.RunAsync(
            solution,
            plan!.Edits,
            (name, _) => plan.DeletedSpans.Any(deleted => deleted.Span.Contains(name.Span) && solution.GetDocumentId(name.SyntaxTree) == deleted.Document),
            RefusalCodesForErrors,
            allowCallerInfoChanges,
            RewriteAndVerify.DispatchChecks,
            cancellationToken).ConfigureAwait(false);
        return result
            .WithWarnings(FrameworkUse.FindWarnings(plan.Method, plan.ReceiverType))
            .WithWarnings(OutsideVisibility.FindWarnings([plan.Method], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }
}
