using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Takes the first of two values out of the tuple type, every tuple and every deconstruction in the file, whatever they are for, with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveRemoveUnusedReturnedValue
{
    public static async Task<Solution> RemoveAsync(Solution solution, DocumentId documentId, int position)
    {
        _ = position;
        var document = solution.GetDocument(documentId)!;
        var root = (await document.GetSyntaxRootAsync())!;
        var changes = new List<TextChange>();
        foreach (var node in root.DescendantNodes())
        {
            var kept = node switch
            {
                TupleTypeSyntax { Elements: [_, var second] } => second.Type,
                TupleExpressionSyntax { Arguments: [_, var second] } => second.Expression,
                ParenthesizedVariableDesignationSyntax { Variables: [_, var second] } => (SyntaxNode)second,
                _ => null,
            };
            if (kept is not null)
            {
                changes.Add(new TextChange(TextSpan.FromBounds(node.SpanStart, kept.SpanStart), string.Empty));
                changes.Add(new TextChange(TextSpan.FromBounds(kept.Span.End, node.Span.End), string.Empty));
            }
        }

        return solution.WithDocumentText(documentId, (await document.GetTextAsync()).WithChanges(changes.OrderBy(change => change.Span.Start)));
    }
}
