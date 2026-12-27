namespace RiktigRefactor.CSharp.Tool;

public record IntroduceParameterArguments(string Workspace, string File, string From, string To, string NewName, bool UseDefaultValue = false, bool AllowCallerInfoChanges = false);
