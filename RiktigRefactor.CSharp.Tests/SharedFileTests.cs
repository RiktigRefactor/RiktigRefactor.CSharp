using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.ExtractConstant;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.IntroduceEmptyConditional;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.RemoveUnusedUsing;
using RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SimplifyConstantCondition;
using RiktigRefactor.CSharp.SplitAndCondition;
using RiktigRefactor.CSharp.SplitVariable;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using RiktigRefactor.CSharp.UnrollLoop;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>The refactorings that change one file, in a file that two projects compile, as those of a project with two target frameworks do.</summary>
public class SharedFileTests
{
    static readonly string[] Projects = ["First", "Second"];

    static readonly Dictionary<string, (Refactor Refactor, string Before, string After)> Changes = new(StringComparer.Ordinal)
    {
        ["split-and-condition"] = (SplitAndConditionRefactoring.SplitAsync, "/*|*/if (a && b) { Log(1); }", "if (a) {\n    if (b) { Log(1); }\n}"),
        ["join-nested-ifs"] = (JoinNestedIfsRefactoring.JoinAsync, "/*|*/if (a) if (b) { Log(1); }", "if (a && b) { Log(1); }"),
        ["chain-exclusive-ifs"] = (ChainExclusiveIfsRefactoring.ChainAsync, "/*|*/if (n == 0) { Log(1); }\nif (n == 1) { Log(2); }", "if (n == 0) { Log(1); }\nelse if (n == 1) { Log(2); }"),
        ["consolidate-duplicate-conditional-fragments"] = (ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync, "/*|*/if (a)\n{\nLog(1);\n}\nelse\n{\nLog(1);\n}\n", "if (a)\n{\n}\nelse\n{\n}\nLog(1);\n"),
        ["move-statement-into-branches"] = (MoveStatementIntoBranchesRefactoring.MoveAsync, "if (a)\n{\nLog(1);\n}\nelse\n{\nLog(2);\n}\n/*|*/Log(3);\n", "if (a)\n{\nLog(1);\nLog(3);\n}\nelse\n{\nLog(2);\nLog(3);\n}\n"),
        ["introduce-empty-conditional"] = ((solution, document, position, experimental, _, cancellationToken) => IntroduceEmptyConditionalRefactoring.IntroduceAsync(solution, document, position, "a", experimental, cancellationToken), "/*|*/Log(1);", "if (a)\n{\n}\nelse\n{\n}\nLog(1);"),
        ["introduce-guard-clause"] = (IntroduceGuardClauseRefactoring.IntroduceAsync, "/*|*/if (a)\n{\nLog(1);\n}", "if (!a)\n    return;\nLog(1);"),
        ["return-from-each-branch"] = (ReturnFromEachBranchRefactoring.ReturnAsync, "}\nstatic int Choose(bool a, int n)\n{\nif (a) { n = 1; } else { n = 2; }\nreturn /*|*/n;\n", "}\nstatic int Choose(bool a, int n)\n{\nif (a) { return 1; } else { return 2; }\n"),
        ["inline-variable"] = (InlineVariableRefactoring.InlineAsync, "var /*|*/number = 1;\nLog(number);", "Log(1);"),
        ["remove-dead-assignment"] = (RemoveDeadAssignmentRefactoring.RemoveAsync, "var /*|*/unused = 1;\nLog(1);", "Log(1);"),
        ["unroll-loop"] = (UnrollLoopRefactoring.UnrollAsync, "/*|*/foreach (var each in new[] { 1, 2 })\n{\nLog(each);\n}\n", "{\n    var each = 1;\nLog(each);\n}\n{\n    var each = 2;\nLog(each);\n}\n"),
        ["replace-condition-with-known-value"] = ((solution, document, position, experimental, allowCallerInfoChanges, cancellationToken) => ReplaceConditionWithKnownValueRefactoring.ReplaceAsync(solution, document, new TextSpan(position, "!a".Length), experimental, allowCallerInfoChanges, cancellationToken), "if (a) { if (/*|*/!a) { Log(1); } }", "if (a) { if (false) { Log(1); } }"),
        ["simplify-constant-condition"] = (SimplifyConstantConditionRefactoring.SimplifyAsync, "/*|*/if (1 == 1)\n{\n    Log(1);\n}\nelse\n{\n    Log(2);\n}\n", "Log(1);\n"),
        ["split-variable"] = ((solution, document, position, experimental, _, cancellationToken) => SplitVariableRefactoring.SplitAsync(solution, document, position, "second", experimental, cancellationToken), "Log(n);\n/*|*/n = 2;\nLog(n);", "Log(n);\nint second = 2;\nLog(second);"),
        ["extract-variable"] = (ExtractVariableAsync, "Log(/*|*/n + 1);", "var number = n + 1;\nLog(number);"),
    };

    delegate Task<RefactoringResult> Refactor(Solution solution, DocumentId document, int position, bool experimental, bool allowCallerInfoChanges, CancellationToken cancellationToken);

    public static TheoryData<string> Refactorings { get; } = [.. Changes.Keys];

    [Theory]
    [MemberData(nameof(Refactorings))]
    public async Task EveryCopyOfAFileChangesAndTheEditsAreReportedOnce(string refactoring)
    {
        var (refactor, before, after) = Changes[refactoring];

        var result = await RefactorAsync(refactor, ProgramWith(before), string.Empty, string.Empty);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Equal([ProgramWith(after), ProgramWith(after)], await TextsOfSharedFileAsync(result));
        Assert.Equal(ProgramWith(after), CaseFiles.ApplyEdits(ProgramWith(before).Replace("/*|*/", string.Empty, StringComparison.Ordinal), result.Edits));
    }

