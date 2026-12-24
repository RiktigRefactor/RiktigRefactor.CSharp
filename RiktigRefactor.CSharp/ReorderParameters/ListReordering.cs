using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>
/// Writes the items of a list between parentheses in another order.
/// The comments next to an item move with it; the whitespace and the commas stay where they are.
/// </summary>
public class ListReordering
{
    readonly DocumentId _document;
    readonly SourceText _text;
    readonly TextSpan _inside;
    readonly string _startOfNewLine;
    readonly List<Item> _items = [];
    readonly List<Place> _places = [];
    readonly HashSet<int> _endsOfLineComments;
    readonly string _textBeforeItems;

    ListReordering(DocumentId document, SourceText text, IReadOnlyList<SyntaxNode> items)
    {
        this._document = document;
        this._text = text;
        var open = items[0].GetFirstToken().GetPreviousToken();
        this._inside = TextSpan.FromBounds(open.Span.End, items[^1].GetLastToken().GetNextToken().SpanStart);
        var line = text.Lines.GetLineFromPosition(open.SpanStart).ToString();
        this._startOfNewLine = (text.ToString().Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n") + line[..(line.Length - line.TrimStart().Length)] + "    ";

        this._endsOfLineComments = [.. items.SelectMany(item => new[] { item.GetFirstToken().GetPreviousToken(), item.GetFirstToken(), item.GetLastToken(), item.GetLastToken().GetNextToken() })
            .SelectMany(token => token.LeadingTrivia.Concat(token.TrailingTrivia))
            .Where(trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
            .Select(trivia => trivia.Span.End)];

        var start = this._inside.Start + LengthOfCommentsOnSameLine(open, items[0].GetFirstToken());
        this._textBeforeItems = text.ToString(TextSpan.FromBounds(this._inside.Start, start));
        foreach (var item in items)
        {
            start = AddItem(item, start, isLast: item == items[^1]);
        }
    }

    /// <param name="items">All the items of the list, in the written order.</param>
    /// <param name="newOrder">For each place, the index of the item that comes there.</param>
    public static SourceEdit Write(DocumentId document, SourceText text, IReadOnlyList<SyntaxNode> items, IReadOnlyList<int> newOrder)
    {
        var list = new ListReordering(document, text, items);
        return SourceEdit.Replace(document, list._inside, [.. list.Pieces(newOrder)]);
    }

    /// <returns>Where the text of the next item starts.</returns>
    int AddItem(SyntaxNode item, int start, bool isLast)
    {
        var first = item.GetFirstToken();
        var last = item.GetLastToken();
        var next = last.GetNextToken();
        var firstComment = Comments(TextSpan.FromBounds(start, item.SpanStart), first.GetPreviousToken(), first).FirstOrDefault();
        var itemStart = firstComment == default ? item.SpanStart : firstComment.SpanStart;
        var lastComment = Comments(TextSpan.FromBounds(item.Span.End, next.SpanStart), last, next).LastOrDefault();
        var itemEnd = lastComment == default ? item.Span.End : lastComment.Span.End;
        var spaceBefore = this._text.ToString(TextSpan.FromBounds(start, itemStart));
        if (isLast)
        {
            var isLineComment = lastComment.IsKind(SyntaxKind.SingleLineCommentTrivia) && !this._text.ToString(TextSpan.FromBounds(item.Span.End, itemEnd)).Contains('\n', StringComparison.Ordinal);
            var end = isLineComment ? item.Span.End : itemEnd;
            this._items.Add(new Item(TextSpan.FromBounds(itemStart, end), TextSpan.FromBounds(end, itemEnd)));
            this._places.Add(new Place(spaceBefore, this._text.ToString(TextSpan.FromBounds(itemEnd, next.SpanStart))));
            return next.SpanStart;
        }

        var commentsAfter = new TextSpan(next.Span.End, LengthOfCommentsOnSameLine(next, next.GetNextToken()));
        this._items.Add(new Item(TextSpan.FromBounds(itemStart, itemEnd), commentsAfter));
        this._places.Add(new Place(spaceBefore, this._text.ToString(TextSpan.FromBounds(itemEnd, next.SpanStart))));
        return commentsAfter.End;
    }

    List<SourcePiece> Pieces(IReadOnlyList<int> newOrder)
    {
        var pieces = new List<SourcePiece> { new LiteralPiece(this._textBeforeItems) };
        var isAfterLineComment = false;
        for (var index = 0; index < newOrder.Count; index++)
        {
            var place = this._places[index];
            var item = this._items[newOrder[index]];
            AddText(place.SpaceBefore);
            AddItem(item.Text);
            if (index == newOrder.Count - 1)
            {
                AddItem(item.CommentsAfter);
                AddText(place.SpaceAfter);
            }
            else
            {
                AddText(place.SpaceAfter);
                pieces.Add(new LiteralPiece(","));
                AddItem(item.CommentsAfter);
            }
        }

        return pieces;

        void AddText(string text)
        {
            var startsNewLine = text.TrimStart(' ', '\t') is ['\r' or '\n', ..];
            pieces.Add(new LiteralPiece(isAfterLineComment && !startsNewLine ? this._startOfNewLine + text.TrimStart(' ', '\t') : text));
            isAfterLineComment = false;
        }

        void AddItem(TextSpan span)
        {
            if (!span.IsEmpty)
            {
                pieces.Add(new CopyPiece(this._document, span));
                isAfterLineComment = this._endsOfLineComments.Contains(span.End);
            }
        }
    }

    /// <summary>The comments after <paramref name="token"/>, with the spaces before them, if a line break follows them; otherwise they belong to what follows.</summary>
    static int LengthOfCommentsOnSameLine(SyntaxToken token, SyntaxToken next)
    {
        var end = 0;
        foreach (var trivia in token.TrailingTrivia.Concat(next.LeadingTrivia))
        {
            if (IsComment(trivia))
            {
                end = trivia.Span.End;
            }
            else if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                return end == 0 ? 0 : end - token.Span.End;
            }
        }

        return 0;
    }

    static IEnumerable<SyntaxTrivia> Comments(TextSpan span, SyntaxToken before, SyntaxToken after)
        => before.TrailingTrivia.Concat(after.LeadingTrivia).Where(trivia => IsComment(trivia) && span.Contains(trivia.Span));

    static bool IsComment(SyntaxTrivia trivia)
        => trivia.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia or SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia;

    /// <param name="Text">The item, with the comments before it, and those between it and the comma.</param>
    /// <param name="CommentsAfter">The comments after its comma, at the end of the line, with the spaces before them.</param>
    record Item(TextSpan Text, TextSpan CommentsAfter);

    record Place(string SpaceBefore, string SpaceAfter);
}
