using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Groups the parameters the way the real refactoring does, but textually and with no preconditions and no verification.
/// It rewrites reads, replaces the grouped arguments by position, and ignores names, overloads, assignments and everything else.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveExtractObjectFromArguments
{
    public static async Task<Solution> ExtractAsync(Solution solution, DocumentId documentId, int position, IReadOnlyList<string> parameterNames, string typeName, string? parameterName)
    {
        var document = solution.GetDocument(documentId)!;
        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position);
        var method = symbol as IMethodSymbol ?? throw new InvalidOperationException("The cursor is not on a method.");
        var newParameterName = parameterName ?? char.ToLowerInvariant(typeName[0]) + typeName[1..];
        var grouped = parameterNames.Select(name => method.Parameters.Single(parameter => parameter.Name == name)).OrderBy(parameter => parameter.Ordinal).ToList();
        var changesByDocument = new Dictionary<DocumentId, List<TextChange>>();

        foreach (var referenced in await SymbolFinder.FindReferencesAsync(method, solution))
        {
            foreach (var location in referenced.Locations)
            {
                var root = await location.Document.GetSyntaxRootAsync();
                var invocation = root!.FindNode(location.Location.SourceSpan).Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault();
                if (invocation is null || invocation.ArgumentList.Arguments.Count <= grouped[^1].Ordinal)
                {
                    continue;
                }

                var arguments = invocation.ArgumentList.Arguments;
                var span = TextSpan.FromBounds(arguments[grouped[0].Ordinal].SpanStart, arguments[grouped[^1].Ordinal].Span.End);
                var text = await location.Document.GetTextAsync();
                Add(changesByDocument, location.Document.Id, new TextChange(span, $"new {typeName}({text.ToString(span)})"));
            }
        }

        var declaration = (MethodDeclarationSyntax)method.DeclaringSyntaxReferences.Single().GetSyntax();
        var declarationDocumentId = solution.GetDocumentId(declaration.SyntaxTree)!;
        var parameters = declaration.ParameterList.Parameters;
        var parameterSpan = TextSpan.FromBounds(parameters[grouped[0].Ordinal].SpanStart, parameters[grouped[^1].Ordinal].Span.End);
        Add(changesByDocument, declarationDocumentId, new TextChange(parameterSpan, $"{typeName} {newParameterName}"));

        var model = (await solution.GetDocument(declarationDocumentId)!.GetSemanticModelAsync())!;
        foreach (var name in (declaration.Body ?? (SyntaxNode?)declaration.ExpressionBody)!.DescendantNodes().OfType<IdentifierNameSyntax>())
        {
            if (grouped.Any(parameter => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, parameter)))
            {
                Add(changesByDocument, declarationDocumentId, new TextChange(name.Span, $"{newParameterName}.{MemberName(name.Identifier.ValueText)}"));
            }
        }

        var members = string.Join(", ", grouped.Select(parameter => $"{parameters[parameter.Ordinal].Type} {MemberName(parameter.Name)}"));
        var containingType = declaration.Parent!;
        Add(changesByDocument, declarationDocumentId, new TextChange(new TextSpan(containingType.Span.End, 0), $"\n\npublic record {typeName}({members});"));

        foreach (var (changedDocumentId, changes) in changesByDocument)
        {
            var text = await solution.GetDocument(changedDocumentId)!.GetTextAsync();
            solution = solution.WithDocumentText(changedDocumentId, text.WithChanges(changes));
        }

        return solution;
    }

    static string MemberName(string parameterName) => char.ToUpperInvariant(parameterName[0]) + parameterName[1..];

    static void Add(Dictionary<DocumentId, List<TextChange>> changesByDocument, DocumentId documentId, TextChange change)
    {
        if (!changesByDocument.TryGetValue(documentId, out var changes))
        {
            changes = [];
            changesByDocument[documentId] = changes;
        }

        changes.Add(change);
    }
}
