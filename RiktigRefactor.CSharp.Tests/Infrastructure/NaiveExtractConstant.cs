using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Substitutes the name for the selected text and declares a constant at the top of the enclosing type, with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveExtractConstant
{
    public static async Task<Solution> ExtractAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string name, IReadOnlyList<TextSpan> additionalOccurrences)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var selected = root!.FindNode(selectedSpan);
        var typeName = model!.GetTypeInfo(selected).Type?.ToDisplayString() ?? "int";
        var containingType = selected.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault();
        var declarationPosition = containingType?.OpenBraceToken.Span.End ?? 0;
        var declaration = $" private const {typeName} {name} = {text.ToString(selectedSpan)};";
        var changes = new List<TextChange> { new(new TextSpan(declarationPosition, 0), declaration) };
        changes.AddRange(new[] { selectedSpan }.Concat(additionalOccurrences).Select(span => new TextChange(span, name)));
        return document.WithText(text.WithChanges(changes)).Project.Solution;
    }
}
