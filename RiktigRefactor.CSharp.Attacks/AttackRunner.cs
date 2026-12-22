using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>Tries attacks, and compares what each program does before and after.</summary>
/// <param name="longestRun">How long a program may take; one that takes longer counts as not ending.</param>
/// <param name="runsOriginalTwice">Whether to find programs that do something else each time.</param>
public class AttackRunner(AttackedRefactoring refactoring, TimeSpan longestRun, bool runsOriginalTwice)
{
    const string DidNotEnd = "did not end in time";

    readonly ConcurrentDictionary<string, bool> _running = new(StringComparer.Ordinal);

    /// <summary>Gets the programs being tried now, one of which is to blame if the process ends.</summary>
    public IEnumerable<string> Running => this._running.Keys;

    public async Task<IReadOnlyList<AttackResult>> TryAllAsync(IEnumerable<string> programFiles, CancellationToken cancellationToken)
    {
        var results = new ConcurrentBag<AttackResult>();
        await Parallel.ForEachAsync(programFiles, cancellationToken, async (path, token) =>
        {
            var name = Path.GetFileNameWithoutExtension(path);
            this._running[name] = true;
            await foreach (var result in TryAsync(name, await File.ReadAllTextAsync(path, token).ConfigureAwait(false), token).ConfigureAwait(false))
            {
                results.Add(result);
            }

            this._running.TryRemove(name, out _);
        }).ConfigureAwait(false);
        return [.. results.OrderBy(result => result.ToString(), StringComparer.Ordinal)];
    }

    async IAsyncEnumerable<AttackResult> TryAsync(string name, string text, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (!TryParse(name, text, out var program, out var formatProblem))
        {
            yield return new AttackResult(name, AttackResult.WholeProgram, "is not in the corpus format", formatProblem);
            yield break;
        }

        var before = await RunAsync(program!.Files, cancellationToken).ConfigureAwait(false);
        if (await FindProblemAsync(program, before, cancellationToken).ConfigureAwait(false) is { } unusable)
        {
            yield return unusable;
            yield break;
        }

        var solution = TestWorkspace.CreateSolution(program.Files);
        foreach (var attack in program.Attacks)
        {
            var (verdict, problem, filesAfter) = await TryAsync(solution, attack, before, cancellationToken).ConfigureAwait(false);
            yield return new AttackResult(name, attack.Id, verdict, problem, filesAfter);
        }
    }

    static bool TryParse(string name, string text, out AttackProgram? program, out string? problem)
    {
        problem = null;
        program = null;
        try
        {
            program = AttackProgram.Parse(name, text);
        }
        catch (InvalidOperationException exception)
        {
            problem = exception.Message;
            return false;
        }

        problem = program.Attacks.Count == 0 ? "No `// ATTACK` line." : null;
        return problem is null;
    }

    async Task<AttackResult?> FindProblemAsync(AttackProgram program, ProgramRun before, CancellationToken cancellationToken)
    {
        if (before.CompileErrors is { } errors)
        {
            return new AttackResult(program.Name, AttackResult.WholeProgram, "does not compile", errors);
        }

        if (before.Exception == DidNotEnd)
        {
            return new AttackResult(program.Name, AttackResult.WholeProgram, DidNotEnd, before.ToString());
        }

        if (!runsOriginalTwice)
        {
            return null;
        }

        var again = await RunAsync(program.Files, cancellationToken).ConfigureAwait(false);
        return again == before ? null : new AttackResult(program.Name, AttackResult.WholeProgram, "does something else each time", $"{before}\nthen\n{again}");
    }

    async Task<(string Verdict, string? Problem, IReadOnlyDictionary<string, string>? FilesAfter)> TryAsync(
        Microsoft.CodeAnalysis.Solution solution,
        Attack attack,
        ProgramRun before,
        CancellationToken cancellationToken)
    {
        RefactoringResult result;
        try
        {
            result = await refactoring.RefactorAsync(solution, TestWorkspace.FindDocument(solution, attack.Place.File), attack, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return (AttackResult.Crashed, exception.ToString(), null);
        }

        if (result.Status != RefactoringStatus.Success)
        {
            return ("refused, " + string.Join(", ", result.Reasons.Select(reason => reason.Code).Distinct()), null, null);
        }

        var filesAfter = await TestWorkspace.ReadFilesAsync(result.NewSolution!).ConfigureAwait(false);
        var after = await RunAsync(filesAfter, cancellationToken).ConfigureAwait(false);
        return after == before
            ? (AttackResult.Accepted, null, filesAfter)
            : (AttackResult.Changed, $"{before}\nto\n{after}", filesAfter);
    }

    async Task<ProgramRun> RunAsync(IReadOnlyDictionary<string, string> files, CancellationToken cancellationToken)
    {
        try
        {
            return await Task.Run(() => ProgramRunner.Run(files), cancellationToken).WaitAsync(longestRun, cancellationToken).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            return new ProgramRun(null, string.Empty, 0, DidNotEnd);
        }
    }
}
