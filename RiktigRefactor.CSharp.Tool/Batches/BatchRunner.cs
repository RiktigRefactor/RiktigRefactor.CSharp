using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>The one way the command line and the MCP server run a batch: loads the workspace once, and applies all edits or none, unless the caller wants as many as possible.</summary>
public static class BatchRunner
{
    /// <exception cref="ArgumentException">An action is a mistake.</exception>
    public static async Task<(BatchResult Result, Outcome Outcome)> RunAsync(string workspace, IReadOnlyList<BatchAction> actions, bool isBestEffort, bool apply, bool describesCommit, CancellationToken cancellationToken)
    {
        BatchResult? batch = null;
        var workspaceRoot = RefactoringCommand.WorkspaceRootOf(workspace);
        var outcome = await RefactoringCommand.ExecuteAsync(
            workspace,
            async (solution, token) =>
            {
                batch = await RunAsync(solution, workspaceRoot, actions, isBestEffort, describesCommit, token).ConfigureAwait(false);
                return batch.IsRefused ? new Prepared(null, null, batch.Combined) : new Prepared(solution.Projects.SelectMany(project => project.Documents).First(), AlreadyRun(batch.Combined), null);
            },
            apply,
            CommitRequest.None,
            cancellationToken).ConfigureAwait(false);
        if (outcome.Result.Status == RefactoringStatus.Refused && !batch!.IsRefused)
        {
            // The files can't be written, whatever the actions are.
            batch = new BatchResult(outcome.Result, [.. batch.Actions.Select(action => action.Result.Status == RefactoringStatus.Success ? action with { Result = outcome.Result } : action)], null);
        }

        return (batch!, outcome);
    }

    static RunnableRefactoring AlreadyRun(RefactoringResult result)
        => new((_, _, _) => Task.FromResult(result), (_, _, _) => throw new InvalidOperationException("A batch describes its own commit."));

    static async Task<BatchResult> RunAsync(Solution solution, string workspaceRoot, IReadOnlyList<BatchAction> actions, bool isBestEffort, bool describesCommit, CancellationToken cancellationToken)
    {
        var run = new BatchRun(solution, actions, cancellationToken);
        var results = await run.RunAsync().ConfigureAwait(false);
        if (run.AppliedActions.Count == 0 || (!isBestEffort && run.AppliedActions.Count < actions.Count))
        {
            return new BatchResult(new RefactoringResult(RefactoringStatus.Refused, [], [], []), results, null);
        }

        var warnings = run.AppliedActions.SelectMany(index => results[index].Result.Warnings).Distinct();
        var combined = new RefactoringResult(RefactoringStatus.Success, run.Edits, [.. warnings], []) { NewSolution = run.Solution };
        var commit = describesCommit ? await DescribeAsync(run, results, workspaceRoot, cancellationToken).ConfigureAwait(false) : null;
        return new BatchResult(combined, results, commit);
    }

    static async Task<CommitMessage> DescribeAsync(BatchRun run, IReadOnlyList<ActionResult> results, string workspaceRoot, CancellationToken cancellationToken)
    {
        var applied = new List<AppliedRefactoring>();
        foreach (var index in run.AppliedActions)
        {
            var prepared = run.PreparedAlone(index);
            var document = prepared.Document!;
            var description = await prepared.Runnable!.Describe(document, await document.GetTextAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
            var file = RelativeTo(workspaceRoot, document);
            applied.Add(new AppliedRefactoring(description, prepared.TrailerOptions, file, results[index].Result.Warnings));
        }

        return CommitMessages.Build(applied, run.Edits.Select(edit => edit.File).Distinct().Count());
    }

    private static string RelativeTo(string workspaceRoot, Document document) => Path.GetRelativePath(workspaceRoot, document.FilePath!).Replace('\\', '/');
}
