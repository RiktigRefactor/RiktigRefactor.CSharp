using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>Finds the member or type that a comment is about, to name it in the commit message.</summary>
public static class CommentedDeclaration
{
    /// <returns>The declaration right below the comment, or else the innermost one around it, or null when there is none.</returns>
    public static async Task<ISymbol?> FindAsync(Document document, TextSpan selection, CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var start = WholeComment.WithoutWhitespaceAround(text, selection).Start;
        foreach (var id in document.GetLinkedDocumentIds().Prepend(document.Id))
        {
            var copy = document.Project.Solution.GetDocument(id)!;
            var root = (await copy.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
            if (SelectedComment.At(root, start) is not { } comment)
            {
                continue;
            }

            var model = (await copy.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            return DeclarationsOf(root, text, comment).Select(declaration => SymbolOf(model, declaration, cancellationToken)).FirstOrDefault(symbol => symbol?.Name.Length > 0);
        }

        return null;
    }

    static IEnumerable<MemberDeclarationSyntax> DeclarationsOf(SyntaxNode root, SourceText text, WholeComment comment)
    {
        var below = DeclarationBelow(root, text, comment);
        var around = root.DescendantNodes(node => node.FullSpan.Contains(comment.Span)).OfType<MemberDeclarationSyntax>().Where(declaration => declaration.Span.Contains(comment.Span)).Reverse();
        return below is null ? around : around.Prepend(below);
    }

    static MemberDeclarationSyntax? DeclarationBelow(SyntaxNode root, SourceText text, WholeComment comment)
    {
        var isAloneOnItsLines = WholeComment.IsBlank(text, TextSpan.FromBounds(text.Lines[comment.FirstLine].Start, comment.Span.Start))
            && WholeComment.IsBlank(text, TextSpan.FromBounds(comment.Span.End, text.Lines[comment.LastLine].End));
        if (!isAloneOnItsLines || comment.LastLine + 1 >= text.Lines.Count)
        {
            return null;
        }

        var nextLine = text.Lines[comment.LastLine + 1];
        return root.DescendantNodes().OfType<MemberDeclarationSyntax>().FirstOrDefault(declaration => declaration is not GlobalStatementSyntax
            && nextLine.Span.Contains(declaration.SpanStart)
            && WholeComment.IsBlank(text, TextSpan.FromBounds(nextLine.Start, declaration.SpanStart)));
    }

    static ISymbol? SymbolOf(SemanticModel model, MemberDeclarationSyntax declaration, CancellationToken cancellationToken)
        => declaration is BaseFieldDeclarationSyntax field
            ? model.GetDeclaredSymbol(field.Declaration.Variables[0], cancellationToken)
            : model.GetDeclaredSymbol(declaration, cancellationToken);
}
