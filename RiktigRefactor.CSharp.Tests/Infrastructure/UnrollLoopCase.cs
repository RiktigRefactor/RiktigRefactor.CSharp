using RiktigRefactor.CSharp.UnrollLoop;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Unroll Loop test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/UnrollLoop</c>.
/// The input marks the loop with the cursor <c>/*|*/</c>, on its header.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/UnrollLoop</c>, such as <c>for/ascending</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record UnrollLoopCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static UnrollLoopCase InDirectory(string caseDirectory) => new(caseDirectory);

    public UnrollLoopCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public UnrollLoopCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public UnrollLoopCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public UnrollLoopCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "UnrollLoop/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => UnrollLoopRefactoring.UnrollAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveUnrollLoop.UnrollAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
