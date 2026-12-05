using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks that objects of anonymous types keep their member names.
/// The names decide which objects have the same type, and so which can be equal, and `ToString` prints them.
/// </summary>
public static class AnonymousMemberNames
{
    /// <param name="newSolution">The old solution with names changed, so it has the same expressions in the same order.</param>
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var documentId in newSolution.GetChanges(oldSolution).GetProjectChanges().SelectMany(changes => changes.GetChangedDocuments()))
        {
            var oldMembers = await MembersAsync(oldSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false);
            var newMembers = await MembersAsync(newSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false);
            var (changed, _) = oldMembers.Zip(newMembers).FirstOrDefault(pair => pair.First.Name != pair.Second.Name);
            if (changed.Syntax is not null)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"The member `{changed.Name}` of an anonymous type would get another name, which decides what its objects can be equal to and what they print.",
                    Ranges.FromSpan(changed.Syntax.SyntaxTree, changed.Syntax.Span),
                    null);
            }
        }

        return null;
    }

    static async Task<List<(SyntaxNode Syntax, string? Name)>> MembersAsync(Document document, CancellationToken cancellationToken)
    {
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        return [.. root.DescendantNodes().OfType<AnonymousObjectMemberDeclaratorSyntax>().Select(member => ((SyntaxNode)member, model.GetDeclaredSymbol(member, cancellationToken)?.Name))];
    }
}
