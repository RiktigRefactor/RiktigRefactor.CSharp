namespace RiktigRefactor.CSharp.Tool;

public record ReplaceConditionWithKnownValueArguments(string Workspace, string File, string From, string To, bool AllowCallerInfoChanges = false);
