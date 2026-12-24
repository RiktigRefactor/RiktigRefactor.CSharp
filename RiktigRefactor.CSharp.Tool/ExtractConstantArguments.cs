namespace RiktigRefactor.CSharp.Tool;

/// <param name="Additional">Further occurrences in the same file, each as <c>line:column-line:column</c>.</param>
public record ExtractConstantArguments(string Workspace, string File, string From, string To, string NewName, IReadOnlyList<string> Additional, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
