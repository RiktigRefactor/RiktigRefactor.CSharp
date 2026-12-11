namespace RiktigRefactor.CSharp.Tool;

/// <param name="Parameters">The names of the contiguous parameters to group.</param>
public record ExtractObjectArguments(string Workspace, string File, string At, IReadOnlyList<string> Parameters, string TypeName, string? ParameterName, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None);
