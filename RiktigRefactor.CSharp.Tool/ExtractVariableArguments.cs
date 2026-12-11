namespace RiktigRefactor.CSharp.Tool;

public record ExtractVariableArguments(string Workspace, string File, string From, string To, string NewName, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
