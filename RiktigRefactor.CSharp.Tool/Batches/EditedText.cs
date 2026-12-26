using System.Text;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>A file that several actions edit one after another, which knows where each part of its text comes from, so that places in the original file can be found in the current text, and each action's share of the edits is known.</summary>
public class EditedText(string original)
{
    List<Piece> _pieces = original.Length == 0 ? [] : [new Kept(0, original.Length)];

    public string Original { get; } = original;

    public string Current => string.Concat(this._pieces.Select(piece => piece switch
    {
        Kept kept => Original.Substring(kept.Start, kept.Length),
        Added added => added.Text,
        _ => string.Empty,
    }));

    public EditedText Copy() => new(Original) { _pieces = this._pieces };

    /// <summary>The actions that wrote or deleted text which an edit of <paramref name="span"/> in the current text would touch.</summary>
    public IReadOnlySet<int> OwnersTouchedBy(TextSpan span)
    {
        var owners = new HashSet<int>();
        foreach (var (piece, start) in WithStarts())
        {
            var end = start + piece.CurrentLength;
            var isTouched = piece.CurrentLength == 0
                ? start > span.Start && start < span.End
                : span.IsEmpty ? start < span.Start && span.Start < end : start < span.End && span.Start < end;
            if (isTouched && piece is Written written)
            {
                owners.Add(written.Owner);
            }
        }

        return owners;
    }

    /// <summary>Makes the edits of an action, whose spans are in the current text and do not overlap.</summary>
    public void Apply(IEnumerable<TextChange> edits, int owner)
    {
        foreach (var edit in edits.Reverse().OrderByDescending(edit => edit.Span.Start))
        {
            Replace(edit.Span, edit.NewText ?? string.Empty, owner);
        }
    }

    void Replace(TextSpan span, string newText, int owner)
    {
        SplitAt(span.Start);
        SplitAt(span.End);
        var before = new List<Piece>();
        var replaced = new List<Piece>();
        var after = new List<Piece>();
        var pieces = WithStarts().ToList();
        for (var index = 0; index < pieces.Count; index++)
        {
            // A piece without text belongs to the text that was written instead of it, which comes after it.
            var (piece, start) = pieces[index];
            var next = index + 1 < pieces.Count ? pieces[index + 1].Piece : null;
            var isOnlyDeleted = piece is Dropped && next is not Added;
            var isBefore = start < span.Start || (start == span.Start && isOnlyDeleted && !span.IsEmpty);
            var isInside = !isBefore && start < span.End;
            (isBefore ? before : isInside ? replaced : after).Add(piece);
        }

        this._pieces =
        [
            .. before,
            .. replaced.Select(piece => piece switch
            {
                Kept kept => new Dropped(kept.Start, kept.Length, owner),
                Dropped dropped => dropped with { Owner = owner },
                _ => null,
            }).OfType<Piece>(),
            .. newText.Length > 0 ? [new Added(newText, owner)] : Array.Empty<Piece>(),
            .. after,
        ];
    }

    void SplitAt(int position)
    {
        var index = 0;
        foreach (var (piece, start) in WithStarts())
        {
            var offset = position - start;
            if (offset > 0 && offset < piece.CurrentLength)
            {
                Piece[] halves = piece is Kept kept
                    ? [new Kept(kept.Start, offset), new Kept(kept.Start + offset, kept.Length - offset)]
                    : [(Added)piece with { Text = ((Added)piece).Text[..offset] }, (Added)piece with { Text = ((Added)piece).Text[offset..] }];
                this._pieces = [.. this._pieces.Take(index), .. halves, .. this._pieces.Skip(index + 1)];
                return;
            }

            index++;
        }
    }

    /// <summary>Where a selection or cursor of the original file is now, or null if some of what it is in was replaced by an action other than those in <paramref name="renames"/>, which only give a name another spelling.</summary>
    public TextSpan? Find(TextSpan span, Func<int, bool> renames)
    {
        var start = FindStart(span.Start, renames);
        var end = span.IsEmpty ? start : FindEnd(span.End, renames);
        return start is { } from && end is { } to && from <= to ? TextSpan.FromBounds(from, to) : null;
    }

