using System.Reflection;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Builds the commit message that the specification describes in commit-message-generation.md.</summary>
public static class CommitMessages
{
    const string Proven = ".";
    const string BehaviorMayChange = "!";

    /// <param name="requestOptions">The options of the request, as <see cref="RefactoringRequest.Options"/> holds them.</param>
    /// <param name="relativeFile">The file that the command was given, relative to the workspace's directory, using <c>/</c>.</param>
    /// <param name="warnings">The warnings of the result, which tell what the change relied on and what it may break.</param>
    public static CommitMessage Build(CommitDescription description, IReadOnlyDictionary<string, object> requestOptions, string relativeFile, int editedFileCount, IReadOnlyList<Warning> warnings)
        => Build([new AppliedRefactoring(description, requestOptions, relativeFile, warnings)], editedFileCount);

    /// <summary>One message for the refactorings of a batch, with a <c>Refactor:</c> trailer for each.</summary>
    public static CommitMessage Build(IReadOnlyList<AppliedRefactoring> applied, int editedFileCount)
    {
        var warnings = applied.SelectMany(refactoring => refactoring.Warnings).ToList();
        var kinds = warnings.Select(warning => warning.Code).Distinct().Order(StringComparer.Ordinal).Select(WarningKinds.Of).ToList();
        var options = applied.SelectMany(refactoring => refactoring.Warnings.Select(warning => OptionThatAllowed(warning, refactoring.Options))).OfType<string>().Distinct().Order(StringComparer.Ordinal).ToList();
        var codes = kinds.Where(kind => kind.MeansThatSomethingMayBreak).Select(kind => kind.Code).ToList();

        // Almost every change to a public declaration has this warning, and it says nothing about the code of the workspace.
        var onlyOutsideMayBreak = options.Count == 0 && codes is [WarningCodes.VisibleOutsideWorkspace];
        var isProven = onlyOutsideMayBreak || options.Count + codes.Count == 0;
        var titles = string.Join(", ", applied.Select(refactoring => TitleOf(refactoring.Description.Name)).Distinct());
        var prefix = $"{(isProven ? Proven : BehaviorMayChange)} {(applied.All(refactoring => refactoring.Description.ChangesOnlyComments) ? "c" : "r")} ";
        var subject = prefix + (applied is [var only] ? only.Description.Subject : $"{applied.Count} refactorings: {titles}");
        var summary = $"{titles} in {editedFileCount} {(editedFileCount == 1 ? "file" : "files")}.";
        var body = isProven ? $"Behavior-preserving {summary}" : $"{summary}\nBehavior may change: {WhyBehaviorMayChange(options, codes)}.";
        body += onlyOutsideMayBreak ? $"\nCode outside the workspace may be affected: warned {WarningCodes.VisibleOutsideWorkspace}." : string.Empty;
        body += kinds.Any(kind => kind.Code == WarningCodes.ToolMayReadComment) ? $"\nOther tools may be affected: warned {WarningCodes.ToolMayReadComment}." : string.Empty;
        return new CommitMessage(subject, body, $"{string.Concat(applied.Select(refactoring => TrailerOf(refactoring) + "\n"))}Refactor-Tool: riktig-cs {Version()}");
    }

    static string TrailerOf(AppliedRefactoring refactoring)
    {
        // The experimental opt-in changes no edit, so whoever replays the refactoring gives it anew.
        var replayed = refactoring.Options.Where(option => option.Key != RefactoringDefinition.Experimental).ToDictionary();
        var options = replayed.Count == 0 ? string.Empty : $" {TrailerOptions.ToJson(replayed)}";
        return $"Refactor: {refactoring.Description.Name} csharp {refactoring.RelativeFile}:{refactoring.Description.Location}{options}";
    }

    /// <summary>The option for one kind of use, when the request gave that one and not the option for all of them.</summary>
    static string? OptionThatAllowed(Warning warning, IReadOnlyDictionary<string, object> requestOptions)
    {
        var forAll = WarningKinds.Of(warning.Code).AllowedBy;
        return warning.AllowedBy is { } narrow && requestOptions.GetValueOrDefault(narrow) is true && requestOptions.GetValueOrDefault(forAll!) is not true ? narrow : forAll;
    }

    static string WhyBehaviorMayChange(List<string> options, List<string> codes)
    {
        List<string> reasons = [];
        if (options.Count > 0)
        {
            reasons.Add($"relied on {string.Join(", ", options)}");
        }

        if (codes.Count > 0)
        {
            reasons.Add($"warned {string.Join(", ", codes)}");
        }

        return string.Join("; ", reasons);
    }

    /// <summary>The refactoring's name as the documentation writes it, such as <c>Replace Parameter with Value</c> for <c>replace-parameter-with-value</c>.</summary>
    static string TitleOf(string commandName)
        => commandName switch
        {
            "extract-iife" => "Extract IIFE",
            "split-and-condition" => "Split And-Condition",
            _ => string.Join(' ', commandName.Split('-').Select(word => word is "from" or "into" or "to" or "with" ? word : char.ToUpperInvariant(word[0]) + word[1..])),
        };

    static string Version()
    {
        var version = typeof(CommitMessages).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
        return version.Split('+')[0];
    }
}
