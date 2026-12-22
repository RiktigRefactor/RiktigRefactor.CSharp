namespace RiktigRefactor.CSharp.Tool;

public record MoveStaticMemberArguments(string Workspace, string File, string At, string Target, bool Apply, bool Json, bool WidenAccessibility = false, bool CreateTarget = false, bool AllowCallerInfoChanges = false, bool AllowDelegateIdentityChanges = false, CommitRequest Commit = CommitRequest.None);
