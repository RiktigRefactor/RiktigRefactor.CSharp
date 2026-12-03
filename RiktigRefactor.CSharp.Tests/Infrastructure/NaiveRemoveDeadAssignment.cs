using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Deletes the statement at the cursor, either the assignment or the declaration of the variable, with no check that the variable is unused or that the value is free of effects.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveRemoveDeadAssignment
{
    public static async Task<Solution> RemoveAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync();
        var text = await document.GetTextAsync();
        var statement = root!.FindToken(position).Parent!.Ancestors().OfType<StatementSyntax>().First();
        var firstLine = text.Lines.GetLineFromPosition(statement.SpanStart);
        var lastLine = text.Lines.GetLineFromPosition(statement.Span.End);
        var deletion = TextSpan.FromBounds(firstLine.Start, lastLine.EndIncludingLineBreak);
        return solution.WithDocumentText(documentId, text.WithChanges(new TextChange(deletion, string.Empty)));
    }
}
