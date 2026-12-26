using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>Finds the comments that a change deletes. Losing one is no reason to refuse, but the result warns about it.</summary>
public static class LostComments
{
    const int MostCharactersToShow = 60;

    /// <summary>True for a name in a documentation comment that <paramref name="rewrite"/> deletes.</summary>
    public static bool Contain(RewrittenSolution rewrite, SimpleNameSyntax name)
        => name.IsPartOfStructuredTrivia()
            && name.Ancestors().OfType<DocumentationCommentTriviaSyntax>().FirstOrDefault() is { } comment
            && rewrite.OldSolution.GetDocumentId(comment.SyntaxTree) is { } document
            && rewrite.MapOld(document, comment.SpanStart) is null;

    /// <summary>Warns about every deleted comment, unless the new text that the change writes has the same one, such as when it keeps one of several copies of a statement.</summary>
    public static async Task<IReadOnlyList<Warning>> FindAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var written = rewrite.FileEdits
            .SelectMany(edit => SyntaxFactory.ParseTokens(edit.NewText))
            .SelectMany(token => token.LeadingTrivia.Concat(token.TrailingTrivia))
            .Where(Comments.IsComment)
            .Select(Comments.TextOf)
            .ToHashSet(StringComparer.Ordinal);
        var warnings = new List<Warning>();
        foreach (var document in rewrite.OriginalDocuments)
        {
            var root = await rewrite.OldSolution.GetDocument(document)!.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            warnings.AddRange(root!.DescendantTrivia()
                .Where(trivia => Comments.IsComment(trivia) && rewrite.MapOld(document, trivia.SpanStart) is null && !written.Contains(Comments.TextOf(trivia)))
                .Select(WarningAbout));
        }

        return warnings;
    }

    public static Warning WarningAbout(SyntaxTrivia comment)
        => new(WarningCodes.CommentLost, $"The change drops the comment `{Shorten(Comments.TextOf(comment))}`.", Ranges.FromLocation(comment.GetLocation()));

    static string Shorten(string comment)
    {
        var line = comment.Split('\n')[0];
        return line == comment && line.Length <= MostCharactersToShow ? comment : $"{line[..Math.Min(line.Length, MostCharactersToShow)]}...";
    }
}
