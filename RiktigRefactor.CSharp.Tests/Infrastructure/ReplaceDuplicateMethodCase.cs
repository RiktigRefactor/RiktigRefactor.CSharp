using RiktigRefactor.CSharp.ReplaceDuplicateMethod;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Replace duplicate method with call test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ReplaceDuplicateMethod</c>.
/// The input marks the method to keep with <c>/*keep*/</c> and the duplicate with the cursor <c>/*|*/</c>, each on its declaration or a reference.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ReplaceDuplicateMethod</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record ReplaceDuplicateMethodCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool WidenAccessibility = false, IReadOnlyDictionary<string, IReadOnlyList<string>>? Projects = null)
{
    public static ReplaceDuplicateMethodCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ReplaceDuplicateMethodCase InProjects(IReadOnlyDictionary<string, IReadOnlyList<string>> projects) => this with { Projects = projects };

    public ReplaceDuplicateMethodCase Widening() => this with { WidenAccessibility = true };

    public ReplaceDuplicateMethodCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ReplaceDuplicateMethodCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ReplaceDuplicateMethod/" + CaseDirectory,
            Projects,
            RefusalCode,
            NaiveMustFail,
            ReplaceDuplicateMethodCursors.Strip,
            (solution, cursors) => ReplaceDuplicateMethodRefactoring.ReplaceAsync(
                solution,
                TestWorkspace.FindDocument(solution, cursors.Keep.File),
                cursors.Keep.Start,
                TestWorkspace.FindDocument(solution, cursors.Duplicate.File),
                cursors.Duplicate.Start,
                WidenAccessibility,
                TestContext.Current.CancellationToken),
            (solution, cursors) => NaiveReplaceDuplicateMethod.ReplaceAsync(solution, cursors, WidenAccessibility),
            []);
}
