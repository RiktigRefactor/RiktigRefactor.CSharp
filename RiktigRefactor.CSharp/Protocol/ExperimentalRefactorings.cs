namespace RiktigRefactor.CSharp.Protocol;

/// <summary>Keeps refactorings that don't meet the specification's bar from running unless the caller opts in.</summary>
public static class ExperimentalRefactorings
{
    /// <summary>The refusal of a refactoring that is experimental, or null when the caller allows it. It lifts no other refusal.</summary>
    /// <param name="refactoring">The refactoring's name, or the command that runs it.</param>
    /// <param name="isAllowed">The value of the option <c>experimental</c>.</param>
    /// <param name="option">The option as the interface spells it.</param>
    public static RefactoringResult? FindRefusal(string refactoring, bool isAllowed, string option = "experimental")
        => isAllowed
            ? null
            : RefactoringResult.Refuse(
                RefusalCodes.ExperimentalRefactoring,
                $"`{refactoring}` is experimental: it has not been shown to keep behavior in every case it accepts.",
                suggestion: $"Pass `{option}` to run it anyway, and review the change.");
}
