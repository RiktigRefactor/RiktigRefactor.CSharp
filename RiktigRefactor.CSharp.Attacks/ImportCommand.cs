namespace RiktigRefactor.CSharp.Attacks;

/// <summary>Adds the attacks of a pass to the corpus, once what they found is fixed.</summary>
public static class ImportCommand
{
    /// <param name="corpus">The directory of the corpus, with one directory for each refactoring.</param>
    /// <param name="limitations">The attacks, as <c>PROGRAM/ID</c>, that change behavior in a way that is documented as a limitation, and are left out.</param>
    /// <returns>0 if the attacks were added, 1 if one still changes behavior, and 2 if there is nothing to add; only 0 changes the corpus.</returns>
    public static async Task<int> RunAsync(PassDirectory pass, string corpus, IReadOnlyCollection<string> limitations, TextWriter output, CancellationToken cancellationToken)
    {
        var plan = new ImportPlan(pass.Name, corpus, limitations);
        foreach (var (refactoring, files) in pass.FindPrograms())
        {
            await plan.AddAsync(refactoring, files, cancellationToken).ConfigureAwait(false);
        }

        if (plan.StillWrong.Count > 0)
        {
            await output.WriteLineAsync("Nothing was added, because these attacks still change behavior or crash. Fix the refactoring, or pass `--limitation PROGRAM/ID` for a documented limitation:", cancellationToken).ConfigureAwait(false);
            await output.WriteLineAsync(string.Join('\n', plan.StillWrong.Select(result => $"  {result}")), cancellationToken).ConfigureAwait(false);
            return 1;
        }

        foreach (var (path, text) in plan.Additions)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, text, cancellationToken).ConfigureAwait(false);
        }

        await output.WriteLineAsync($"Added {plan.Additions.Count} programs, and left out {plan.LeftOut.Count}.", cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync(string.Join('\n', [.. plan.LeftOut, "For the table in docs/hazards.md:", .. plan.HazardsRows]), cancellationToken).ConfigureAwait(false);
        return plan.Additions.Count == 0 ? 2 : 0;
    }
}
