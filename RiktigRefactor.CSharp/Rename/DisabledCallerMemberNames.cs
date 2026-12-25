using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>
/// Finds code in a renamed member that only another configuration compiles, and that may call a method with a <c>[CallerMemberName]</c> parameter.
/// Such a call does not spell the name that it passes.
/// </summary>
public static class DisabledCallerMemberNames
{
    const string CallerMemberNameAttribute = "System.Runtime.CompilerServices.CallerMemberNameAttribute";

    public static async Task<IReadOnlyList<NameTextChange>> FindAsync(Solution solution, IReadOnlyCollection<ISymbol> renamed, CancellationToken cancellationToken)
    {
        var disabledTexts = renamed
            .Where(symbol => symbol is IMethodSymbol { MethodKind: not MethodKind.LocalFunction } or IPropertySymbol or IEventSymbol or IFieldSymbol)
            .SelectMany(symbol => symbol.DeclaringSyntaxReferences.Select(reference => (symbol, node: reference.GetSyntax(cancellationToken))))
            .SelectMany(member => member.node.DescendantTrivia(descendIntoTrivia: true).Where(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia)).Select(trivia => (member.symbol, trivia)))
            .ToList();
        if (disabledTexts.Count == 0)
        {
            return [];
        }

        var namesInSource = new HashSet<string>(StringComparer.Ordinal);
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            namesInSource.UnionWith(compilation is null ? [] : TypesIn(compilation.Assembly.GlobalNamespace).SelectMany(NamesOfMethodsThatTakeTheCaller));
        }

        return [.. disabledTexts
            .Where(disabled => namesInSource.Concat(InheritedNames(disabled.symbol.ContainingType)).Any(name => IdentifierText.Mentions(disabled.trivia.ToString(), name)))
            .Select(disabled => new NameTextChange(
                Ranges.FromSpan(disabled.trivia.SyntaxTree!, disabled.trivia.Span),
                $"A conditionally compiled region in `{disabled.symbol.Name}` may pass its name to a `[CallerMemberName]` parameter in another configuration.",
                null,
                null))];
    }

    /// <summary>The methods that a base type from a library gives, such as those that raise <c>PropertyChanged</c>.</summary>
    static IEnumerable<string> InheritedNames(INamedTypeSymbol? type)
    {
        for (var current = type?.BaseType; current is not null; current = current.BaseType)
        {
            foreach (var name in NamesOfMethodsThatTakeTheCaller(current))
            {
                yield return name;
            }
        }
    }

    static IEnumerable<string> NamesOfMethodsThatTakeTheCaller(INamedTypeSymbol type)
        => type.GetMembers().OfType<IMethodSymbol>()
            .Where(method => method.Parameters.Any(parameter => parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == CallerMemberNameAttribute)))
            .Select(method => method.MethodKind == MethodKind.Constructor ? type.Name : method.Name);

    static IEnumerable<INamedTypeSymbol> TypesIn(INamespaceOrTypeSymbol container)
        => container.GetMembers().OfType<INamespaceOrTypeSymbol>()
            .SelectMany(member => (member is INamedTypeSymbol type ? [type] : Enumerable.Empty<INamedTypeSymbol>()).Concat(TypesIn(member)));
}
