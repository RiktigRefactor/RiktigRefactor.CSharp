using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>Finds the strings that the compiler makes of names, with <c>nameof</c>, <c>[CallerMemberName]</c> and <c>[CallerArgumentExpression]</c>, and that a rename changes.</summary>
public static class NameTextChanges
{
    const string MayBecomeData = "The string may become data, such as a key or a stored value.";

    /// <param name="newSolution">The old solution with names changed, so it has the same expressions in the same order.</param>
    /// <param name="renamed">What is renamed, in the old solution.</param>
    public static async Task<IReadOnlyList<NameTextChange>> FindAsync(Solution oldSolution, Solution newSolution, IReadOnlyCollection<ISymbol> renamed, CancellationToken cancellationToken)
    {
        var changes = new List<NameTextChange>();

        // Each of these strings comes from text around it, so it can change only in a file that changes.
        foreach (var documentId in newSolution.GetChanges(oldSolution).GetProjectChanges().SelectMany(project => project.GetChangedDocuments()))
        {
            var oldModel = (await oldSolution.GetDocument(documentId)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            var newModel = (await newSolution.GetDocument(documentId)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            changes.AddRange(FindNameOfs(oldModel, newModel, cancellationToken));
            changes.AddRange(CallerInfoChanges.FindInRenamedCode(oldModel, newModel, cancellationToken).Select(Describe));
        }

        changes.AddRange(await DisabledCallerMemberNames.FindAsync(oldSolution, renamed, cancellationToken).ConfigureAwait(false));
        return [.. changes
            .OrderBy(change => change.Location.File, StringComparer.Ordinal)
            .ThenBy(change => change.Location.Start.Line)
            .ThenBy(change => change.Location.Start.Column)];
    }

    static IEnumerable<NameTextChange> FindNameOfs(SemanticModel oldModel, SemanticModel newModel, CancellationToken cancellationToken)
    {
        var oldNameOfs = NameOfs(oldModel, cancellationToken);
        var newNameOfs = NameOfs(newModel, cancellationToken);
        for (var index = 0; index < oldNameOfs.Count; index++)
        {
            var (nameOf, oldText) = oldNameOfs[index];
            var newText = newNameOfs.Count == oldNameOfs.Count ? newNameOfs[index].Text : null;
            if (newText != oldText)
            {
                yield return new NameTextChange(
                    Ranges.FromSpan(nameOf.SyntaxTree, nameOf.Span),
                    $"`{ShortText.Of(nameOf)}` would give {Quote(newText)} instead of {Quote(oldText)}. {MayBecomeData}",
                    oldModel.GetOperation(nameOf, cancellationToken),
                    null);
            }
        }
    }

    static List<(InvocationExpressionSyntax NameOf, string Text)> NameOfs(SemanticModel model, CancellationToken cancellationToken)
        => [.. model.SyntaxTree.GetRoot(cancellationToken).DescendantNodes().OfType<InvocationExpressionSyntax>()
            .Where(call => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" })
            .Select(call => (call, text: model.GetConstantValue(call, cancellationToken).Value as string))
            .Where(pair => pair.text is not null)
            .Select(pair => (pair.call, pair.text!))];

    static NameTextChange Describe(ChangedCallerInfo change)
        => new(
            Ranges.FromSpan(change.Call.Syntax.SyntaxTree, change.Call.Syntax.Span),
            $"`{ShortText.Of(change.Call.Syntax)}` would give {Quote(change.NewValue)} instead of {Quote(change.OldValue)} to the `{change.Attribute}` parameter `{change.Parameter.Name}`. {MayBecomeData}",
            change.Call,
            change.Parameter);

    static string Quote(string? text) => text is null ? "another string" : $"\"{ShortText.Of(text)}\"";
}
