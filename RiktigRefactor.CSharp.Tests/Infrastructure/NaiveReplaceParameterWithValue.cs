using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Moves the first call's argument into the method as a local and deletes the argument from every call it can find, the same way the real refactoring does, but with no preconditions and no verification.
/// It takes the first call's argument text whatever it is, and leaves alone any reference that is not a call.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveReplaceParameterWithValue
{
    public static async Task<Solution> ReplaceAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position);
        var parameter = symbol as IParameterSymbol ?? throw new InvalidOperationException("The cursor is not on a parameter.");
        var method = (IMethodSymbol)parameter.ContainingSymbol;
        var changesByDocument = new Dictionary<DocumentId, List<TextChange>>();

        string? literalText = null;
        foreach (var referenced in await SymbolFinder.FindReferencesAsync(method, solution))
        {
            foreach (var location in referenced.Locations)
            {
                var root = await location.Document.GetSyntaxRootAsync();
                var invocation = root!.FindNode(location.Location.SourceSpan).Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault();
                if (invocation is null)
                {
                    continue;
                }

                var arguments = invocation.ArgumentList.Arguments;
                var argument = arguments.FirstOrDefault(candidate => candidate.NameColon?.Name.Identifier.Text == parameter.Name)
                    ?? (arguments.Count > parameter.Ordinal ? arguments[parameter.Ordinal] : null);
                if (argument is null)
                {
                    continue;
                }

                literalText ??= argument.Expression.ToString();
                Add(changesByDocument, location.Document.Id, new TextChange(RemovalSpan(arguments, argument), string.Empty));
            }
        }

        var declaration = (MethodDeclarationSyntax)method.DeclaringSyntaxReferences.Single().GetSyntax();
        var parameterSyntax = declaration.ParameterList.Parameters[parameter.Ordinal];
        var parameters = declaration.ParameterList.Parameters;
        var declarationDocumentId = solution.GetDocumentId(declaration.SyntaxTree)!;
        Add(changesByDocument, declarationDocumentId, new TextChange(RemovalSpan(parameters, parameterSyntax), string.Empty));
        Add(changesByDocument, declarationDocumentId, new TextChange(new TextSpan(declaration.Body!.OpenBraceToken.Span.End, 0), $" {parameterSyntax.Type} {parameter.Name} = {literalText};"));

        foreach (var (changedDocumentId, changes) in changesByDocument)
        {
            var text = await solution.GetDocument(changedDocumentId)!.GetTextAsync();
            solution = solution.WithDocumentText(changedDocumentId, text.WithChanges(changes));
        }

        return solution;
    }

    static void Add(Dictionary<DocumentId, List<TextChange>> changesByDocument, DocumentId documentId, TextChange change)
    {
        if (!changesByDocument.TryGetValue(documentId, out var changes))
        {
            changes = [];
            changesByDocument[documentId] = changes;
        }

        changes.Add(change);
    }

    static TextSpan RemovalSpan<TNode>(SeparatedSyntaxList<TNode> list, TNode node)
        where TNode : SyntaxNode
    {
        var index = list.IndexOf(node);
        if (list.Count == 1)
        {
            return node.Span;
        }

        return index > 0
            ? TextSpan.FromBounds(list.GetSeparator(index - 1).SpanStart, node.Span.End)
            : TextSpan.FromBounds(node.SpanStart, list.GetSeparator(0).Span.End + 1);
    }
}
