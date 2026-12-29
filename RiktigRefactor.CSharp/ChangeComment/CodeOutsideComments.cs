using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>Everything that the compiler reads in a file besides comments and the whitespace between tokens.</summary>
public static class CodeOutsideComments
{
    /// <summary>
    /// The syntax tree as a list: each node with how many children it has, each token with its text, and between them the directives and the code that the configuration leaves out.
    /// </summary>
    /// <param name="edited">What the change replaces, or what it writes. Code that is left out is compared without it, since another project can include the comment.</param>
    public static IEnumerable<(SyntaxKind Kind, string Text)> Of(SyntaxNode root, TextSpan edited)
        => root.DescendantNodesAndTokensAndSelf().SelectMany(item => item.AsNode() is { } node
            ? [(node.Kind(), $"{node.ChildNodesAndTokens().Count}{StateOf(node)}")]
            : PartsOf(item.AsToken(), edited));

    /// <summary>What the parser knows of a directive besides its tokens.</summary>
    static string StateOf(SyntaxNode node)
        => $"{(node as DirectiveTriviaSyntax)?.IsActive}{(node as BranchingDirectiveTriviaSyntax)?.BranchTaken}";

    static IEnumerable<(SyntaxKind Kind, string Text)> PartsOf(SyntaxToken token, TextSpan edited)

        => [
            .. token.LeadingTrivia.SelectMany(trivia => PartsOf(trivia, edited)),
            (token.Kind(), token.Text),
            .. token.TrailingTrivia.SelectMany(trivia => PartsOf(trivia, edited)),
        ];

    static IEnumerable<(SyntaxKind Kind, string Text)> PartsOf(SyntaxTrivia trivia, TextSpan edited)
        => trivia switch
        {
            _ when trivia.IsKind(SyntaxKind.WhitespaceTrivia) || trivia.IsKind(SyntaxKind.EndOfLineTrivia) || Comments.IsComment(trivia) => [],
            _ when trivia.IsKind(SyntaxKind.DisabledTextTrivia) => TextOutside(trivia, edited) is { Length: > 0 } text ? [(trivia.Kind(), text)] : [],
            _ when trivia.GetStructure() is { } structure => Of(structure, edited),
            _ => [(trivia.Kind(), trivia.ToString())],
        };

    static string TextOutside(SyntaxTrivia trivia, TextSpan edited)
        => trivia.Span.Intersection(edited) is { } inside
            ? trivia.ToString().Remove(inside.Start - trivia.SpanStart, inside.Length)
            : trivia.ToString();
}
