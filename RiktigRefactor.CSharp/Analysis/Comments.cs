using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Recognizes comments, including documentation comments.</summary>
public static class Comments
{
    static readonly SyntaxKind[] Kinds =
    [
        SyntaxKind.SingleLineCommentTrivia, SyntaxKind.MultiLineCommentTrivia,
        SyntaxKind.SingleLineDocumentationCommentTrivia, SyntaxKind.MultiLineDocumentationCommentTrivia,
    ];

    public static bool IsComment(SyntaxTrivia trivia) => Kinds.Contains(trivia.Kind());

    /// <summary>The text of a comment without the indentation of its lines, which a change can adjust.</summary>
    public static string TextOf(SyntaxTrivia comment) => string.Join('\n', comment.ToFullString().Trim().Split('\n').Select(line => line.Trim()));
}
