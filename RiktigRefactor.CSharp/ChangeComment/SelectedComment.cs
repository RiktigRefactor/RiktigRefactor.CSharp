using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>Finds the comment that a range covers.</summary>
public static class SelectedComment
{
    /// <param name="copies">The syntax tree of the file in each project that compiles it. One that includes the comment is enough.</param>
    public static (WholeComment? Comment, RefusalReason? Refusal) Find(CommentedFile file, IReadOnlyList<SyntaxNode> copies, TextSpan selection)
    {
        var selected = WholeComment.WithoutWhitespaceAround(file.Text, selection);

        // On the line of a directive, a run can go on in code that some of the projects leave out.
        var whole = copies.Select(root => At(root, selected.Start)).OfType<WholeComment>().MaxBy(comment => comment.Span.Length);
        if (whole is null)
        {
            return copies.Any(root => IsLeftOut(root, selected.Start))
                ? (null, file.Refuse(selection, RefusalCodes.PreprocessorRegion, "The selection is in code that the configuration leaves out (`#if`), so nothing tells whether it is a comment."))
                : (null, file.Refuse(selection, RefusalCodes.NotOneWholeComment, "The range does not start with a comment.", "Select exactly one whole comment."));
        }

        return whole.Span == selected
            ? (whole, null)
            : (null, file.Refuse(
                whole.Span,
                RefusalCodes.NotOneWholeComment,
                $"The range is not exactly one whole comment. The whole comment at its start is:\n{file.Text.ToString(whole.Span)}",
                "Select all of it and nothing else. To keep some of its lines, use change-comment with them in the new text."));
    }

    public static WholeComment? At(SyntaxNode root, int position)
        => WholeComment.AllIn(root).FirstOrDefault(comment => comment.Span.Contains(position));

    static bool IsLeftOut(SyntaxNode root, int position)
        => root.DescendantTrivia().Any(trivia => trivia.FullSpan.Contains(position)
            && (trivia.IsKind(SyntaxKind.DisabledTextTrivia) || trivia.GetStructure() is DirectiveTriviaSyntax { IsActive: false }));
}
