using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds code that may turn a reference into a pointer: <c>unsafe</c> code, <c>extern</c> (native) methods, and the methods of <c>Unsafe</c> and <c>MemoryMarshal</c>.</summary>
public static class UnsafeCode
{
    public static bool IsIn(SyntaxNode root) => root.DescendantTokens().Any(IsUnsafeCodeToken);

    static bool IsUnsafeCodeToken(SyntaxToken token)
        => token.IsKind(SyntaxKind.UnsafeKeyword)
            || token.IsKind(SyntaxKind.ExternKeyword)
            || (token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText is "Unsafe" or "MemoryMarshal");
}
