using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>`riktig-cs batch`: runs the requests in a file together.</summary>
public static class BatchCommand
{
    public const string Name = "batch";

    public static Task<int> RunAsync(BatchArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.ReportingErrorsAsync(
            async () =>
            {
                if (arguments.Commit == CommitRequest.Commit)
                {
                    var refusal = RefactoringResult.Refuse(RefusalCodes.CommitUnsupportedForBatch, "`--commit` is not supported with `batch`.", suggestion: "Use `--apply` with `--commit-message`, and commit the changes yourself.");
                    await RefactoringCommand.WriteRefusalAsync(refusal, arguments.Json, standardOutput, standardError).ConfigureAwait(false);
                    return RefactoringCommand.ExitRefused;
                }

                var text = arguments.Source == "-"
                    ? await Console.In.ReadToEndAsync(cancellationToken).ConfigureAwait(false)
                    : await File.ReadAllTextAsync(arguments.Source, cancellationToken).ConfigureAwait(false);
                var workspace = arguments.Workspace ?? (await DefaultWorkspace.FindAsync(Directory.GetCurrentDirectory(), cancellationToken).ConfigureAwait(false)).Path;
                var actions = BatchParser.ParseLines(text, workspace, arguments.IsExperimentalAllowed);
                var (result, outcome) = await BatchRunner.RunAsync(workspace, actions, arguments.IsBestEffort, arguments.Apply, arguments.Commit == CommitRequest.MessageOnly, cancellationToken).ConfigureAwait(false);
                if (arguments.Json)
                {
                    await standardOutput.WriteLineAsync(result.ToJson(outcome.WorkspaceRoot)).ConfigureAwait(false);
                }
                else
                {
                    foreach (var refused in result.Actions.Where(action => action.Result.Status == RefactoringStatus.Refused))
                    {
                        await standardError.WriteLineAsync($"Line {refused.Action.Line}, {refused.Action.Definition.Name}:").ConfigureAwait(false);
                        await RefactoringCommand.WriteRefusalAsync(OptionSpelling.AsInRequests(refused.Result, refused.Action.Definition), json: false, standardOutput, standardError).ConfigureAwait(false);
                    }

                    if (!result.IsRefused)
                    {
                        await RefactoringCommand.WriteAsync(outcome with { Result = outcome.Result with { Commit = result.Commit } }, json: false, standardOutput, standardError, cancellationToken).ConfigureAwait(false);
                    }
                }

                return result.IsRefused || result.IsPartial ? RefactoringCommand.ExitRefused : RefactoringCommand.ExitSuccess;
            },
            standardError);
}
