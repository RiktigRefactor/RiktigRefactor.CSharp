namespace RiktigRefactor.CSharp.Tool;

public record ExtractMethodArguments(string Workspace, string File, string From, string To, string NewName, bool Apply, bool Json, bool AllowCallerInfoChanges = false, bool AllowDelegateIdentityChanges = false, CommitRequest Commit = CommitRequest.None);
