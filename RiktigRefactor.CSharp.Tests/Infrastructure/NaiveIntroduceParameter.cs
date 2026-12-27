using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Adds a parameter at the end, uses it in place of the expression, and writes the text of the expression as the last argument of every call it can find, with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveIntroduceParameter
{
    public static async Task<Solution> IntroduceAsync(Solution solution, DocumentId documentId, TextSpan selection, string newName)
    {
        var model = (await solution.GetDocument(documentId)!.GetSemanticModelAsync())!;
        var root = await model.SyntaxTree.GetRootAsync();
        var expression = root.DescendantNodes().OfType<ExpressionSyntax>().First(node => node.Span == selection);
        var declaration = expression.Ancestors().First(ancestor => ancestor is LocalFunctionStatementSyntax or MethodDeclarationSyntax);
        var parameters = declaration is LocalFunctionStatementSyntax local ? local.ParameterList : ((MethodDeclarationSyntax)declaration).ParameterList;
        var function = model.GetDeclaredSymbol(declaration)!;
        var changes = new Dictionary<DocumentId, List<TextChange>>();
        void Add(DocumentId document, TextSpan span, string text)
        {
            changes.TryAdd(document, []);
            changes[document].Add(new TextChange(span, text));
        }

        Add(documentId, selection, newName);
        Add(documentId, new TextSpan(parameters.CloseParenToken.SpanStart, 0), $"{(parameters.Parameters.Count == 0 ? string.Empty : ", ")}{model.GetTypeInfo(expression).Type!.ToMinimalDisplayString(model, parameters.SpanStart)} {newName}");
        foreach (var location in (await SymbolFinder.FindReferencesAsync(function, solution)).SelectMany(referenced => referenced.Locations))
        {
            var callerRoot = await location.Document.GetSyntaxRootAsync();
            if (callerRoot!.FindNode(location.Location.SourceSpan).Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault()?.ArgumentList is { } arguments)
            {
                Add(location.Document.Id, new TextSpan(arguments.CloseParenToken.SpanStart, 0), (arguments.Arguments.Count == 0 ? string.Empty : ", ") + expression);
            }
        }

        foreach (var (changed, inDocument) in changes)
        {
            var text = await solution.GetDocument(changed)!.GetTextAsync();
            solution = solution.WithDocumentText(changed, text.WithChanges(inDocument.OrderBy(change => change.Span.Start)));
        }

        return solution;
    }
}
