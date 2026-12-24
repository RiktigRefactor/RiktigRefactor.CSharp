using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.SplitAndCondition;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Tries the refactorings that restructure `if` statements at every `if`, and at every statement after one, in every runnable file of the test cases and of the attack corpus,
/// and checks that they never throw or refuse because of a bug of their own, and that every program they change still compiles and prints the same.
/// It takes minutes, so it runs only with <c>RIKTIG_FUZZ_IF_STATEMENTS=1</c>.
/// </summary>
public class IfStatementFuzzTests
{
    static readonly bool IsEnabled = Environment.GetEnvironmentVariable("RIKTIG_FUZZ_IF_STATEMENTS") == "1";

    static readonly string[] Markers = ["/*[*/", "/*]*/", "/*|*/", "/*keep:|*/", "/*additionalOccurrences:[*/", "/*additionalOccurrences:]*/"];

    /// <summary>Programs that look at the line they run in, which these refactorings change as a documented limitation.</summary>
    static readonly string[] NamesThatObserveWhereCodeRuns = ["StackTrace", "StackFrame", "CallerLineNumber"];

    /// <summary>Programs of the corpus with a `bool` that is neither 0 nor 1, a pointer kept after its `fixed` statement, or a string whose characters are overwritten, which are documented limitations.</summary>
    static readonly string[] ProgramsWithValuesTheLanguageDoesNotAllow = ["bool-denormal", "alias-out-pointer2", "alias-pointer", "mut-string-content"];

    static readonly Dictionary<string, Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>>> RefactoringsOfIfs = new(StringComparer.Ordinal)
    {
        ["split-and-condition"] = SplitAndConditionRefactoring.SplitAsync,
        ["join-nested-ifs"] = JoinNestedIfsRefactoring.JoinAsync,
        ["chain-exclusive-ifs"] = ChainExclusiveIfsRefactoring.ChainAsync,
        ["consolidate-duplicate-conditional-fragments"] = ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync,
    };

    public static TheoryData<string> Directories { get; } =
    [
        .. new[] { "Cases", "Corpus" }
            .SelectMany(name => Directory.EnumerateDirectories(Path.Combine(TestsDirectory(), name)))
            .Select(path => Path.GetRelativePath(TestsDirectory(), path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal),
    ];

    [Theory]
    [MemberData(nameof(Directories))]
    public async Task ChangesNoBehavior(string directory)
    {
        Assert.SkipUnless(IsEnabled, "Set RIKTIG_FUZZ_IF_STATEMENTS=1 to run it.");
        var problems = new List<string>();
        var accepted = new List<string>();
        var paths = Directory.EnumerateFiles(Path.Combine(TestsDirectory(), directory), "*.cs", SearchOption.AllDirectories)
            .Where(path => !ProgramsWithValuesTheLanguageDoesNotAllow.Any(program => path.Contains(program, StringComparison.Ordinal)))
            .Order(StringComparer.Ordinal);
        foreach (var path in paths)
        {
            await CheckAsync(Path.GetRelativePath(TestsDirectory(), path), await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken), problems, accepted);
        }

        var counts = accepted.CountBy(refactoring => refactoring, StringComparer.Ordinal).Select(pair => $"{pair.Key} {pair.Value}");
        TestContext.Current.TestOutputHelper!.WriteLine($"Accepted: {string.Join(", ", counts)}.");
        Assert.True(problems.Count == 0, string.Join("\n\n", problems));
    }

    static async Task CheckAsync(string name, string text, List<string> problems, List<string> accepted)
    {
        var code = Markers.Aggregate(text, (stripped, marker) => stripped.Replace(marker, string.Empty, StringComparison.Ordinal));
        var root = await CSharpSyntaxTree.ParseText(code, ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken).GetRootAsync(TestContext.Current.CancellationToken);
        var attempts = Attempts(root).ToList();
        if (attempts.Count == 0 || NamesThatObserveWhereCodeRuns.Any(observer => code.Contains(observer, StringComparison.Ordinal)))
        {
            return;
        }

        var files = new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = code };
        var runBefore = ProgramRunner.Run(files);
        if (runBefore.Failure is not null)
        {
            return;
        }

        var solution = TestWorkspace.CreateSolution(files);
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        foreach (var (refactoring, refactor, position) in attempts)
        {
            var where = $"{refactoring} at {name}:{root.SyntaxTree.GetLineSpan(new(position, 0)).StartLinePosition.Line + 1}";
            var result = await refactor(solution, document, position, true, false, TestContext.Current.CancellationToken);
            if (result.Status != RefactoringStatus.Success)
            {
                problems.AddRange(result.Reasons.Where(reason => reason.Code == RefusalCodes.InternalVerificationFailed).Select(reason => $"{where}\n{reason.Message}"));
                continue;
            }

            accepted.Add(refactoring);
            var runAfter = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(result.NewSolution!));
            if (runAfter != runBefore)
            {
                problems.Add($"{where}\n{runAfter}");
            }
        }
    }

    static IEnumerable<(string Name, Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> Refactor, int Position)> Attempts(SyntaxNode root)
        => root.DescendantNodes().OfType<IfStatementSyntax>()
            .SelectMany(ifStatement => RefactoringsOfIfs.Select(refactoring => (refactoring.Key, refactoring.Value, ifStatement.SpanStart)))
            .Concat(root.DescendantNodes().OfType<StatementSyntax>()
                .Where(IsAfterIf)
                .Select(statement => ("move-statement-into-branches", new Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>>(MoveStatementIntoBranchesRefactoring.MoveAsync), statement.SpanStart)));

    static bool IsAfterIf(StatementSyntax statement)
        => statement.Parent?.ChildNodes().OfType<StatementSyntax>().TakeWhile(other => other != statement).LastOrDefault() is IfStatementSyntax;

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;
}
