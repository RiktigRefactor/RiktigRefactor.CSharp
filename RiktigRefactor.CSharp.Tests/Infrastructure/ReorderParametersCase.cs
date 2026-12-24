using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Reorder Parameters test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ReorderParameters</c>.
/// The input marks the function with the cursor <c>/*|*/</c>, on its declaration or on a call.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ReorderParameters</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record ReorderParametersCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false)
{
    /// <summary>Gets the parameters, in the new order.</summary>
    IReadOnlyList<string> ParameterNames { get; init; } = [];

    IReadOnlyDictionary<string, IReadOnlyList<string>>? Projects { get; init; }

    bool AllowEvaluationOrderChanges { get; init; }

    bool AllowCallerInfoChanges { get; init; }

    IReadOnlyList<string> EvaluationOrderWarnings { get; init; } = [];

    IReadOnlyList<string> CallerInfoWarnings { get; init; } = [];

    IReadOnlyList<string>? RefusedPlaces { get; init; }

    public static ReorderParametersCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ReorderParametersCase WithOrder(params string[] parameterNames) => this with { ParameterNames = parameterNames };

    public ReorderParametersCase InProjects(IReadOnlyDictionary<string, IReadOnlyList<string>> projects) => this with { Projects = projects };

    public ReorderParametersCase AllowingEvaluationOrderChanges() => this with { AllowEvaluationOrderChanges = true };

    public ReorderParametersCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose arguments are evaluated in another order.</param>
    public ReorderParametersCase ExpectEvaluationOrderWarningsAt(params string[] calls) => this with { EvaluationOrderWarnings = calls };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ReorderParametersCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ReorderParametersCase ExpectRefusal(string code) => this with { RefusalCode = code };

    /// <param name="calls">Every call, as <c>file:line</c> in the input, that the refusal must report.</param>
    public ReorderParametersCase RefusedAt(params string[] calls) => this with { RefusedPlaces = calls };

    public ReorderParametersCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public async Task RunAsync()
    {
        RefactoringResult? result = null;
        await CaseRunner.RunAsync(
            "ReorderParameters/" + CaseDirectory,
            Projects,
            RefusalCode,
            NaiveMustFail,
            async (solution, documentId, selection) => result = await ReorderParametersRefactoring.ReorderAsync(solution, documentId, selection.Start, ParameterNames, AllowEvaluationOrderChanges, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveReorderParameters.ReorderAsync(solution, documentId, selection.Start, ParameterNames),
            CallerInfoWarnings,
            RefusedPlaces);
        Assert.Equal(EvaluationOrderWarnings, result!.Warnings.Where(warning => warning.Code == WarningCodes.EvaluationOrderChanged).Select(warning => $"{warning.Location!.File}:{warning.Location.Start.Line}"));
    }
}
