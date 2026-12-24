using RiktigRefactor.CSharp.ReturnFromEachBranch;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Return from Each Branch test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ReturnFromEachBranch</c>.
/// The input marks the variable with the cursor <c>/*|*/</c>, on the variable of the <c>return</c> or on the target of the last assignment of a branch.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ReturnFromEachBranch</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record ReturnFromEachBranchCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static ReturnFromEachBranchCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ReturnFromEachBranchCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ReturnFromEachBranchCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ReturnFromEachBranchCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ReturnFromEachBranchCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ReturnFromEachBranch/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => ReturnFromEachBranchRefactoring.ReturnAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveReturnFromEachBranch.ReturnAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
