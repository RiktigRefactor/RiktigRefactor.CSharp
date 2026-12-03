using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Declares a <c>var</c> local with the selected text before the nearest enclosing statement and replaces the selection with it, with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveExtractVariable
{
    public static async Task<Solution> ExtractAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string newName)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var expression = root!.DescendantNodes().OfType<ExpressionSyntax>().First(node => node.Span == selectedSpan);
        var statement = expression.Ancestors().OfType<StatementSyntax>().First();
        var declaration = $"var {newName} = {text.ToString(selectedSpan)}; ";
        var changes = new[]
        {
            new TextChange(new TextSpan(statement.SpanStart, 0), declaration),
            new TextChange(selectedSpan, newName),
        };
        return document.WithText(text.WithChanges(changes)).Project.Solution;
    }
}