    [Fact]
    public async Task AnUnusedUsingIsRemovedOnlyWhenNoProjectUsesIt()
    {
        const string Program = "/*|*/using Names;\nstatic class Program { static void Run() => Number.Log(); }\n";
        const string OutsideNamespace = "static class Number { public static void Log() { } } namespace Names { class Other { } }";
        const string InNamespace = "namespace Names { static class Number { public static void Log() { } } }";

        var unused = await RefactorAsync(RemoveUnusedUsingRefactoring.RemoveAsync, Program, OutsideNamespace, OutsideNamespace);
        var usedInSecond = await RefactorAsync(RemoveUnusedUsingRefactoring.RemoveAsync, Program, OutsideNamespace, InNamespace);

        Assert.Equal(RefactoringStatus.Success, unused.Status);
        Assert.Equal(RefactoringStatus.Refused, usedInSecond.Status);
    }

    [Fact]
    public async Task AConstantIsExtractedInEveryProject()
    {
        var text = ProgramWith("Log(12);");
        var solution = TwoProjects(text, string.Empty, string.Empty);

        var result = await ExtractConstantRefactoring.ExtractAsync(solution, SharedFileIn(solution, "First"), new TextSpan(text.IndexOf("12", StringComparison.Ordinal), 2), "Dozen", experimental: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.All(await TextsOfSharedFileAsync(result), changed => Assert.Contains("Log(Dozen);", changed, StringComparison.Ordinal));
    }

    // In the second project, both members have one value, so both bodies run.
    [Theory]
    [InlineData("First")]
    [InlineData("Second")]
    public async Task ARefusalInEitherProjectIsOne(string projectOfCursor)
    {
        var program = ProgramWith("var kind = Kind.Small;\n/*|*/if (kind == Kind.Small) { Log(1); }\nif (kind == Kind.Large) { Log(2); }");

        var result = await RefactorAsync(ChainExclusiveIfsRefactoring.ChainAsync, program, "enum Kind { Small, Large }", "enum Kind { Small, Large = Small }", projectOfCursor);

        Assert.Equal(RefusalCodes.NotExclusive, Assert.Single(result.Reasons).Code);
    }

    // Only the second project has a method that receives the text of its argument.
    [Fact]
    public async Task AWarningOfEitherProjectIsReported()
    {
        const string Plain = "static class Checks { public static void Check(bool value, string text = \"\") { } }";
        const string WithText = "static class Checks { public static void Check(bool value, [System.Runtime.CompilerServices.CallerArgumentExpression(\"value\")] string text = \"\") { } }";
        var program = ProgramWith("/*|*/if (a)\n{\n    if (b)\n    {\n        Checks.Check(a\n            || b);\n    }\n}");

        var refused = await RefactorAsync(JoinNestedIfsRefactoring.JoinAsync, program, Plain, WithText);
        var allowed = await RefactorAsync(JoinNestedIfsRefactoring.JoinAsync, program, Plain, WithText, allowCallerInfoChanges: true);

        Assert.Equal(RefusalCodes.CallerInfo, Assert.Single(refused.Reasons).Code);
        Assert.Equal(WarningCodes.CallerInfoChanged, Assert.Single(allowed.Warnings).Code);
    }

    static string ProgramWith(string statements) => $"static class Program\n{{\nstatic void Log(int number) {{ }}\nstatic void Run(bool a, bool b, int n)\n{{\n{statements}\n}}\n}}\n";

    static Task<RefactoringResult> ExtractVariableAsync(Solution solution, DocumentId document, int position, bool experimental, bool allowCallerInfoChanges, CancellationToken cancellationToken)
        => ExtractVariableRefactoring.ExtractAsync(solution, document, new TextSpan(position, "n + 1".Length), "number", experimental, allowCallerInfoChanges, cancellationToken: cancellationToken);

    static async Task<RefactoringResult> RefactorAsync(Refactor refactor, string program, string firstProject, string secondProject, string projectOfCursor = "First", bool allowCallerInfoChanges = false)
    {
        var position = program.IndexOf("/*|*/", StringComparison.Ordinal);
        var solution = TwoProjects(program.Remove(position, "/*|*/".Length), firstProject, secondProject);
        return await refactor(solution, SharedFileIn(solution, projectOfCursor), position, true, allowCallerInfoChanges, TestContext.Current.CancellationToken);
    }

    static Solution TwoProjects(string sharedText, string firstProject, string secondProject)
    {
        var solution = GeneratorWorkspace.LinkedIntoTwoProjects(sharedText);
        foreach (var (name, text) in new[] { ("First", firstProject), ("Second", secondProject) })
        {
            var project = solution.Projects.Single(candidate => candidate.Name == name).Id;
            solution = solution.AddDocument(DocumentId.CreateNewId(project), $"{name}.cs", SourceText.From(text), filePath: $"/src/{name}.cs");
        }

        return solution;
    }

    static DocumentId SharedFileIn(Solution solution, string project) => solution.Projects.Single(candidate => candidate.Name == project).Documents.Single(document => document.Name == "Shared.cs").Id;

    static async Task<string[]> TextsOfSharedFileAsync(RefactoringResult result)
        => await Task.WhenAll(Projects.Select(async project => (await result.NewSolution!.GetDocument(SharedFileIn(result.NewSolution, project))!.GetTextAsync(TestContext.Current.CancellationToken)).ToString()));
}
