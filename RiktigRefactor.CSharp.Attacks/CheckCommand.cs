namespace RiktigRefactor.CSharp.Attacks;

/// <summary>Tries every attack of a pass, and writes the verdicts; an attacker runs it after each batch of programs.</summary>
public static class CheckCommand
{
    static readonly TimeSpan LongestRun = TimeSpan.FromSeconds(20);

    /// <returns>0 if every attack held, 1 if one changed what its program does or crashed the refactoring, and 2 if there is nothing to try.</returns>
    public static async Task<int> RunAsync(PassDirectory pass, string filter, TextWriter output, CancellationToken cancellationToken)
    {
        var programs = pass.FindPrograms(filter).ToList();
        if (programs.Count == 0)
        {
            await output.WriteLineAsync($"No programs in {Path.Combine(pass.Path, "corpus")}.", cancellationToken).ConfigureAwait(false);
            return 2;
        }

        var foundSomething = false;
        foreach (var (refactoring, files) in programs)
        {
            var results = await TryAllAsync(refactoring, files, output, cancellationToken).ConfigureAwait(false);
            if (filter.Length == 0)
            {
                await File.WriteAllLinesAsync(pass.Verdicts(refactoring), results.Select(result => result.ToString()), cancellationToken).ConfigureAwait(false);
            }

            await WriteDetailsAsync(pass, refactoring, results, cancellationToken).ConfigureAwait(false);
            await output.WriteLineAsync(Summarize(refactoring, results), cancellationToken).ConfigureAwait(false);
            foundSomething |= results.Any(result => result is { Problem: not null, IsUnusableProgram: false });
        }

        return foundSomething ? 1 : 0;
    }

    /// <summary>The number of attacks with each verdict, and the attacks to look at.</summary>
    public static string Summarize(AttackedRefactoring refactoring, IReadOnlyList<AttackResult> results)
    {
        var counts = results
            .GroupBy(result => result.IsUnusableProgram ? "unusable program" : result.Verdict)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => $"  {group.Count(),5} {group.Key}");
        var toLookAt = results
            .Where(result => result.Problem is not null || result.Verdict.Contains("internal-verification-failed", StringComparison.Ordinal))
            .Select(result => $"  {result}");
        return string.Join('\n', [$"{refactoring.Title}: {results.Count(result => !result.IsUnusableProgram)} attacks", .. counts, "To look at:", .. toLookAt.DefaultIfEmpty("  nothing")]);
    }

    /// <summary>An attack's program runs in this process, so if it ends the process, that is reported.</summary>
    static async Task<IReadOnlyList<AttackResult>> TryAllAsync(AttackedRefactoring refactoring, IReadOnlyList<string> files, TextWriter output, CancellationToken cancellationToken)
    {
        var runner = new AttackRunner(refactoring, LongestRun, runsOriginalTwice: true);
        void ReportRunning(object? sender, EventArgs arguments) => output.WriteLine($"The process ended early; one of these programs did it: {string.Join(", ", runner.Running)}.");
        AppDomain.CurrentDomain.ProcessExit += ReportRunning;
        try
        {
            return await runner.TryAllAsync(files, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            AppDomain.CurrentDomain.ProcessExit -= ReportRunning;
        }
    }

    static async Task WriteDetailsAsync(PassDirectory pass, AttackedRefactoring refactoring, IReadOnlyList<AttackResult> results, CancellationToken cancellationToken)
    {
        var directory = Path.Combine(pass.Details, refactoring.Name);
        Directory.CreateDirectory(directory);
        foreach (var result in results)
        {
            var file = Path.Combine(directory, $"{result.Program}.{result.Attack}.txt");
            File.Delete(file);
            if (result.Problem is { } problem)
            {
                var filesAfter = result.FilesAfter?.Select(after => $"//// FILE {after.Key}\n{after.Value}") ?? [];
                await File.WriteAllTextAsync(file, string.Join('\n', [result.ToString(), problem, .. filesAfter]), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
