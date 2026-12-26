using System.Text;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractConstant;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Extract Constant test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ExtractConstant</c>.
/// The input marks the selected literal with <c>/*[*/</c> and <c>/*]*/</c>, and each additional occurrence with <c>/*additionalOccurrences:[*/</c> and <c>/*additionalOccurrences:]*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ExtractConstant</c>, such as <c>success/string-literal</c>.</param>
/// <param name="ConstantName">The name the new constant gets.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the extraction should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive extraction must produce a program that fails.</param>
public record ExtractConstantCase(string CaseDirectory, string ConstantName, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    const string AdditionalStart = "/*additionalOccurrences:[*/";
    const string AdditionalEnd = "/*additionalOccurrences:]*/";
    static readonly string[] MarkerTokens = [SelectionMarkers.RangeStart, SelectionMarkers.RangeEnd, AdditionalStart, AdditionalEnd];

    public static ExtractConstantCase InDirectory(string caseDirectory, string constantName) => new(caseDirectory, constantName);

    public ExtractConstantCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ExtractConstantCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ExtractConstantCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ExtractConstantCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ExtractConstant/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            StripMarkers,
            (solution, markers) => ExtractConstantRefactoring.ExtractAsync(
                solution,
                TestWorkspace.FindDocument(solution, markers.Selected.File),
                TextSpan.FromBounds(markers.Selected.Start, markers.Selected.End),
                ConstantName,
                markers.Additional,
                experimental: true,
                AllowCallerInfoChanges,
                TestContext.Current.CancellationToken),
            (solution, markers) => NaiveExtractConstant.ExtractAsync(
                solution,
                TestWorkspace.FindDocument(solution, markers.Selected.File),
                TextSpan.FromBounds(markers.Selected.Start, markers.Selected.End),
                ConstantName,
                markers.Additional),
            CallerInfoWarnings ?? []);

    public static (IReadOnlyDictionary<string, string> Files, Markers Markers) StripMarkers(IReadOnlyDictionary<string, string> files)
    {
        var cleanFiles = new Dictionary<string, string>(StringComparer.Ordinal);
        Selection? selected = null;
        var additional = new List<TextSpan>();
        var additionalStarts = new Stack<int>();
        foreach (var (name, text) in files)
        {
            var clean = new StringBuilder();
            int? selectedStart = null;
            var position = 0;
            while (position < text.Length)
            {
                var marker = MarkerTokens.FirstOrDefault(token => string.CompareOrdinal(text, position, token, 0, token.Length) == 0);
                if (marker is null)
                {
                    clean.Append(text[position]);
                    position++;
                    continue;
                }

                position += marker.Length;
                if (marker == SelectionMarkers.RangeStart)
                {
                    selectedStart = clean.Length;
                }
                else if (marker == SelectionMarkers.RangeEnd)
                {
                    selected = new Selection(name, selectedStart!.Value, clean.Length);
                }
                else if (marker == AdditionalStart)
                {
                    additionalStarts.Push(clean.Length);
                }
                else
                {
                    additional.Add(TextSpan.FromBounds(additionalStarts.Pop(), clean.Length));
                }
            }

            cleanFiles[name] = clean.ToString();
        }

        return (cleanFiles, new Markers(selected ?? throw new InvalidOperationException("No selection marker."), additional));
    }

    public record Markers(Selection Selected, IReadOnlyList<TextSpan> Additional);
}