    int? FindStart(int position, Func<int, bool> renames)
    {
        foreach (var (piece, start) in WithStarts())
        {
            switch (piece)
            {
                case Kept kept when kept.Start <= position && position < kept.Start + kept.Length:
                    return start + position - kept.Start;
                case Dropped dropped when dropped.Start <= position && position < dropped.Start + dropped.Length:
                    return renames(dropped.Owner) ? start : null;
            }
        }

        return position == Original.Length ? WithStarts().Sum(item => item.Piece.CurrentLength) : null;
    }

    int? FindEnd(int position, Func<int, bool> renames)
    {
        var pieces = WithStarts().ToList();
        for (var index = 0; index < pieces.Count; index++)
        {
            var (piece, start) = pieces[index];
            switch (piece)
            {
                case Kept kept when kept.Start < position && position <= kept.Start + kept.Length:
                    return start + position - kept.Start;
                case Dropped dropped when dropped.Start < position && position <= dropped.Start + dropped.Length:
                    var next = index + 1 < pieces.Count ? pieces[index + 1].Piece : null;
                    return !renames(dropped.Owner) || position != dropped.Start + dropped.Length ? null
                        : next is Added added && added.Owner == dropped.Owner ? start + added.Text.Length
                        : start;
            }
        }

        return null;
    }

    /// <summary>The place in the original file of a position in the current text, or the nearest one before it.</summary>
    public int ToOriginal(int position)
    {
        var last = 0;
        foreach (var (piece, start) in WithStarts())
        {
            if (start > position)
            {
                break;
            }

            last = piece switch
            {
                Kept kept => kept.Start + Math.Min(position - start, kept.Length),
                Dropped dropped => dropped.Start,
                _ => last,
            };
        }

        return last;
    }

    /// <summary>The edits that make the current text from the original one.</summary>
    /// <param name="owner">The action whose share to give, or null for all edits, where edits next to each other are one.</param>
    public IReadOnlyList<TextChange> Edits(int? owner = null)
    {
        var edits = new List<TextChange>();
        var position = 0;
        int? current = null;
        var isOpen = false;
        var start = 0;
        var text = new StringBuilder();
        foreach (var piece in this._pieces.Append(new Kept(Original.Length, 0)))
        {
            var pieceOwner = (piece as Written)?.Owner;
            if (isOpen && (pieceOwner is null || (owner is not null && pieceOwner != current)))
            {
                Close();
            }

            if (pieceOwner is not null && !isOpen)
            {
                (isOpen, current, start) = (true, pieceOwner, position);
            }

            text.Append((piece as Added)?.Text);
            position += piece switch
            {
                Kept kept => kept.Length,
                Dropped dropped => dropped.Length,
                _ => 0,
            };
        }

        return edits;

        void Close()
        {
            var change = new TextChange(TextSpan.FromBounds(start, position), text.ToString());
            if ((owner is null || current == owner) && !(change.Span.IsEmpty && change.NewText!.Length == 0))
            {
                edits.Add(change);
            }

            text.Clear();
            isOpen = false;
        }
    }

    IEnumerable<(Piece Piece, int Start)> WithStarts()
    {
        var start = 0;
        foreach (var piece in this._pieces)
        {
            yield return (piece, start);
            start += piece.CurrentLength;
        }
    }

    abstract record Piece(int CurrentLength);

    /// <summary>Text of the original file that is still there.</summary>
    record Kept(int Start, int Length) : Piece(Length);

    abstract record Written(int Owner, int CurrentLength) : Piece(CurrentLength);

    /// <summary>Text of the original file that an action deleted. What it wrote instead comes after it.</summary>
    record Dropped(int Start, int Length, int Owner) : Written(Owner, 0);

    record Added(string Text, int Owner) : Written(Owner, Text.Length);
}
