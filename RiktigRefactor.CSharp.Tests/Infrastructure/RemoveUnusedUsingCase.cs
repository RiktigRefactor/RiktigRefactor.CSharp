using RiktigRefactor.CSharp.RemoveUnusedUsing;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Remove Unused Using test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/RemoveUnusedUsing</c>.
/// The input marks the using directive with the cursor <c>/*|*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/RemoveUnusedUsing</c>, such as <c>success/unused-namespace</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record RemoveUnusedUsingCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static RemoveUnusedUsingCase InDirectory(string caseDirectory) => new(caseDirectory);

    public RemoveUnusedUsingCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public RemoveUnusedUsingCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public RemoveUnusedUsingCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public RemoveUnusedUsingCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "RemoveUnusedUsing/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => RemoveUnusedUsingRefactoring.RemoveAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveRemoveUnusedUsing.RemoveAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
