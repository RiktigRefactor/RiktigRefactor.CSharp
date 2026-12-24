using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A test of a refactoring that is given only a cursor, whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases</c>.
/// The input marks the place with the cursor <c>/*|*/</c>.
/// </summary>
/// <param name="Name">The case directory relative to <c>Cases</c>.</param>
/// <param name="Refactor">Runs the refactoring; its last two flags are `experimental` and whether to allow caller information to change.</param>
/// <param name="Naive">The implementation without checks, which edge cases must fail under.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record CursorCase(
    string Name,
    Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> Refactor,
    Func<Solution, DocumentId, int, Task<Solution>> Naive,
    string? RefusalCode = null,
    bool NaiveMustFail = false,
    bool AllowCallerInfoChanges = false,
    IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public CursorCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public CursorCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public CursorCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public CursorCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            Name,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => Refactor(solution, documentId, selection.Start, true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => Naive(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
