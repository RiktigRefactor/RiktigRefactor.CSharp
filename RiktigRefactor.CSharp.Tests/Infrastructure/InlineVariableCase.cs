using RiktigRefactor.CSharp.InlineVariable;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Inline Variable test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/InlineVariable</c>.
/// The input marks the variable with the cursor <c>/*|*/</c>, on its declaration or a use.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/InlineVariable</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record InlineVariableCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static InlineVariableCase InDirectory(string caseDirectory) => new(caseDirectory);

    public InlineVariableCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public InlineVariableCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public InlineVariableCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public InlineVariableCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "InlineVariable/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => InlineVariableRefactoring.InlineAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveInlineVariable.InlineAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
