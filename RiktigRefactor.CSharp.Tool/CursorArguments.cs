namespace RiktigRefactor.CSharp.Tool;

/// <summary>The options of a refactoring that takes a cursor position and nothing else.</summary>
public record CursorArguments(string Workspace, string File, string At, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
