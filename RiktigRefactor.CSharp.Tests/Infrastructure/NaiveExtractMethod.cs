using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.ExtractMethod;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Moves the selection into a method the same way the real refactoring does, but with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveExtractMethod
{
    public static async Task<Solution> ExtractAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string newName)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var selection = SelectedCode.Find(root!, selectedSpan, ExtractionForm.Method.ExtractsStatementsOutsideBlocks) ?? throw new InvalidOperationException("The selection is not an expression or statements.");
        var plan = ExtractionPlanner.Plan(model!, selection, CancellationToken.None) ?? throw new InvalidOperationException("No data flow for the selection.");
        var home = MethodHome.Find(model!, plan, CancellationToken.None) ?? throw new InvalidOperationException("The selection is not in a member of a type.");
        var fallbackType = selection.Expression is { } expression ? model!.GetTypeInfo(expression).ConvertedType ?? model!.Compilation.ObjectType : null;
        var method = MethodWriter.Write(model!, text, plan, home, newName, fallbackType);
        return document.WithText(text.WithChanges(method.Changes)).Project.Solution;
    }
}
