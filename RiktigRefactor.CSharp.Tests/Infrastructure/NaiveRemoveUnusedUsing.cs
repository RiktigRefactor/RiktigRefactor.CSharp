using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Deletes the using directive's text under the cursor, and checks nothing: not whether the compiler calls it unnecessary, nor whether a name still binds.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveRemoveUnusedUsing
{
    public static async Task<Solution> RemoveAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var directive = root!.FindToken(position).Parent!.AncestorsAndSelf().OfType<UsingDirectiveSyntax>().First();
        return document.WithText(text.WithChanges(new TextChange(directive.Span, string.Empty))).Project.Solution;
    }
}
