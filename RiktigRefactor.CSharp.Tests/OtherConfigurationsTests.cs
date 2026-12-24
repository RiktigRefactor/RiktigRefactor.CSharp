using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SplitAndCondition;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Code around a statement that is other code in another build configuration, where symbols that directives elsewhere in the file test decide which configurations there are.
/// A case directory is compiled and run in one configuration, which can't show what changes in another, so these tests only look at the refusal.
/// The check is shared, so most tests try it with Split And-Condition.
/// </summary>
public class OtherConfigurationsTests
{
    const string ManySymbolsElsewhere = "\n#if A1 || A2 || A3 || A4 || A5 || A6 || A7 || A8\n#endif\n";

    [Theory]
    [InlineData("#if FOO && !BAR\n#error FOO needs BAR\n#endif")]
    [InlineData("#if FOO && !BAR\n}}} FOO needs BAR (((\n#endif")]
    [InlineData("#if BAR\n#elif FOO\n#error FOO needs BAR\n#endif")]
    [InlineData("#if FOO && !BAR\n#error FOO needs BAR\n#endif" + ManySymbolsElsewhere)]
    [InlineData("#if FOO && !BAR\n}}} FOO needs BAR (((\n#endif" + ManySymbolsElsewhere)]
    public async Task AnElseOfAConfigurationThatNeedsAnotherSymbolIsRefused(string restOfClass)
        => await AssertDifferenceFoundAsync(ProgramThatSplits("", "#if FOO\nelse { Log(2); }\n#endif", restOfClass));

    [Fact]
    public async Task AnElseOfAConfigurationWithoutASymbolOfTheProjectIsRefused()
        => await AssertDifferenceFoundAsync(
            ProgramThatSplits("", "#if !FOO\nelse { Log(2); }\n#endif", "#if !FOO && !BAR\n#error Define FOO or BAR\n#endif"),
            "FOO");

    [Fact]
    public async Task ABlockThatASecondSymbolClosesIsRefused()
        => await AssertDifferenceFoundAsync(ProgramThatSplits("#if FOO\n{\n#endif", "", "#if BAR\n}\n#endif"));

    [Theory]
    [InlineData("#if !BAR\n#undef FOO\n#endif\n")]
    [InlineData("#undef FOO\n#if BAR\n#define FOO\n#endif\n")]
    [InlineData("#if !BAR\n#undef FOO\n#endif\n" + ManySymbolsElsewhere)]
    public async Task AnElseOfASymbolThatTheFileDefinesOnlyWithAnotherIsRefused(string topOfFile)
        => await AssertDifferenceFoundAsync(topOfFile + ProgramThatSplits("", "#if FOO\nelse { Log(2); }\n#endif", ""));

    [Theory]
    [InlineData("")]
    [InlineData(ManySymbolsElsewhere)]
    public async Task ACommentThatHidesTheDirectivesInAnotherConfigurationIsRefused(string restOfClass)
        => await AssertDifferenceFoundAsync($$"""
            class Program
            {
            #if FOO
                static void Run(bool a, bool b) { if (a) { } else /*
            #endif
            #if !FOO
                static int number;
                static void Run(bool a, bool b)
                {
                    /* */ if (a && b) { Log(1); }
                }
                static int other;
            #endif
                static void Log(int number) { }
                static void Main() { }
                {{restOfClass}}
            }
            """);

    [Fact]
    public async Task AStatementThatIsPartOfAnotherIsRefused()
    {
        const string Text = """
            class Program
            {
                static int Run(bool a)
                {
                    int number, other;
                    if (a)
                    {
            #if FOO
                        other =
            #endif
                        number = 1;
                    }
                    else
                    {
                        number = 2;
                    }
                    return number;
                }
                static void Main() { }
            }
            """;

        AssertDifferenceFound(await RefactorAsync(ReturnFromEachBranchRefactoring.ReturnAsync, Text, "number;\n    }"));
    }

    [Fact]
    public async Task AnElseBeforeTheIfOfAStatementToMoveIsRefused()
    {
        const string Text = """
            class Program
            {
                static void Run(bool a, bool b)
                {
                    if (b) { Log(0); }
            #if FOO
                    else
            #endif
                    if (a)
                    {
                        Log(1);
                    }
                    else
                    {
                        Log(2);
                    }
                    Log(3);
                }
                static void Log(int number) { }
                static void Main() { }
            }
            #if FOO && !BAR
            #error FOO needs BAR
            #endif
            """;

        AssertDifferenceFound(await RefactorAsync(MoveStatementIntoBranchesRefactoring.MoveAsync, Text, "Log(3)"));
    }

    [Theory]
    [InlineData("#undef FOO\n", "#if FOO\nelse { Log(2); }\n#endif", "")]
    [InlineData("", "#if FOO\nelse { Log(2); }\n#endif", "#if FOO\n#error FOO is not supported\n#endif")]
    [InlineData("", "#if FOO\nLog(2);\n#endif", "#if FOO && !BAR\n#error FOO needs BAR\n#endif")]
    [InlineData("", "#if FOO\nLog(2);\n#endif", "#if FOO && !BAR\n#error FOO needs BAR\n#endif" + ManySymbolsElsewhere)]
    [InlineData("", "", "#if FOO\nstatic void Other() {\n#else\nstatic void Other(int number) {\n#endif\n}" + ManySymbolsElsewhere)]
    [InlineData("", "", "/* It's an old\n#if FOO\n#endif\n*/")]
    public async Task ConditionalCodeThatLeavesTheStatementAloneIsNoReasonToRefuse(string topOfFile, string afterIf, string restOfClass)
    {
        var result = await SplitAsync(topOfFile + ProgramThatSplits("", afterIf, restOfClass));

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
    }

    static string ProgramThatSplits(string beforeIf, string afterIf, string restOfClass) => $$"""
        class Program
        {
            static void Run(bool a, bool b)
            {
        {{beforeIf}}
                if (a && b) { Log(1); }
        {{afterIf}}
            }
            static void Log(int number) { }
            static void Main() { }
        {{restOfClass}}
        }
        """;

    static async Task AssertDifferenceFoundAsync(string text, params string[] definedSymbols) => AssertDifferenceFound(await SplitAsync(text, definedSymbols));

    static void AssertDifferenceFound(RefactoringResult result)
    {
        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.PreprocessorRegion, Assert.Single(result.Reasons).Code);
    }

    static Task<RefactoringResult> SplitAsync(string text, params string[] definedSymbols)
        => RefactorAsync(SplitAndConditionRefactoring.SplitAsync, text, "if (a && b)", definedSymbols);

    static Task<RefactoringResult> RefactorAsync(
        Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> refactor,
        string text,
        string codeAtCursor,
        params string[] definedSymbols)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = text });
        var project = solution.Projects.Single();
        solution = solution.WithProjectParseOptions(project.Id, ((CSharpParseOptions)project.ParseOptions!).WithPreprocessorSymbols(definedSymbols));
        return refactor(solution, project.DocumentIds.Single(), text.IndexOf(codeAtCursor, StringComparison.Ordinal), true, false, TestContext.Current.CancellationToken);
    }
}
