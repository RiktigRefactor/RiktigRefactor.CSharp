using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MakeMethodStatic;

/// <summary>
/// Make Method Static: turns an instance method into a static method on the same type, with the receiver as a new first parameter, and rewrites every call.
/// </summary>
public static class MakeMethodStaticRefactoring
{
    /// <summary>Compiler errors that mean the new signature collides with an existing declaration.</summary>
    static readonly Dictionary<string, string> RefusalCodesForErrors = new[] { "CS0100", "CS0111", "CS0128", "CS0136", "CS0412" }
        .ToDictionary(id => id, _ => RefusalCodes.ConflictingDeclaration, StringComparer.Ordinal);

    /// <param name="receiverName">The name of the new receiver parameter, or null for the type's name in camel case.</param>
    /// <param name="allowCallerInfoChanges">True to make the change, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> MakeStaticAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string? receiverName = null,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Make Method Static", experimental) is { } notAllowed)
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
            (separated, copies) => MakeStaticInOneCopyAsync(separated, copies[0], position, receiverName, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> MakeStaticInOneCopyAsync(Solution solution, DocumentId documentId, int position, string? receiverName, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var (plan, refusal) = await MakeMethodStaticPlanner.PlanAsync(solution, documentId, position, receiverName, checkPreconditions: true, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var result = await RewriteAndVerify.RunAsync(solution, plan!.Edits, (name, model) => IsCallTo(plan.Method, name, model), RefusalCodesForErrors, allowCallerInfoChanges, RewriteAndVerify.DispatchChecks, cancellationToken).ConfigureAwait(false);
        return result
            .WithWarnings(FrameworkUse.FindWarnings(plan.Method))
            .WithWarnings(OutsideVisibility.FindWarnings([plan.Method], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }

    static bool IsCallTo(IMethodSymbol method, SimpleNameSyntax name, SemanticModel model)
        => model.GetSymbolInfo(name).Symbol is IMethodSymbol called && SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(called), method);
}
