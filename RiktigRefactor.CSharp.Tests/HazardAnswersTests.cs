using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Keeps <c>docs/hazards.md</c> complete, and its evidence real.</summary>
public partial class HazardAnswersTests
{
    const int HazardCount = 20;

    /// <summary>Comments that something reads, which only the refactorings of comments have an answer for yet.</summary>
    const int HazardOfComments = 21;

    public static TheoryData<string, string> Refactorings { get; } = new()
    {
        { "Rename", "Rename" },
        { "Extract Non-capturing Lambda / IIFE", "ExtractIife" },
        { "Extract Method", "ExtractMethod" },
        { "Move Static Member", "MoveStaticMember" },
        { "Split And-Condition", "SplitAndCondition" },
        { "Join Nested Ifs", "JoinNestedIfs" },
        { "Chain Exclusive Ifs", "ChainExclusiveIfs" },
        { "Consolidate Duplicate Conditional Fragments", "ConsolidateConditionalFragments" },
        { "Move Statement into Branches", "MoveStatementIntoBranches" },
        { "Introduce Parameter", "IntroduceParameter" },
        { "Introduce Empty Conditional", "IntroduceEmptyConditional" },
        { "Replace Condition with Known Value", "ReplaceConditionWithKnownValue" },
        { "Remove Unused Returned Value", "RemoveUnusedReturnedValue" },
        { "Change Comment", "ChangeComment" },
        { "Remove Comment", "RemoveComment" },
    };

    [Theory]
    [MemberData(nameof(Refactorings))]
    public void EveryHazardHasAnAnswer(string refactoring, string caseDirectory)
    {
        var last = refactoring.EndsWith("Comment", StringComparison.Ordinal) ? HazardOfComments : HazardCount;
        for (var hazard = 1; hazard <= last; hazard++)
        {
            var answer = FindAnswer(hazard, refactoring);
            var kind = AnswerKind().Match(answer).Groups[1].Value;
            var cases = CaseName().Matches(answer).Select(match => match.Groups[1].Value).ToList();

            Assert.True(kind.Length > 0, $"H-{hazard} has no answer for {refactoring}.");
            Assert.True(kind is not ("Refused" or "Preserved") || cases.Count > 0, $"H-{hazard} for {refactoring} names no test case.");
            Assert.True(kind != "Limitation" || answer.Contains("limitations.md#", StringComparison.Ordinal), $"H-{hazard} for {refactoring} links no limitation.");
            Assert.All(cases, name => Assert.True(Directory.Exists(Path.Combine(TestsDirectory(), "Cases", caseDirectory, name, "input")), $"H-{hazard}: {caseDirectory}/{name} does not exist."));
        }
    }

    [Fact]
    public void EveryNamedTestExists()
    {
        foreach (Match named in TestName().Matches(ReadDocument()))
        {
            var source = File.ReadAllText(Path.Combine(TestsDirectory(), named.Groups[1].Value + ".cs"));
            Assert.Contains($" {named.Groups[2].Value}(", source);
        }
    }

    static string FindAnswer(int hazard, string refactoring)
    {
        var section = ReadDocument().Split("\n## ").Single(part => part.StartsWith($"[H-{hazard}]", StringComparison.Ordinal));
        return section.Split("\n- ").Single(part => part.StartsWith(refactoring + ": ", StringComparison.Ordinal));
    }

    static string ReadDocument() => File.ReadAllText(Path.Combine(TestsDirectory(), "..", "docs", "hazards.md")).ReplaceLineEndings("\n");

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;

    [GeneratedRegex(@"\*\*(Cannot arise|Refused|Preserved|Limitation)\*\*")]
    private static partial Regex AnswerKind();

    [GeneratedRegex("`([a-z-]+/[a-z-]+)`")]
    private static partial Regex CaseName();

    [GeneratedRegex(@"`(\w+Tests)\.(\w+)`")]
    private static partial Regex TestName();
}
