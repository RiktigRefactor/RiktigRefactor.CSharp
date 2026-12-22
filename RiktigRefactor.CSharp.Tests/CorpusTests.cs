using System.Runtime.CompilerServices;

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
    public Task ExtractIife() => CheckAsync(AttackedRefactoring.ExtractIife);

    [Fact]
    public Task ExtractMethod() => CheckAsync(AttackedRefactoring.ExtractMethod);

    [Fact]
    public Task MoveStaticMember() => CheckAsync(AttackedRefactoring.MoveStaticMember);

    [Fact]
    public Task Rename() => CheckAsync(AttackedRefactoring.Rename);

    static async Task CheckAsync(AttackedRefactoring refactoring)
    {
        Assert.SkipUnless(IsEnabled, "Set RIKTIG_CORPUS=1 to run it.");
        var results = await new AttackRunner(refactoring, LongestRun, runsOriginalTwice: false).TryAllAsync(ProgramFiles(refactoring), TestContext.Current.CancellationToken);
        var problems = results.Where(result => result.Problem is not null).Select(result => $"{result}\n{result.Problem}").ToList();

        Assert.True(problems.Count == 0, string.Join("\n\n", problems));
        await Verify(string.Join("\n", results)).UseDirectory("Corpus");
    }

    static IEnumerable<string> ProgramFiles(AttackedRefactoring refactoring, [CallerFilePath] string thisFile = "")
        => Directory.EnumerateFiles(Path.Combine(Path.GetDirectoryName(thisFile)!, "Corpus", refactoring.Name), "*.cs");
}
