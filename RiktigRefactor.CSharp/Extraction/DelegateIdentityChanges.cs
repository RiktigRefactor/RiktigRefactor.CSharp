using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Refuses, or lets through with a warning, as <c>allowDelegateIdentityChanges</c> says, the changes after which only the reference identity of a delegate, or of its <c>Target</c>, could change,
/// while <c>==</c>, <c>Equals</c> and unsubscribing an event give the same answers as before.
/// The checks in <see cref="DelegateCaches"/> and <see cref="MoveStaticMember.SharedDelegates"/> find these: delegates made from the same lambda or method group still have the same method, and a <c>Target</c> that is the same object for both, or null.
/// </summary>
public class DelegateIdentityChanges(bool isAllowed)
{
    public const string Suggestion = "Allow the reference identity of delegates to change (`--allow-delegate-identity-changes`).";

    readonly List<RefusalReason> _allowed = [];

    /// <summary>Gets <paramref name="change"/> to refuse, or null when the caller allows it, which is then remembered for a warning.</summary>
    public RefusalReason? RefuseUnlessAllowed(RefusalReason? change)
    {
        if (change is null || !isAllowed)
        {
            return change;
        }

        this._allowed.Add(change);
        return null;
    }

    /// <summary>Adds a warning at the selection for each allowed change, if <paramref name="result"/> succeeded.</summary>
    public RefactoringResult Warn(RefactoringResult result, FileRange selection)
        => result.Status == RefactoringStatus.Success && this._allowed.Count > 0
            ? result with { Warnings = [.. result.Warnings, .. this._allowed.Select(change => new Warning(WarningCodes.DelegateIdentityChanged, change.Message, selection))] }
            : result;
}
