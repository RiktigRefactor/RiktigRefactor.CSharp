namespace RiktigRefactor.CSharp.Extraction;

/// <summary>A change to the selection's text as it moves into the function, such as a <c>this</c> that must use the lambda's <c>@this</c> parameter, or a line's indentation.</summary>
/// <param name="Start">The offset in the original document, or relative to the selection's start.</param>
/// <param name="RemovedLength">How many characters to replace: 4 for an explicit <c>this</c>, 0 for an insertion.</param>
/// <param name="Replacement">The text that replaces them, such as <c>@this</c>, or <c>@this.</c> before an implicitly qualified member name.</param>
public record SelectionEdit(int Start, int RemovedLength, string Replacement);
