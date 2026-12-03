using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Replaces the call with the method's returned expression, written in parentheses, with each parameter's text replaced by its argument's text, with no preconditions, no locals and no verification.
/// An argument is then evaluated once for every use of its parameter, possibly out of order or not at all.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveInlineFunction
{
    public static async Task<Solution> InlineAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var call = root!.FindToken(position).Parent!.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().First();
        var method = (IMethodSymbol)model!.GetSymbolInfo(call).Symbol!;
        var declaration = (MethodDeclarationSyntax)method.DeclaringSyntaxReferences[0].GetSyntax();
        var returned = declaration.ExpressionBody?.Expression ?? ((ReturnStatementSyntax)declaration.Body!.Statements[0]).Expression!;
        var argumentTexts = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var index = 0; index < call.ArgumentList.Arguments.Count; index++)
        {
            argumentTexts[method.Parameters[index].Name] = call.ArgumentList.Arguments[index].Expression.ToString();
        }

        var replaced = new System.Text.StringBuilder();
        foreach (var token in returned.DescendantTokens())
        {
            var isParameterUse = token.Parent is IdentifierNameSyntax && argumentTexts.ContainsKey(token.Text);
            replaced.Append(isParameterUse ? "(" + argumentTexts[token.Text] + ")" : token.ToFullString());
        }

        var replacement = "(" + replaced.ToString().Trim() + ")";
        return document.WithText(text.WithChanges(new TextChange(call.Span, replacement))).Project.Solution;
    }
}
