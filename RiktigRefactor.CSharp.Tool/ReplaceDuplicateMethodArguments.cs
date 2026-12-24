namespace RiktigRefactor.CSharp.Tool;

/// <param name="File">The file with the duplicate, the method to remove.</param>
/// <param name="At">The duplicate's position.</param>
/// <param name="KeepFile">The file with the method to keep, or null for the duplicate's file.</param>
/// <param name="KeepAt">The position of the method to keep.</param>
public record ReplaceDuplicateMethodArguments(string Workspace, string File, string At, string? KeepFile, string KeepAt, bool Apply, bool Json, bool WidenAccessibility = false, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None)
{
    /// <summary>Gets <c>--keep-file</c> as the commit message writes it: as the request wrote it, or null when it left it out.</summary>
    public string? KeepFileAsRequested { get; init; } = KeepFile;
}
