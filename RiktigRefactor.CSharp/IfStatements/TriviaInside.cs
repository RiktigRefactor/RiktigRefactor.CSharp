using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>Finds the comments and directives in a span of code.</summary>
public static class TriviaInside
{
    static readonly SyntaxKind[] CommentKinds =
    [
        SyntaxKind.SingleLineCommentTrivia, SyntaxKind.MultiLineCommentTrivia,
        SyntaxKind.SingleLineDocumentationCommentTrivia, SyntaxKind.MultiLineDocumentationCommentTrivia,
    ];

    static readonly SyntaxKind[] ConditionalDirectiveKinds =
    [
        SyntaxKind.IfDirectiveTrivia, SyntaxKind.ElifDirectiveTrivia, SyntaxKind.ElseDirectiveTrivia, SyntaxKind.EndIfDirectiveTrivia,
    ];

    public static bool IsComment(SyntaxTrivia trivia) => CommentKinds.Contains(trivia.Kind());

    public static RefusalReason? FindComment(SyntaxNode root, TextSpan span)
        => Inside(root, span).Where(IsComment)
            .Select(comment => CursorContext.RefuseAt(comment.GetLocation(), RefusalCodes.CommentWouldBeLost, $"The change has no place for the comment `{comment}`."))
            .FirstOrDefault();

    public static RefusalReason? FindDirective(SyntaxNode root, TextSpan span)
        => FindDirective(root, span, _ => true);

    /// <summary>Finds a directive that chooses which code is compiled, such as <c>#if</c>.</summary>
    public static RefusalReason? FindConditionalDirective(SyntaxNode node)
        => FindDirective(node, node.Span, trivia => ConditionalDirectiveKinds.Contains(trivia.Kind()));

    static RefusalReason? FindDirective(SyntaxNode root, TextSpan span, Func<SyntaxTrivia, bool> isWanted)
        => Inside(root, span).Where(trivia => trivia.IsDirective && isWanted(trivia))
            .Select(directive => CursorContext.RefuseAt(directive.GetLocation(), RefusalCodes.PreprocessorRegion, $"The directive `{directive.ToString().Trim()}` is inside the code to change, or next to where it changes, which may be other code in another configuration."))
            .FirstOrDefault();

    /// <summary>True if code that this configuration leaves out mentions <paramref name="name"/>.</summary>
    public static bool LeftOutCodeMentions(SyntaxNode node, string name)
        => node.DescendantTrivia(descendIntoTrivia: true)
            .Where(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia))
            .Any(trivia => SyntaxFactory.ParseTokens(trivia.ToString()).Any(token => token.ValueText == name));

    static IEnumerable<SyntaxTrivia> Inside(SyntaxNode root, TextSpan span)
        => root.DescendantTrivia(node => node.FullSpan.IntersectsWith(span)).Where(trivia => span.Contains(trivia.Span) && !trivia.Span.IsEmpty);
}
