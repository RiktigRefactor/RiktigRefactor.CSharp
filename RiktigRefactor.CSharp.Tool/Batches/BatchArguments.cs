namespace RiktigRefactor.CSharp.Tool.Batches;

/// <param name="Source">The file with one request per line, or <c>-</c> for standard input.</param>
/// <param name="IsExperimentalAllowed">Whether every action has the option <c>experimental</c>.</param>
public record BatchArguments(string? Workspace, string Source, bool IsBestEffort, bool IsExperimentalAllowed, bool Apply, bool Json, CommitRequest Commit);
