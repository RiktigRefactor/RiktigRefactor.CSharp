using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Extract Variable test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ExtractVariable</c>.
/// The input marks the selection with <c>/*[*/</c> and <c>/*]*/</c>, and each additional occurrence with <c>/*additionalOccurrences:[*/</c> and <c>/*additionalOccurrences:]*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ExtractVariable</c>, such as <c>expression/basic</c>.</param>
/// <param name="NewName">The name of the new variable.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the extraction should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive extraction must produce a program that fails.</param>
public record ExtractVariableCase(string CaseDirectory, string NewName = "extracted", string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    OccurrenceOptions Occurrences { get; init; } = new();

    int? ReplacedOccurrences { get; init; }

    IReadOnlyList<string>? RefusedPlaces { get; init; }

    string? Suggestion { get; init; }

    IReadOnlyList<string> SimilarPlaces { get; init; } = [];

    public static ExtractVariableCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ExtractVariableCase Named(string newName) => this with { NewName = newName };

    public ExtractVariableCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ExtractVariableCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ExtractVariableCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ExtractVariableCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public ExtractVariableCase ReplacingAll(int count = 0) => this with { Occurrences = Occurrences with { All = true }, ReplacedOccurrences = count == 0 ? null : count };

    public ExtractVariableCase AllowingFewerEvaluations() => this with { Occurrences = Occurrences with { AllowFewerEvaluations = true } };

    /// <param name="places">Every place that prevents the extraction, as <c>file:line</c>.</param>
    public ExtractVariableCase ExpectRefusalAt(string code, params string[] places) => this with { RefusalCode = code, RefusedPlaces = places };

    public ExtractVariableCase ExpectSuggestion(string part) => this with { Suggestion = part };

    /// <param name="places">Every expression that the result says looks like the replaced ones and stays, as <c>file:line</c> in the input.</param>
    public ExtractVariableCase ExpectSimilarAt(params string[] places) => this with { SimilarPlaces = places };

    public ExtractVariableCase ExpectNoSuggestion() => this with { Suggestion = string.Empty };

    public async Task RunAsync()
    {
        RefactoringResult? result = null;
        await CaseRunner.RunAsync(
            "ExtractVariable/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            ExtractConstantCase.StripMarkers,
            async (solution, markers) => result = await ExtractVariableRefactoring.ExtractAsync(
                solution,
                TestWorkspace.FindDocument(solution, markers.Selected.File),
                SpanOf(markers),
                NewName,
                experimental: true,
                AllowCallerInfoChanges,
                Occurrences with { Additional = markers.Additional },
                TestContext.Current.CancellationToken),
            (solution, markers) => NaiveExtractVariable.ExtractAsync(solution, TestWorkspace.FindDocument(solution, markers.Selected.File), SpanOf(markers), NewName),
            CallerInfoWarnings ?? [],
            RefusedPlaces);

        if (Suggestion is not null)
        {
            Assert.All(result!.Reasons, reason => Assert.Contains(Suggestion, reason.Suggestion ?? string.Empty));
            Assert.True(Suggestion.Length > 0 || result.Reasons.All(reason => reason.Suggestion is null));
        }

        if (RefusalCode is null)
        {
            Assert.Equal(SimilarPlaces, result!.Warnings.Where(warning => warning.Code == WarningCodes.SimilarExpressionLeft).Select(warning => $"{warning.Location!.File}:{warning.Location.Start.Line}"));
            Assert.Equal(ReplacedOccurrences, result!.ReplacedOccurrences);
            Assert.Equal(Occurrences.AllowFewerEvaluations, result.Warnings.Any(warning => warning.Code == WarningCodes.FewerEvaluations));
        }
    }

    static TextSpan SpanOf(ExtractConstantCase.Markers markers) => TextSpan.FromBounds(markers.Selected.Start, markers.Selected.End);
}
