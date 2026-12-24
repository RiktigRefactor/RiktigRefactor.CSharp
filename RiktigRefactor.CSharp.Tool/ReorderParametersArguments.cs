namespace RiktigRefactor.CSharp.Tool;

/// <param name="Parameters">The names of all the parameters, in the new order.</param>
public record ReorderParametersArguments(string Workspace, string File, string At, IReadOnlyList<string> Parameters, bool Apply, bool Json, bool AllowEvaluationOrderChanges = false, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
