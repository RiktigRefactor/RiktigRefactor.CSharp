using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks strings that a rename changes, through `nameof`, in the attributes that the compiler or the runtime itself acts on.
/// There the string names a native function, a library, a compilation symbol or a parameter, and not the renamed declaration.
/// Other attributes get the new name by design.
/// </summary>
public static class AttributeStrings
{
    static readonly string[] NamespacesWithActingAttributes = ["System.Runtime.InteropServices", "System.Runtime.CompilerServices"];

    /// <param name="newSolution">The old solution with names changed, so it has the same attributes in the same order.</param>
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var documentId in oldSolution.Projects.SelectMany(project => project.DocumentIds))
        {
            var oldModel = (await oldSolution.GetDocument(documentId)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            var newModel = (await newSolution.GetDocument(documentId)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            var changed = Attributes(oldModel, cancellationToken)
                .Zip(Attributes(newModel, cancellationToken))
                .FirstOrDefault(pair => IsActing(oldModel, pair.First, cancellationToken)
                    && !Meanings(oldModel, pair.First, cancellationToken).SequenceEqual(Meanings(newModel, pair.Second, cancellationToken), StringComparer.Ordinal));
            if (changed.First is { } attribute)
            {
                return new RefusalReason(
                    RefusalCodes.StringNamesSymbol,
                    $"`[{attribute.Name}]` would get another string, which the compiler or the runtime uses to find something that the rename doesn't change.",
                    Ranges.FromSpan(attribute.SyntaxTree, attribute.Span),
                    null);
            }
        }

        return null;
    }

    static IEnumerable<AttributeSyntax> Attributes(SemanticModel model, CancellationToken cancellationToken)
        => model.SyntaxTree.GetRoot(cancellationToken).DescendantNodes().OfType<AttributeSyntax>();

    public static bool IsActing(SemanticModel model, AttributeSyntax attribute, CancellationToken cancellationToken)
    {
        // The methods that `[CollectionBuilder]` leads to are compared where collections are created.
        var type = model.GetSymbolInfo(attribute, cancellationToken).Symbol?.ContainingType;
        return type?.ToDisplayString() == "System.Diagnostics.ConditionalAttribute"
            || (type is not null && type.Name != "CollectionBuilderAttribute" && IsInActingNamespace(type));
    }

    /// <summary>Whether only the compiler and the runtime read the attribute, so that a rename is refused if a string in it would mean something else.</summary>
    public static bool IsInActingNamespace(INamedTypeSymbol attribute) => NamespacesWithActingAttributes.Contains(attribute.ContainingNamespace.ToDisplayString());

    /// <summary>The strings in the attribute; one that names a parameter next to the attribute's own is given by that parameter's position.</summary>
    static IEnumerable<string> Meanings(SemanticModel model, AttributeSyntax attribute, CancellationToken cancellationToken)
    {
        var parameters = attribute.Parent?.Parent is ParameterSyntax { Parent: BaseParameterListSyntax list }
            ? list.Parameters.Select(parameter => parameter.Identifier.ValueText).ToList()
            : [];
        foreach (var text in attribute.ArgumentList?.Arguments.SelectMany(argument => Strings(model, argument.Expression, cancellationToken)) ?? [])
        {
            var position = parameters.IndexOf(text);
            yield return position < 0 ? "text " + text : "parameter " + position;
        }
    }

    static IEnumerable<string> Strings(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => model.GetConstantValue(expression, cancellationToken) is { HasValue: true } constant
            ? new[] { constant.Value as string }.OfType<string>()
            : expression.ChildNodes().SelectMany(node => node.DescendantNodesAndSelf(child => child is not ExpressionSyntax).OfType<ExpressionSyntax>()).SelectMany(child => Strings(model, child, cancellationToken));
}
