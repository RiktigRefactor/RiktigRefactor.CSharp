using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>
/// The selection markers of a file, as "Selection markers" in the specification's `test-case-format.md` says:
/// the comments <c>/*|*/</c> for a cursor and <c>/*[*/</c> … <c>/*]*/</c> for a range, with a label before the sign for a further location, such as <c>/*keep:|*/</c>.
/// </summary>
/// <param name="Text">The text of the file without its markers.</param>
/// <param name="Selections">What the markers mark, by positions in <paramref name="Text"/>. The label of the main selection is null.</param>
/// <param name="Removed">Where each marker was in <paramref name="Text"/>, in order, and how long it was.</param>
public partial record SelectionMarkers(string Text, IReadOnlyList<(string? Label, RequestedLocation Location)> Selections, IReadOnlyList<(Position Place, int Length)> Removed)
{
    /// <summary>Reads and removes the markers. Only a comment is one, so a marker in a string or in code that this configuration leaves out is none.</summary>
    /// <param name="file">The file, as messages name it.</param>
    /// <returns>Null if the file has no markers.</returns>
    /// <exception cref="ArgumentException">The markers don't fit together, or the code would not be the same without them.</exception>
    public static SelectionMarkers? Read(string file, SourceText text, SyntaxNode root)
    {
        var markers = root.DescendantTrivia(descendIntoTrivia: true)
            .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
            .Select(trivia => (trivia.Span, Match: Marker().Match(trivia.ToString())))
            .Where(marker => marker.Match.Success)
            .Select(marker => (marker.Span, Label: marker.Match.Groups["label"] is { Success: true } label ? label.Value : null, Sign: marker.Match.Groups["sign"].Value))
            .ToList();
        if (markers.Count == 0)
        {
            return null;
        }

        var clean = text.WithChanges(markers.Select(marker => new TextChange(marker.Span, string.Empty)));
        ThrowIfCodeDiffers(file, root, clean);

        var removed = new List<(Position Place, int Length)>();
        var selections = new List<(string? Label, RequestedLocation Location)>();
        var open = new List<(string? Label, Position Start)>();
        var removedLength = 0;
        foreach (var (span, label, sign) in markers)
        {
            var place = Ranges.ToPosition(clean, span.Start - removedLength);
            removedLength += span.Length;
            removed.Add((place, span.Length));
            if (sign == "|")
            {
                selections.Add((label, new RequestedLocation(file, place, null, null)));
                continue;
            }

            var index = open.FindIndex(started => started.Label == label);
            if (index >= 0 == (sign == "["))
            {
                var original = Ranges.ToPosition(text, span.Start);
                throw new ArgumentException($"`{text.ToString(span)}` at {file}:{original.Line}:{original.Column} has no matching marker: a range is between `/*{label}{(label is null ? "" : ":")}[*/` and `/*{label}{(label is null ? "" : ":")}]*/`.");
            }

            if (sign == "[")
            {
                open.Add((label, place));
                continue;
            }

            selections.Add((label, new RequestedLocation(file, open[index].Start, place, null)));
            open.RemoveAt(index);
        }

        return open.Count == 0
            ? new SelectionMarkers(clean.ToString(), selections, removed)
            : throw new ArgumentException($"A selection marker for the start of a range in `{file}` has no marker for its end.");
    }

    /// <summary>Where a place of the text without markers is in the file, which still has them.</summary>
    public FileRange InFile(FileRange range)
        => range with { Start = InFile(range.Start, isEnd: false), End = InFile(range.End, isEnd: range.Start != range.End) };

    public Position InFile(Position position) => InFile(position, isEnd: false);

    Position InFile(Position position, bool isEnd)
        => position with
        {
            Column = position.Column + Removed
                .Where(marker => marker.Place.Line == position.Line && (isEnd ? marker.Place.Column < position.Column : marker.Place.Column <= position.Column))
                .Sum(marker => marker.Length),
        };

    /// <summary>A marker can be all that is between two tokens, as in <c>return/*|*/x;</c>, and removing it would join them.</summary>
    static void ThrowIfCodeDiffers(string file, SyntaxNode root, SourceText clean)
    {
        var cleanRoot = CSharpSyntaxTree.ParseText(clean, (CSharpParseOptions)root.SyntaxTree.Options).GetRoot();
        if (!TokensOf(root).SequenceEqual(TokensOf(cleanRoot)))
        {
            throw new ArgumentException($"Without its selection markers, the code of `{file}` would be other code. Put a space next to a marker that is between two words or operators, and no marker inside one.");
        }
    }

    static IEnumerable<(int Kind, string Text)> TokensOf(SyntaxNode root)
        => root.DescendantTokens(descendIntoTrivia: true).Select(token => (token.RawKind, token.Text));

    [GeneratedRegex(@"\A/\*(?:(?<label>[A-Za-z]\w*):)?(?<sign>[|\[\]])\*/\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Marker();
}
