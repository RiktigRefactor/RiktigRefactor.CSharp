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
    public Task ChainExclusiveIfs() => CheckAsync(AttackedRefactoring.ChainExclusiveIfs);

    [Fact]
    public Task ConsolidateDuplicateConditionalFragments() => CheckAsync(AttackedRefactoring.ConsolidateDuplicateConditionalFragments);

    [Fact]
    public Task ConvertToInstanceMethod() => CheckAsync(AttackedRefactoring.ConvertToInstanceMethod);

    [Fact]
    public Task ExtractConstant() => CheckAsync(AttackedRefactoring.ExtractConstant);

    [Fact]
    public Task ExtractIife() => CheckAsync(AttackedRefactoring.ExtractIife);

    [Fact]
    public Task ExtractMethod() => CheckAsync(AttackedRefactoring.ExtractMethod);

    [Fact]
    public Task ExtractObjectFromArguments() => CheckAsync(AttackedRefactoring.ExtractObjectFromArguments);

    [Fact]
    public Task ExtractVariable() => CheckAsync(AttackedRefactoring.ExtractVariable);

    [Fact]
    public Task InlineFunction() => CheckAsync(AttackedRefactoring.InlineFunction);

    [Fact]
    public Task InlineVariable() => CheckAsync(AttackedRefactoring.InlineVariable);

    [Fact]
    public Task IntroduceGuardClause() => CheckAsync(AttackedRefactoring.IntroduceGuardClause);

    [Fact]
    public Task JoinNestedIfs() => CheckAsync(AttackedRefactoring.JoinNestedIfs);

    [Fact]
    public Task MakeMethodStatic() => CheckAsync(AttackedRefactoring.MakeMethodStatic);

    [Fact]
    public Task MoveStatementIntoBranches() => CheckAsync(AttackedRefactoring.MoveStatementIntoBranches);

    [Fact]
    public Task MoveStaticMember() => CheckAsync(AttackedRefactoring.MoveStaticMember);

    [Fact]
    public Task IntroduceEmptyConditional() => CheckAsync(AttackedRefactoring.IntroduceEmptyConditional);

    [Fact]
    public Task IntroduceParameter() => CheckAsync(AttackedRefactoring.IntroduceParameter);

    [Fact]
    public Task RemoveDeadAssignment() => CheckAsync(AttackedRefactoring.RemoveDeadAssignment);

    [Fact]
    public Task RemoveUnusedReturnedValue() => CheckAsync(AttackedRefactoring.RemoveUnusedReturnedValue);

    [Fact]
    public Task Rename() => CheckAsync(AttackedRefactoring.Rename);

    [Fact]
    public Task ReorderParameters() => CheckAsync(AttackedRefactoring.ReorderParameters);

    [Fact]
    public Task ReplaceConditionWithKnownValue() => CheckAsync(AttackedRefactoring.ReplaceConditionWithKnownValue);

    [Fact]
    public Task ReplaceDuplicateMethod() => CheckAsync(AttackedRefactoring.ReplaceDuplicateMethod);

    [Fact]
    public Task ReplaceParameterWithValue() => CheckAsync(AttackedRefactoring.ReplaceParameterWithValue);

    [Fact]
    public Task ReturnFromEachBranch() => CheckAsync(AttackedRefactoring.ReturnFromEachBranch);

    [Fact]
    public Task SimplifyConstantCondition() => CheckAsync(AttackedRefactoring.SimplifyConstantCondition);

    [Fact]
    public Task SplitVariable() => CheckAsync(AttackedRefactoring.SplitVariable);

    [Fact]
    public Task SplitAndCondition() => CheckAsync(AttackedRefactoring.SplitAndCondition);

    [Fact]
    public Task UnrollLoop() => CheckAsync(AttackedRefactoring.UnrollLoop);

    static async Task CheckAsync(AttackedRefactoring refactoring)
    {
        Assert.SkipUnless(IsEnabled, "Set RIKTIG_CORPUS=1 to run it.");
        var programs = ProgramFiles(refactoring);
        Assert.SkipUnless(programs.Count > 0, "The corpus has no attacks on it yet.");

        var results = await new AttackRunner(refactoring, LongestRun, runsOriginalTwice: false).TryAllAsync(programs, TestContext.Current.CancellationToken);
        var problems = results.Where(result => result.Problem is not null).Select(result => $"{result}\n{result.Problem}").ToList();

        Assert.True(problems.Count == 0, string.Join("\n\n", problems));
        await Verify(string.Join("\n", results)).UseDirectory("Corpus");
    }

    static IReadOnlyList<string> ProgramFiles(AttackedRefactoring refactoring, [CallerFilePath] string thisFile = "")
    {
        var directory = Path.Combine(Path.GetDirectoryName(thisFile)!, "Corpus", refactoring.Name);
        return Directory.Exists(directory) ? Directory.GetFiles(directory, "*.cs") : [];
    }
}
