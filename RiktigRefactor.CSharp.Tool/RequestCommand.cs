namespace RiktigRefactor.CSharp.Tool;

/// <summary>Runs a request of the shared protocol that is given as JSON.</summary>
public static class RequestCommand
{
    public const string Name = "request";

    /// <param name="source">The file with the request, or <c>-</c> for standard input.</param>
    public static Task<int> RunAsync(
        string source,
        bool apply,
        bool json,
        CommitRequest commit,
        TextWriter standardOutput,
        TextWriter standardError,
        CancellationToken cancellationToken)
        => RefactoringCommand.ReportingErrorsAsync(
            async () =>
            {
                var text = source == "-"
                    ? await Console.In.ReadToEndAsync(cancellationToken).ConfigureAwait(false)
                    : await File.ReadAllTextAsync(source, cancellationToken).ConfigureAwait(false);
                var request = RequestParser.Parse(text);
                var outcome = await RequestRunner.RunAsync(request, apply, commit, cancellationToken).ConfigureAwait(false);
                var spelledAsInRequest = outcome with { Result = OptionSpelling.AsInRequests(outcome.Result, RefactoringCatalog.Find(request.Refactoring)!) };
                return await RefactoringCommand.WriteAsync(spelledAsInRequest, json, standardOutput, standardError, cancellationToken).ConfigureAwait(false);
            },
            standardError);
}
