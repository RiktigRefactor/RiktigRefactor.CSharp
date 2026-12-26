namespace RiktigRefactor.CSharp.Tool;

public record InlineFunctionArguments(string At, bool InlineAll, IReadOnlyDictionary<string, string> NewLocalNames, bool AllowCallerInfoChanges);
