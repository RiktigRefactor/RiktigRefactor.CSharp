using RiktigRefactor.CSharp.IntroduceGuardClause;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Introduce Guard Clause test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/IntroduceGuardClause</c>.
/// The input marks the `if` with the cursor <c>/*|*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/IntroduceGuardClause</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record IntroduceGuardClauseCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static IntroduceGuardClauseCase InDirectory(string caseDirectory) => new(caseDirectory);

    public IntroduceGuardClauseCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public IntroduceGuardClauseCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public IntroduceGuardClauseCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public IntroduceGuardClauseCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "IntroduceGuardClause/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => IntroduceGuardClauseRefactoring.IntroduceAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveIntroduceGuardClause.IntroduceAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
