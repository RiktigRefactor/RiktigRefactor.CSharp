using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.IfStatements;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>
/// Whether a comment is only a comment in every configuration, also one that is not loaded.
/// Between two directives, another configuration reads either the same code or none, unless a comment or a string goes on past a line that is a directive where that text is left out.
/// Where it reads none, it still looks for lines that start with <c>#</c>.
/// </summary>
public static class CommentsInEveryConfiguration
{
    public static bool HaveDirectiveLineIn(SyntaxNode root, WholeComment comment)
        => comment.IsBlock && IsBetweenIfAndEndIf(root, comment.Span.Start) && HasLineWithNumberSign(root.SyntaxTree.GetText().ToString(comment.Span));

    public static bool HaveUnfinishedText(SyntaxNode root)
        => root.DescendantTrivia().Any(trivia => trivia.IsKind(SyntaxKind.IfDirectiveTrivia)) && ConditionalSymbols.Read(root).HaveUnfinishedText();

    static bool IsBetweenIfAndEndIf(SyntaxNode root, int position)
    {
        var directives = root.DescendantTrivia().Where(trivia => trivia.SpanStart < position).ToList();
        return directives.Count(trivia => trivia.IsKind(SyntaxKind.IfDirectiveTrivia)) > directives.Count(trivia => trivia.IsKind(SyntaxKind.EndIfDirectiveTrivia));
    }

    static bool HasLineWithNumberSign(string comment)
        => SourceText.From(comment).Lines.Any(line => line.ToString().TrimStart().StartsWith('#'));
}
