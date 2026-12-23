using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>Changes the indentation of the lines of a file, except lines that begin inside a string or a comment, whose text is not the tool's to change.</summary>
public class Reindentation
{
    readonly SourceText _text;
    readonly DocumentId _document;
    readonly List<TextSpan> _spansToKeep;

    public Reindentation(CursorContext context)
    {
        this._text = context.Text;
        this._document = context.Document.Id;
        this._spansToKeep = [.. SpansOfStringsAndComments(context.Root).Where(SpansLines)];
    }

    /// <summary>The whitespace that the line of <paramref name="position"/> starts with.</summary>
    public string IndentationAt(int position)
    {
        var line = this._text.ToString(this._text.Lines.GetLineFromPosition(position).Span);
        return line[..(line.Length - line.TrimStart().Length)];
    }

    /// <summary>The line break that ends the line of <paramref name="position"/>.</summary>
    public string LineBreakAt(int position)
    {
        var line = this._text.Lines.GetLineFromPosition(position);
        return line.EndIncludingLineBreak == line.End ? "\n" : this._text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
    }

    public bool StartsItsLine(int position)
        => string.IsNullOrWhiteSpace(this._text.ToString(TextSpan.FromBounds(this._text.Lines.GetLineFromPosition(position).Start, position)));

    /// <summary>One level of indentation, as the statements of <paramref name="ifStatement"/> are indented, or as the code around it suggests.</summary>
    public string LevelIn(IfStatementSyntax ifStatement)
    {
        var outer = IndentationAt(ifStatement.SpanStart);
        var firstInside = (ifStatement.Statement as BlockSyntax)?.Statements.FirstOrDefault() ?? ifStatement.Statement;
        var inner = IndentationAt(firstInside.SpanStart);
        if (inner.Length > outer.Length && inner.StartsWith(outer, StringComparison.Ordinal) && StartsItsLine(firstInside.SpanStart))
        {
            return inner[outer.Length..];
        }

        return outer.Contains('\t', StringComparison.Ordinal) ? "\t" : "    ";
    }

    /// <summary>Replaces the indentation <paramref name="from"/> with <paramref name="to"/> on every line that begins in <paramref name="span"/> after its start.</summary>
    public IEnumerable<SourceEdit> ReindentInPlace(TextSpan span, string from, string to)
        => LinesBeginningIn(span)
            .Where(line => CanReindent(line, from))
            .Select(line => ReplaceIndentation(line, from, to));

    SourceEdit ReplaceIndentation(TextLine line, string from, string to)
    {
        if (to.StartsWith(from, StringComparison.Ordinal))
        {
            return SourceEdit.Insert(this._document, line.Start + from.Length, new LiteralPiece(to[from.Length..]));
        }

        return from.StartsWith(to, StringComparison.Ordinal)
            ? SourceEdit.Delete(this._document, TextSpan.FromBounds(line.Start + to.Length, line.Start + from.Length))
            : SourceEdit.Replace(this._document, new TextSpan(line.Start, from.Length), new LiteralPiece(to));
    }

    /// <summary>The text of <paramref name="lines"/>, which starts at the start of a line, with the indentation <paramref name="from"/> replaced by <paramref name="to"/>.</summary>
    public IEnumerable<SourcePiece> MovedTo(TextSpan lines, string from, string to)
    {
        var lineStart = this._text.Lines.GetLineFromPosition(lines.Start);
        while (lineStart.Start < lines.End)
        {
            var start = lineStart.Start;
            if (CanReindent(lineStart, from))
            {
                yield return new LiteralPiece(to);
                start += from.Length;
            }

            yield return new CopyPiece(this._document, TextSpan.FromBounds(start, Math.Min(lineStart.EndIncludingLineBreak, lines.End)));
            if (lineStart.LineNumber + 1 == this._text.Lines.Count)
            {
                yield break;
            }

            lineStart = this._text.Lines[lineStart.LineNumber + 1];
        }
    }

    bool CanReindent(TextLine line, string from)
    {
        var text = this._text.ToString(line.Span);
        return !string.IsNullOrWhiteSpace(text)
            && text.StartsWith(from, StringComparison.Ordinal)
            && !this._spansToKeep.Any(span => span.Start < line.Start && line.Start < span.End);
    }

    IEnumerable<TextLine> LinesBeginningIn(TextSpan span)
    {
        for (var number = this._text.Lines.GetLineFromPosition(span.Start).LineNumber + 1; number < this._text.Lines.Count && this._text.Lines[number].Start < span.End; number++)
        {
            yield return this._text.Lines[number];
        }
    }

    bool SpansLines(TextSpan span) => this._text.Lines.GetLineFromPosition(span.Start).LineNumber != this._text.Lines.GetLineFromPosition(span.End).LineNumber;

    static IEnumerable<TextSpan> SpansOfStringsAndComments(SyntaxNode root)
        => root.DescendantNodes().OfType<InterpolatedStringExpressionSyntax>().Select(text => text.Span)
            .Concat(root.DescendantTokens().Select(token => token.Span))
            .Concat(root.DescendantTrivia().Where(trivia => !trivia.IsKind(SyntaxKind.EndOfLineTrivia) && !trivia.IsKind(SyntaxKind.WhitespaceTrivia)).Select(trivia => trivia.Span));
}
