using System.Reflection;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Builds the commit message that the specification describes in commit-message-generation.md.</summary>
public static class CommitMessages
{
    const string NotationPrefix = ". r ";

    /// <param name="relativeFile">The file that the command was given, relative to the workspace's directory, using <c>/</c>.</param>
    public static CommitMessage Build(CommitDescription description, string relativeFile, int editedFileCount)
    {
        var subject = NotationPrefix + description.Subject;
        var name = description.Name.Replace('-', ' ');
        var body = $"Behavior-preserving {name} in {editedFileCount} {(editedFileCount == 1 ? "file" : "files")}.";
        var options = description.Options.Length == 0 ? string.Empty : $" {description.Options}";
        var trailer = $"Refactor: {description.Name} csharp {relativeFile}:{description.Location}{options}\nRefactor-Tool: riktig-cs {Version()}";
        return new CommitMessage(subject, body, trailer);
    }

    static string Version()
    {
        var version = typeof(CommitMessages).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
        return version.Split('+')[0];
    }
}
