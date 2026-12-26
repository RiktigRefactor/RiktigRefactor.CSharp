namespace RiktigRefactor.CSharp.Tool;

/// <param name="Additional">Further occurrences in the same file, each as <c>line:column-line:column</c>.</param>
/// <param name="All">Whether to replace every occurrence in the function.</param>
public record ExtractVariableArguments(string Workspace, string File, string From, string To, string NewName, bool Apply, bool Json, bool AllowCallerInfoChanges = false, CommitRequest Commit = CommitRequest.None, IReadOnlyList<string>? Additional = null, bool All = false, bool AllowFewerEvaluations = false);
