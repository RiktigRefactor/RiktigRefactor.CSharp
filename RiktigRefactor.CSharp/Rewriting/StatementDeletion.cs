using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>Finds the text to delete to remove a whole statement or directive that is alone on its lines.</summary>
public static class StatementDeletion
{
    /// <summary>
    /// The lines of <paramref name="statement"/>, or null if it shares a line with other code or with a comment that goes on outside its lines, or has a directive.
    /// Comments on its lines are deleted with it; those above it stay.
    /// </summary>
    public static TextSpan? LinesOf(SourceText text, SyntaxNode statement)
    {
        var lines = TextSpan.FromBounds(text.Lines.GetLineFromPosition(statement.SpanStart).Start, text.Lines.GetLineFromPosition(statement.Span.End).EndIncludingLineBreak);
        var tokenBefore = statement.GetFirstToken().GetPreviousToken();
        var tokenAfter = statement.GetLastToken().GetNextToken();
        var sharesLine = tokenBefore.Span.End > lines.Start || (!tokenAfter.Span.IsEmpty && tokenAfter.SpanStart < lines.End);
        var trivia = statement.DescendantTrivia().Concat(tokenBefore.TrailingTrivia).Concat(tokenAfter.LeadingTrivia);
        return sharesLine || trivia.Any(item => item.IsDirective ? lines.IntersectsWith(item.Span) : Comments.IsComment(item) && GoesOnOutside(item.Span, lines))
            ? null
            : lines;
    }

    static bool GoesOnOutside(TextSpan comment, TextSpan lines) => lines.OverlapsWith(comment) && !lines.Contains(comment);
}
