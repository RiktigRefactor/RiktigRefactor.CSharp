using System.Runtime.CompilerServices;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Tries Extract Method at every expression and every run of up to three statements in the input of every test case that is one runnable file,
/// and checks that it never throws, and that every program it changes still compiles and prints the same.
/// It takes many minutes, so it runs only with <c>RIKTIG_FUZZ_EXTRACT_METHOD=1</c>.
/// </summary>
public class ExtractMethodFuzzTests
{
    static readonly bool IsEnabled = Environment.GetEnvironmentVariable("RIKTIG_FUZZ_EXTRACT_METHOD") == "1";

    static readonly string[] Markers = ["/*[*/", "/*]*/", "/*|*/", "/*keep*/", "/*(*/", "/*)*/"];

    /// <summary>Programs that look at the method or the line they run in, which Extract Method changes as a documented limitation.</summary>
    static readonly string[] NamesThatObserveWhereCodeRuns = ["GetCurrentMethod", "StackTrace", "StackFrame", "CallerLineNumber"];

    public static TheoryData<string> Refactorings { get; } = [.. Directory.EnumerateDirectories(CasesDirectory()).Select(path => Path.GetFileName(path)).Order(StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(Refactorings))]
    public async Task ChangesNoBehaviorOfTheCaseInputs(string refactoring)
    {
        Assert.SkipUnless(IsEnabled, "Set RIKTIG_FUZZ_EXTRACT_METHOD=1 to run it.");
        var problems = new List<string>();
        var accepted = 0;
        foreach (var input in Directory.EnumerateDirectories(Path.Combine(CasesDirectory(), refactoring), "input", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            if (Directory.GetFiles(input, "*", SearchOption.AllDirectories) is not [var path] || !path.EndsWith(".cs", StringComparison.Ordinal))
            {
                continue;
            }

            var (changed, acceptedInInput) = await CheckAsync(Path.GetRelativePath(CasesDirectory(), path), await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
            problems.AddRange(changed);
            accepted += acceptedInInput;
        }

        TestContext.Current.TestOutputHelper!.WriteLine($"{accepted} places accepted.");
        Assert.Empty(problems);
    }

    static async Task<(List<string> Problems, int Accepted)> CheckAsync(string caseFile, string text)
    {
        var code = Markers.Aggregate(text, (stripped, marker) => stripped.Replace(marker, string.Empty, StringComparison.Ordinal));
        var files = new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = code };
        var runBefore = ProgramRunner.Run(files);
        if (runBefore.Failure is not null || NamesThatObserveWhereCodeRuns.Any(name => code.Contains(name, StringComparison.Ordinal)))
        {
            return ([], 0);
        }

        var solution = TestWorkspace.CreateSolution(files);
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        var root = (await solution.GetDocument(document)!.GetSyntaxRootAsync(TestContext.Current.CancellationToken))!;
        var problems = new List<string>();
        var accepted = 0;
        foreach (var place in EveryPlaceTests.Selections(root).Distinct())
        {
            var where = $"{caseFile}:{root.SyntaxTree.GetLineSpan(place).StartLinePosition.Line + 1}: {code.Substring(place.Start, place.Length)}";
            RefactoringResult result;
            try
            {
                result = await ExtractMethodRefactoring.ExtractAsync(solution, document, place, "Extracted", cancellationToken: TestContext.Current.CancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                problems.Add($"{where}\nthrew {exception}");
                continue;
            }

            if (result.Status != RefactoringStatus.Success)
            {
                continue;
            }

            accepted++;
            var runAfter = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(result.NewSolution!));
            if (runAfter != runBefore)
            {
                problems.Add($"{where}\n{runAfter}");
            }
        }

        return (problems, accepted);
    }

    static string CasesDirectory([CallerFilePath] string thisFile = "") => Path.Combine(Path.GetDirectoryName(thisFile)!, "Cases");
}
