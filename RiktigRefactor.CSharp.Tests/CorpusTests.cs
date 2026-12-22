using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Repeats the attacks of earlier adversarial passes.
/// A program that a refactoring accepts to change must still compile and do the same.
/// Whether each attack is accepted or refused is compared with the approved verdicts, so that a change of either kind is reviewed.
/// It runs only with <c>RIKTIG_CORPUS=1</c>; see <c>docs/corpus.md</c>.
/// </summary>
public class CorpusTests
{
    static readonly bool IsEnabled = Environment.GetEnvironmentVariable("RIKTIG_CORPUS") == "1";

    static readonly TimeSpan LongestRun = TimeSpan.FromSeconds(60);

    [Fact]
    public Task ExtractIife()
        => CheckAsync("ExtractIife", (solution, document, attack) => ExtractIifeRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Has("--allow-caller-info-changes"),
            attack.Has("--allow-delegate-identity-changes"),
            TestContext.Current.CancellationToken));

    [Fact]
    public Task ExtractMethod()
        => CheckAsync("ExtractMethod", (solution, document, attack) => ExtractMethodRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Argument,
            attack.Has("--allow-caller-info-changes"),
            attack.Has("--allow-delegate-identity-changes"),
            TestContext.Current.CancellationToken));

    [Fact]
    public Task MoveStaticMember()
        => CheckAsync("MoveStaticMember", (solution, document, attack) => MoveStaticMemberRefactoring.MoveAsync(
            solution,
            document,
            attack.Place.Start,
            attack.Argument,
            attack.Has("--widen-accessibility"),
            attack.Has("--create-target"),
            attack.Has("--allow-caller-info-changes"),
            attack.Has("--allow-delegate-identity-changes"),
            TestContext.Current.CancellationToken));

    [Fact]
    public Task Rename()
        => CheckAsync("Rename", (solution, document, attack) => RenameRefactoring.RenameAsync(
            solution,
            document,
            attack.Place.Start,
            attack.Argument,
            TestContext.Current.CancellationToken));

    static async Task CheckAsync(string refactoring, Func<Solution, DocumentId, Attack, Task<RefactoringResult>> refactor)
    {
        Assert.SkipUnless(IsEnabled, "Set RIKTIG_CORPUS=1 to run it.");
        var verdicts = new ConcurrentBag<string>();
        var problems = new ConcurrentBag<string>();
        await Parallel.ForEachAsync(ProgramFiles(refactoring), TestContext.Current.CancellationToken, async (path, cancellationToken) =>
        {
            var program = AttackProgram.Parse(Path.GetFileNameWithoutExtension(path), await File.ReadAllTextAsync(path, cancellationToken));
            await foreach (var (attack, verdict, problem) in TryAsync(program, refactor))
            {
                verdicts.Add($"{program.Name} {attack}: {verdict}");
                if (problem is not null)
                {
                    problems.Add($"{program.Name} {attack}: {problem}");
                }
            }
        });

        Assert.True(problems.IsEmpty, string.Join("\n\n", problems.Order(StringComparer.Ordinal)));
        await Verify(string.Join("\n", verdicts.Order(StringComparer.Ordinal))).UseDirectory("Corpus");
    }

    static async IAsyncEnumerable<(string Attack, string Verdict, string? Problem)> TryAsync(AttackProgram program, Func<Solution, DocumentId, Attack, Task<RefactoringResult>> refactor)
    {
        var runBefore = await RunAsync(program.Files);
        if (runBefore.CompileErrors is { } errors)
        {
            yield return ("(original)", "does not compile", errors);
            yield break;
        }

        var solution = TestWorkspace.CreateSolution(program.Files);
        foreach (var attack in program.Attacks)
        {
            var (verdict, problem) = await TryAsync(solution, attack, runBefore, refactor);
            yield return (attack.Id, verdict, problem);
        }
    }

    static async Task<(string Verdict, string? Problem)> TryAsync(Solution solution, Attack attack, ProgramRun runBefore, Func<Solution, DocumentId, Attack, Task<RefactoringResult>> refactor)
    {
        RefactoringResult result;
        try
        {
            result = await refactor(solution, TestWorkspace.FindDocument(solution, attack.Place.File), attack);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return ("crashed", exception.ToString());
        }

        if (result.Status != RefactoringStatus.Success)
        {
            return ("refused, " + string.Join(", ", result.Reasons.Select(reason => reason.Code).Distinct()), null);
        }

        var runAfter = await RunAsync(await TestWorkspace.ReadFilesAsync(result.NewSolution!));
        return ("accepted", runAfter == runBefore ? null : $"changed\n{runBefore}\nto\n{runAfter}");
    }

    static Task<ProgramRun> RunAsync(IReadOnlyDictionary<string, string> files)
        => Task.Run(() => ProgramRunner.Run(files)).WaitAsync(LongestRun, TestContext.Current.CancellationToken);

    static IEnumerable<string> ProgramFiles(string refactoring, [CallerFilePath] string thisFile = "")
        => Directory.EnumerateFiles(Path.Combine(Path.GetDirectoryName(thisFile)!, "Corpus", refactoring), "*.cs").Order(StringComparer.Ordinal);
}
