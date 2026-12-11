namespace RiktigRefactor.CSharp.Tool;

public record MakeMethodStaticArguments(string Workspace, string File, string At, string? ReceiverName, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
