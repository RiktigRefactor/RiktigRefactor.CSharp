using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Two delegates of one lambda or local function are equal when they have the same <c>Target</c>: the object that holds the variables it captures, which each run of their block makes anew, or <c>this</c>.
/// So code that is removed from such a function can make delegates equal that were not, when it holds the last use of what the function captures from a block.
/// </summary>
public static class LostCaptures
{
    /// <summary>Finds a function whose delegates could compare otherwise without <paramref name="removed"/>, which are nodes in <paramref name="block"/>.</summary>
    /// <param name="writtenInstead">The code that takes the place of each, or null.</param>
    public static SyntaxNode? FindDelegate(SemanticModel model, SyntaxNode block, IReadOnlyList<SyntaxNode> removed, SyntaxNode? writtenInstead, CancellationToken cancellationToken)
    {
        var functions = removed.SelectMany(node => node.Ancestors()).Where(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax).Distinct();
        return functions.FirstOrDefault(function => LosesCapture(model, function, removed, writtenInstead, cancellationToken) && MayBeCompared(model, function, block, cancellationToken));
    }

    static bool LosesCapture(SemanticModel model, SyntaxNode function, IReadOnlyList<SyntaxNode> removed, SyntaxNode? writtenInstead, CancellationToken cancellationToken)
    {
        var before = CapturedFrom(model, function, [], cancellationToken);
        before.ExceptWith(CapturedFrom(model, function, removed, cancellationToken));
        before.ExceptWith((writtenInstead?.DescendantNodesAndSelf() ?? []).Select(node => PlaceCaptured(model, node, function, cancellationToken)).OfType<SyntaxNode>());
        return before.Count > 0;
    }

    /// <summary>The blocks, or other nodes, that declare the variables a function captures, and the type of a captured <c>this</c>.</summary>
    static HashSet<SyntaxNode> CapturedFrom(SemanticModel model, SyntaxNode function, IReadOnlyList<SyntaxNode> removed, CancellationToken cancellationToken)
        => [.. function.DescendantNodes()
            .Where(node => !removed.Any(gone => gone.Span.Contains(node.Span)))
            .Select(node => PlaceCaptured(model, node, function, cancellationToken))
            .OfType<SyntaxNode>()];

    static SyntaxNode? PlaceCaptured(SemanticModel model, SyntaxNode node, SyntaxNode function, CancellationToken cancellationToken)
    {
        if (node is ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return ContainingType(function);
        }

        if (node is not SimpleNameSyntax name)
        {
            return null;
        }

        var symbol = model.GetSymbolInfo(name, cancellationToken).Symbol;
        if (symbol is ILocalSymbol { IsConst: false } or IParameterSymbol)
        {
            var declaration = symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken);
            return declaration is null || function.Contains(declaration)
                ? null
                : declaration.Ancestors().First(ancestor => ancestor is BlockSyntax or SwitchStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or CompilationUnitSyntax);
        }

        var isQualified = name.Parent is MemberAccessExpressionSyntax access && access.Name == name;
        return !isQualified && symbol is IFieldSymbol { IsStatic: false } or IPropertySymbol { IsStatic: false } or IEventSymbol { IsStatic: false } or IMethodSymbol { IsStatic: false, MethodKind: MethodKind.Ordinary }
            ? ContainingType(function)
            : null;
    }

    static TypeDeclarationSyntax? ContainingType(SyntaxNode node) => node.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault();

    /// <summary>A local function can be made a delegate anywhere in its scope, also through another that calls it.</summary>
    static bool MayBeCompared(SemanticModel model, SyntaxNode function, SyntaxNode block, CancellationToken cancellationToken)
    {
        var searched = function is AnonymousFunctionExpressionSyntax ? function : block;
        return searched.DescendantNodesAndSelf().OfType<ExpressionSyntax>()
            .Select(expression => model.GetOperation(expression, cancellationToken))
            .Select(operation => operation is IDelegateCreationOperation ? operation : operation?.Parent)
            .OfType<IDelegateCreationOperation>()
            .Where(creation => function is not AnonymousFunctionExpressionSyntax || creation.Target.Syntax == function)
            .Any(creation => !DelegateIdentity.IsPassedToEnumerable(creation));
    }
}
