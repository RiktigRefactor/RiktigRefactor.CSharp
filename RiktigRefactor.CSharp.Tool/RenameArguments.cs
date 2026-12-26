namespace RiktigRefactor.CSharp.Tool;

public record RenameArguments(string Workspace, string File, string At, string NewName, bool Apply, bool Json, bool AllowDynamicAccess = false, bool AllowNameTextChanges = false, CommitRequest Commit = CommitRequest.None, bool AllowDynamicBindingAccess = false, bool AllowReflectionAccess = false);
