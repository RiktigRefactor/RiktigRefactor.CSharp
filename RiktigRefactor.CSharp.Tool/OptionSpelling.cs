using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Spells options in suggestions as the caller writes them: the library names the flags of the command line, and a request has the names of the protocol.</summary>
public static class OptionSpelling
{
    /// <summary>Returns <paramref name="result"/> with <c>allowDynamicAccess</c> in place of <c>--allow-dynamic-access</c> in its suggestions, and the like for the other options of <paramref name="definition"/>.</summary>
    public static RefactoringResult AsInRequests(RefactoringResult result, RefactoringDefinition definition)
        => result with { Reasons = [.. result.Reasons.Select(reason => reason with { Suggestion = AsInRequests(reason.Suggestion, definition) })] };

    static string? AsInRequests(string? suggestion, RefactoringDefinition definition)
        => definition.AllOptions.Aggregate(suggestion, (text, option) => text?.Replace($"`{CommandLineRefactorings.FlagOf(option.Name)}`", $"`{option.Name}`", StringComparison.Ordinal));
}
