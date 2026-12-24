using RiktigRefactor.CSharp.RemoveDeadAssignment;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Remove Dead Assignment test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/RemoveDeadAssignment</c>.
/// The input marks the variable with the cursor <c>/*|*/</c>, on the target of the assignment or on the declared variable.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/RemoveDeadAssignment</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record RemoveDeadAssignmentCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static RemoveDeadAssignmentCase InDirectory(string caseDirectory) => new(caseDirectory);

    public RemoveDeadAssignmentCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public RemoveDeadAssignmentCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public RemoveDeadAssignmentCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public RemoveDeadAssignmentCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "RemoveDeadAssignment/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => RemoveDeadAssignmentRefactoring.RemoveAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveRemoveDeadAssignment.RemoveAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
