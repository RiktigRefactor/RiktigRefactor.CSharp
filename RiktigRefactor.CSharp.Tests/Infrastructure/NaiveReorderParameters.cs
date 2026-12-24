using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ReorderParameters;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Reorders the parameters and the arguments the way the real refactoring does, but by position alone, with no preconditions and no verification.
/// It ignores the order of evaluation, names no argument, and leaves alone any reference that is not a call.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveReorderParameters
{
    public static async Task<Solution> ReorderAsync(Solution solution, DocumentId documentId, int position, IReadOnlyList<string> parameterNames)
    {
        var function = (await ReorderParametersRefactoring.FindFunctionAtAsync(solution.GetDocument(documentId)!, position, CancellationToken.None))!;
        var receivers = function.IsExtensionMethod ? 1 : 0;
        var newOrder = parameterNames.Select(name => function.Parameters.Single(parameter => parameter.Name == name).Ordinal - receivers).ToList();
        var lists = new List<(DocumentId Document, IReadOnlyList<SyntaxNode> Items)>();
        var declaration = function.DeclaringSyntaxReferences.Single().GetSyntax();
        lists.Add((solution.GetDocumentId(declaration.SyntaxTree)!, [.. declaration.ChildNodes().OfType<ParameterListSyntax>().Single().Parameters.Skip(receivers)]));
        foreach (var location in (await SymbolFinder.FindReferencesAsync(function, solution)).Where(found => found.Definition is IMethodSymbol).SelectMany(found => found.Locations))
        {
            var root = (await location.Document.GetSyntaxRootAsync())!;
            var arguments = root.FindNode(location.Location.SourceSpan, getInnermostNodeForTie: true).AncestorsAndSelf().Take(4)
                .SelectMany(node => node.ChildNodes().OfType<ArgumentListSyntax>())
                .FirstOrDefault();
            if (arguments is not null)
            {
                lists.Add((location.Document.Id, arguments.Arguments));
            }
        }

        foreach (var document in lists.GroupBy(list => list.Document))
        {
            var text = await solution.GetDocument(document.Key)!.GetTextAsync();
            var innermostFirst = document.DistinctBy(list => list.Items is [var first, ..] ? first.SpanStart : -1).SelectMany(list => Changes(list.Items, newOrder)).OrderBy(change => change.Span.Length).ToList();
            var separate = innermostFirst.Where(change => !innermostFirst.Any(other => other.Span != change.Span && other.Span.Contains(change.Span)));
            solution = solution.WithDocumentText(document.Key, text.WithChanges(separate.OrderBy(change => change.Span.Start)));
        }

        return solution;
    }

    static IEnumerable<TextChange> Changes(IReadOnlyList<SyntaxNode> items, List<int> newOrder)
    {
        var moved = newOrder.Where(index => index < items.Count).ToList();
        return moved.Select((from, to) => new TextChange(items[to].Span, items[from].ToString()));
    }
}
