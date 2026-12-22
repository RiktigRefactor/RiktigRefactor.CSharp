using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds functions with <c>[MethodImpl(MethodImplOptions.Synchronized)]</c>, which lock an object that belongs to the type they are in:
/// the type object, or for a lambda the object that the lambdas of the type share.
/// </summary>
public static class SynchronizedFunctions
{
    /// <summary>True if <paramref name="declaration"/> is or contains such a method, accessor, local function or lambda.</summary>
    public static bool AreIn(SemanticModel model, SyntaxNode declaration, CancellationToken cancellationToken)
        => declaration.DescendantNodesAndSelf().Select(node => FunctionOf(model, node, cancellationToken)).OfType<IMethodSymbol>().Any(IsSynchronized);

    /// <summary>The compiler's decoding of <c>[MethodImpl]</c>, which accepts the options as a <c>MethodImplOptions</c> or a <c>short</c>.</summary>
    public static bool IsSynchronized(IMethodSymbol method) => method.MethodImplementationFlags.HasFlag(MethodImplAttributes.Synchronized);

    static ISymbol? FunctionOf(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken) => node switch
    {
        BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax => model.GetDeclaredSymbol(node, cancellationToken),
        AnonymousFunctionExpressionSyntax lambda => model.GetSymbolInfo(lambda, cancellationToken).Symbol,
        _ => null,
    };
}
