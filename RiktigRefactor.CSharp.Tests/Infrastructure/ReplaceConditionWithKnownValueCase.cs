using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>A case under <c>Cases/ReplaceConditionWithKnownValue</c>, whose input marks the selection with <c>/*[*/</c> and <c>/*]*/</c>.</summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ReplaceConditionWithKnownValue</c>.</param>
/// <param name="NaiveValue">What the naive implementation writes for the selection.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
public record ReplaceConditionWithKnownValueCase(string CaseDirectory, bool? NaiveValue = null, string? RefusalCode = null)
{
    public static ReplaceConditionWithKnownValueCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ReplaceConditionWithKnownValueCase ExpectRefusal(string code) => this with { RefusalCode = code };

    /// <param name="value">The value that someone could take the condition to have.</param>
    public ReplaceConditionWithKnownValueCase NaiveShouldFailWith(bool value) => this with { NaiveValue = value };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ReplaceConditionWithKnownValue/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveValue is not null,
            (solution, documentId, selection) => ReplaceConditionWithKnownValueRefactoring.ReplaceAsync(solution, documentId, TextSpan.FromBounds(selection.Start, selection.End), experimental: true, cancellationToken: TestContext.Current.CancellationToken),
            async (solution, documentId, selection) => solution.WithDocumentText(documentId, (await solution.GetDocument(documentId)!.GetTextAsync()).Replace(TextSpan.FromBounds(selection.Start, selection.End), NaiveValue == true ? "true" : "false")),
            []);
}
