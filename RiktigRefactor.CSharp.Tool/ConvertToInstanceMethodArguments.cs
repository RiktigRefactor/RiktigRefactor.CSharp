namespace RiktigRefactor.CSharp.Tool;

public record ConvertToInstanceMethodArguments(string Workspace, string File, string At, string Receiver, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
