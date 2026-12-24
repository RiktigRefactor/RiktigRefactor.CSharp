using System.Reflection;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Builds the commit message that the specification describes in commit-message-generation.md.</summary>
public static class CommitMessages
{
    const string ProvenPrefix = ". r ";
    const string PrefixWhenBehaviorMayChange = "! r ";

    /// <param name="requestOptions">The options of the request, as <see cref="RefactoringRequest.Options"/> holds them.</param>
    /// <param name="relativeFile">The file that the command was given, relative to the workspace's directory, using <c>/</c>.</param>
    /// <param name="allowOptionsReliedOn">The <c>allow…</c> options, as the protocol spells them, without which the refactoring would have been refused.</param>
    public static CommitMessage Build(CommitDescription description, IReadOnlyDictionary<string, object> requestOptions, string relativeFile, int editedFileCount, IReadOnlyList<string> allowOptionsReliedOn)
    {
        var isProven = allowOptionsReliedOn.Count == 0;
        var subject = (isProven ? ProvenPrefix : PrefixWhenBehaviorMayChange) + description.Subject;
        var summary = $"{TitleOf(description.Name)} in {editedFileCount} {(editedFileCount == 1 ? "file" : "files")}.";
        var body = isProven ? $"Behavior-preserving {summary}" : $"{summary}\nBehavior may change: relied on {string.Join(", ", allowOptionsReliedOn)}.";
        // The experimental opt-in changes no edit, so whoever replays the refactoring gives it anew.
        var replayed = requestOptions.Where(option => option.Key != RefactoringDefinition.Experimental).ToDictionary();
        var options = replayed.Count == 0 ? string.Empty : $" {TrailerOptions.ToJson(replayed)}";
        var trailer = $"Refactor: {description.Name} csharp {relativeFile}:{description.Location}{options}\nRefactor-Tool: riktig-cs {Version()}";
        return new CommitMessage(subject, body, trailer);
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
