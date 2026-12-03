using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Pastes the initializer's text over every use of the local and deletes the declaration, with no preconditions, no parentheses and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveInlineVariable
{
    public static async Task<Solution> InlineAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var local = await SymbolFinder.FindSymbolAtPositionAsync(document, position).ConfigureAwait(false) as ILocalSymbol
            ?? throw new InvalidOperationException("The naive implementation needs the cursor on a local variable.");
        var declarator = (VariableDeclaratorSyntax)local.DeclaringSyntaxReferences[0].GetSyntax();
        var initializerText = text.ToString((declarator.Initializer ?? throw new InvalidOperationException("The naive implementation needs an initializer.")).Value.Span);
        var declaration = declarator.Ancestors().OfType<LocalDeclarationStatementSyntax>().First();
        var changes = root!.DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => SymbolEqualityComparer.Default.Equals(model!.GetSymbolInfo(name).Symbol, local))
            .Select(name => new TextChange(name.Span, initializerText))
            .Append(new TextChange(declaration.FullSpan, string.Empty));
        return document.WithText(text.WithChanges(changes)).Project.Solution;
    }
}
