using System.Text;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>What the file has in place of the old comment.</summary>
public static class CommentLayout
{
    /// <summary>The new text with its further lines in the column of the old comment, and with the line breaks of the file.</summary>
    public static string ForNewText(string newText, SourceText text, WholeComment old)
    {
        var lines = SourceText.From(newText.Trim()).Lines.Select(line => line.ToString()).ToList();
        var further = WithoutCommonIndentation([.. lines.Skip(1)]);
        var hasStars = lines[0].StartsWith("/*", StringComparison.Ordinal) && further.Any(line => line.Length > 0) && further.All(line => line.Length == 0 || line[0] == '*');
        var indentation = IndentationTo(text, old.Span.Start) + (hasStars ? " " : string.Empty);
        return string.Join(LineBreakOf(text, old.FirstLine), further.Select(line => line.Length == 0 ? line : indentation + line).Prepend(lines[0]));
    }

    /// <summary>The span to replace with a new comment: a line comment goes on to the end of its line.</summary>
    public static TextSpan SpanToReplace(SourceText text, WholeComment old)
        => old.IsBlock ? old.Span : TextSpan.FromBounds(old.Span.Start, text.Lines[old.LastLine].End);

    /// <summary>The span to delete with the comment, and whether code comes after it on its line.</summary>
    public static (TextSpan Span, bool HasCodeAfter) SpanToDelete(SourceText text, WholeComment comment)
    {
        var (first, last) = (text.Lines[comment.FirstLine], text.Lines[comment.LastLine]);
        var isFirstOnLine = WholeComment.IsBlank(text, TextSpan.FromBounds(first.Start, comment.Span.Start));
        var hasCodeAfter = !WholeComment.IsBlank(text, TextSpan.FromBounds(comment.Span.End, last.End));
        if (isFirstOnLine && !hasCodeAfter)
        {
            return (LinesToDelete(text, comment), false);
        }

        var (before, after) = (comment.Span.Start, comment.Span.End);
        while (before > first.Start && char.IsWhiteSpace(text[before - 1]))
        {
            before--;
        }

        while (after < last.End && char.IsWhiteSpace(text[after]))
        {
            after++;
        }

        if (!hasCodeAfter)
        {
            return (TextSpan.FromBounds(before, last.End), false);
        }

        if (isFirstOnLine)
        {
            return (TextSpan.FromBounds(comment.Span.Start, after), true);
        }

        var needsNoSpace = text[before - 1] is '(' or '[' || text[after] is ')' or ']' or ';' or ',';
        if (needsNoSpace)
        {
            return (TextSpan.FromBounds(before, after), true);
        }

        var hasSpaceAfter = after > comment.Span.End;
        return (TextSpan.FromBounds(hasSpaceAfter ? before : comment.Span.Start, comment.Span.End), true);
    }

    /// <summary>The lines of the comment, and the smaller of the groups of blank lines before and after it, or both at the start or the end of the file.</summary>
    static TextSpan LinesToDelete(SourceText text, WholeComment comment)
    {
        var (first, last) = (comment.FirstLine, comment.LastLine);
        while (first > 0 && WholeComment.IsBlank(text, text.Lines[first - 1].Span))
        {
            first--;
        }

        while (last < text.Lines.Count - 1 && WholeComment.IsBlank(text, text.Lines[last + 1].Span))
        {
            last++;
        }

        if (first > 0 && last < text.Lines.Count - 1)
        {
            var moreAreAfter = last - comment.LastLine >= comment.FirstLine - first;
            (first, last) = moreAreAfter ? (first, comment.LastLine) : (comment.FirstLine, last);
        }

        return TextSpan.FromBounds(text.Lines[first].Start, text.Lines[last].EndIncludingLineBreak);
    }

    static List<string> WithoutCommonIndentation(List<string> lines)
    {
        var indentations = lines.Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line[..^line.TrimStart().Length]).ToList();
        var common = indentations.MinBy(indentation => indentation.Length) ?? string.Empty;
        while (!indentations.All(indentation => indentation.StartsWith(common, StringComparison.Ordinal)))
        {
            common = common[..^1];
        }

        return [.. lines.Select(line => string.IsNullOrWhiteSpace(line) ? string.Empty : line[common.Length..])];
    }

    /// <summary>As wide as what is before the comment on its line, with a space for each character that is not whitespace.</summary>
    static string IndentationTo(SourceText text, int position)
        => string.Concat(text.ToString(TextSpan.FromBounds(text.Lines.GetLineFromPosition(position).Start, position)).EnumerateRunes().Select(character => Rune.IsWhiteSpace(character) ? character.ToString() : " "));

    static string LineBreakOf(SourceText text, int lineNumber)
    {
        var line = text.Lines[lineNumber].EndIncludingLineBreak > text.Lines[lineNumber].End ? text.Lines[lineNumber] : text.Lines[0];
        return line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
    }
}
