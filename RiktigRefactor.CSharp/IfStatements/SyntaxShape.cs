using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>Compares syntax trees, ignoring positions, white space and comments.</summary>
public static class SyntaxShape
{
    public static bool AreEqual(SyntaxNode first, SyntaxNode second) => Describe(first).SequenceEqual(Describe(second));

    /// <summary>The kinds and numbers of children of all nodes in order, and the text of all tokens, which only equal trees share.</summary>
    static IEnumerable<(int Kind, int Children, string Token)> Describe(SyntaxNode root)
        => root.DescendantNodesAndTokensAndSelf()
            .Select(item => (item.RawKind, item.ChildNodesAndTokens().Count, item.IsToken ? item.AsToken().Text : string.Empty));
}
