using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Declares the new variable with `var`, and gives its name to every later use of the old one in the text up to its next assignment, with no preconditions and no verification.</summary>
public static class NaiveSplitVariable
{
    public static async Task<Solution> SplitAsync(Solution solution, DocumentId documentId, int position, string newName)
    {
        var document = solution.GetDocument(documentId)!;
        var root = (await document.GetSyntaxRootAsync())!;
        var target = (IdentifierNameSyntax)root.FindToken(position).Parent!;
        var renamed = root.DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => name.SpanStart > target.Parent!.Span.End && name.Identifier.ValueText == target.Identifier.ValueText)
            .TakeWhile(name => name.Parent is not AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax } assignment || assignment.Left != name || assignment.OperatorToken.Text != "=");
        var changes = renamed.Select(name => new TextChange(name.Span, newName)).Prepend(new TextChange(target.Span, "var " + newName));
        return solution.WithDocumentText(documentId, (await document.GetTextAsync()).WithChanges(changes));
    }
}
