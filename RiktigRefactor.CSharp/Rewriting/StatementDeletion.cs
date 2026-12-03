using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>Finds the text to delete to remove a whole statement or directive that is alone on its lines.</summary>
public static class StatementDeletion
{
    /// <summary>The lines of <paramref name="statement"/>, or null if it shares a line with other code, or deleting it would delete a comment or directive.</summary>
    public static TextSpan? LinesOf(SourceText text, SyntaxNode statement)
    {
        var first = text.Lines.GetLineFromPosition(statement.SpanStart);
        var last = text.Lines.GetLineFromPosition(statement.Span.End);
        var before = text.ToString(TextSpan.FromBounds(first.Start, statement.SpanStart));
        var after = text.ToString(TextSpan.FromBounds(statement.Span.End, last.End));
        if (before.Trim().Length > 0 || after.Trim().Length > 0 || HasComment(statement.GetLeadingTrivia()) || HasComment(statement.GetTrailingTrivia()) || HasComment(statement.DescendantTrivia()))
        {
            return null;
        }

        return TextSpan.FromBounds(first.Start, last.EndIncludingLineBreak);
    }

    static bool HasComment(IEnumerable<SyntaxTrivia> trivia)
        => trivia.Any(item => item.IsKind(SyntaxKind.SingleLineCommentTrivia) || item.IsKind(SyntaxKind.MultiLineCommentTrivia) || item.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || item.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) || item.IsDirective);
}
