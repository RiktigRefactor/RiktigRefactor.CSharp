using RiktigRefactor.CSharp.ReplaceParameterWithValue;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Replace Parameter with Value test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ReplaceParameterWithValue</c>.
/// The input marks the parameter with the cursor <c>/*|*/</c>, on its declaration or on a use in the body.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ReplaceParameterWithValue</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record ReplaceParameterWithValueCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, IReadOnlyDictionary<string, IReadOnlyList<string>>? Projects = null, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static ReplaceParameterWithValueCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ReplaceParameterWithValueCase InProjects(IReadOnlyDictionary<string, IReadOnlyList<string>> projects) => this with { Projects = projects };

    public ReplaceParameterWithValueCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ReplaceParameterWithValueCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ReplaceParameterWithValueCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ReplaceParameterWithValueCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ReplaceParameterWithValue/" + CaseDirectory,
            Projects,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => ReplaceParameterWithValueRefactoring.ReplaceAsync(solution, documentId, selection.Start, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveReplaceParameterWithValue.ReplaceAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);
}
