using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>One of the two methods, with the semantic model of its declaration's document.</summary>
public record MethodSide(IMethodSymbol Method, MethodDeclarationSyntax Declaration, SemanticModel Model)
{
    /// <summary>True for a parameter, type parameter, local, local function, lambda, range variable or label that this method's declaration declares.</summary>
    public bool Declares(ISymbol symbol)
        => !symbol.IsImplicitlyDeclared
            && (symbol.Kind is SymbolKind.Local or SymbolKind.Parameter or SymbolKind.TypeParameter or SymbolKind.RangeVariable or SymbolKind.Label
                || symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction })
            && symbol.Locations.Any(location => location.SourceTree == Declaration.SyntaxTree && Declaration.Span.Contains(location.SourceSpan));
}
