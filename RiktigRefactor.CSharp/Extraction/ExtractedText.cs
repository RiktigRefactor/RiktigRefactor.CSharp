using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>The text that replaces the selection, the function's declaration when that is somewhere else, and how offsets in the original document map into the changed one.</summary>
/// <param name="ReplacedSpan">The span of the original document that <paramref name="NewText"/> replaces.</param>
/// <param name="NewText">The call of the function; for an immediately-invoked lambda, with the lambda in it.</param>
/// <param name="CallSiteDeclarationsSpan">The span, relative to the new document, of the call site's assignment, which declares the variables the selection declared and the code after it uses.</param>
/// <param name="DeclarationsSpan">The span, relative to the new document, holding the function's type parameters and parameters, and the locals it declares for variables from outside.</param>
/// <param name="BodyStart">The offset, in the new document, where the selection's own text starts.</param>
/// <param name="BodyEdits">Edits applied to the selection's text, as offsets relative to the selection's start.</param>
public record ExtractedText(TextSpan ReplacedSpan, string NewText, TextSpan CallSiteDeclarationsSpan, TextSpan DeclarationsSpan, int BodyStart, IReadOnlyList<SelectionEdit> BodyEdits)
{
    /// <summary>The function's declaration, when it is not part of <see cref="NewText"/>: the offset in the original document, at or after the end of <see cref="ReplacedSpan"/>, where it is inserted, and its text.</summary>
    public (int Position, string Text)? InsertedFunction { get; init; }

    /// <summary>
    /// Declarations outside the selection that the function declares again for the selected code, such as type parameters:
    /// the offset of each in the original document, and of its counterpart in the new one.
    /// </summary>
    public IReadOnlyDictionary<int, int> DeclarationsRepeatedInFunction { get; init; } = new Dictionary<int, int>();

    public int Delta => NewText.Length - ReplacedSpan.Length;

    /// <summary>The span of <see cref="NewText"/> in the new document.</summary>
    public TextSpan CallSpan => new(ReplacedSpan.Start, NewText.Length);

    /// <summary>The span of the inserted function in the new document, or null when the function is part of <see cref="NewText"/>.</summary>
    public TextSpan? InsertedFunctionSpan => InsertedFunction is var (position, text) ? new TextSpan(position + Delta, text.Length) : null;

    /// <summary>The changes to the original document, in order.</summary>
    public IReadOnlyList<TextChange> Changes => InsertedFunction is var (position, text)
        ? [new TextChange(ReplacedSpan, NewText), new TextChange(new TextSpan(position, 0), text)]
        : [new TextChange(ReplacedSpan, NewText)];

    /// <summary>Maps an offset in the original document to the same character in the new one. Offsets inside the selection move into the function's body.</summary>
    public int MapOffset(int oldOffset)
    {
        if (oldOffset < ReplacedSpan.Start)
        {
            return oldOffset;
        }

        if (oldOffset >= ReplacedSpan.End)
        {
            var isAfterInsertedFunction = InsertedFunction is var (position, _) && oldOffset >= position;
            return oldOffset + Delta + (isAfterInsertedFunction ? InsertedFunction!.Value.Text.Length : 0);
        }

        var relative = oldOffset - ReplacedSpan.Start;
        var shift = BodyEdits
            .Where(edit => edit.RemovedLength == 0 ? edit.Start <= relative : edit.Start + edit.RemovedLength <= relative)
            .Sum(edit => edit.Replacement.Length - edit.RemovedLength);
        return BodyStart + relative + shift;
    }
}
