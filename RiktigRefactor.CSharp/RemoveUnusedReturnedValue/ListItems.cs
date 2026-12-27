using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

public static class ListItems
{
    /// <summary>The item, with the separator before it, or after it for the first one.</summary>
    public static TextSpan RemovalSpan(SyntaxNodeOrTokenList withSeparators, int index)
        => index == 0
            ? TextSpan.FromBounds(withSeparators[0].Span.Start, withSeparators[2].Span.Start)
            : TextSpan.FromBounds(withSeparators[(index * 2) - 1].Span.Start, withSeparators[index * 2].Span.End);
}
