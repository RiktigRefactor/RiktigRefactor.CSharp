using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>A text that the code of a program spells, whole or in constants next to each other that are joined.</summary>
/// <param name="Place">The whole expression that the text is a part of.</param>
/// <param name="IsOnlyShown">Whether it is written directly in a call that only shows it to people.</param>
public record SpelledText(string Value, SyntaxNode Place, bool IsOnlyShown);
