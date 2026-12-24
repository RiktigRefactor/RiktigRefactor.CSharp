using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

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

    /// <summary>Finds a lambda or local function in <paramref name="member"/> that captures <c>this</c> and no variable, and is made a delegate that code could compare.</summary>
    public static SyntaxNode? FindDelegateCapturingOnlyThis(SemanticModel model, MemberDeclarationSyntax member, CancellationToken cancellationToken)
        => FindFunction(model, member, function => CapturedFrom(model, function, [], cancellationToken) is [TypeDeclarationSyntax], cancellationToken);

    /// <summary>Finds a lambda or local function in <paramref name="member"/> that captures <paramref name="variable"/> and nothing else, and is made a delegate that code could compare.</summary>
    public static SyntaxNode? FindDelegateCapturingOnly(SemanticModel model, MemberDeclarationSyntax member, ISymbol variable, CancellationToken cancellationToken)
        => FindFunction(
            model,
            member,
            function =>
            {
                var uses = member.DescendantNodes().OfType<IdentifierNameSyntax>().Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable)).ToList();
                return CapturedFrom(model, function, [], cancellationToken).Count > 0 && CapturedFrom(model, function, uses, cancellationToken).Count == 0;
            },
            cancellationToken);

    /// <summary>
    /// Finds a lambda or local function whose delegates would get another <c>Target</c> when the code in <paramref name="moved"/> goes to another method of the type.
    /// Where a function captures both `this` and a variable, the object that holds the variable holds `this` too, and a function that captures only `this` is a method of that object, instead of one of `this`.
    /// So the two must stay in one method.
    /// </summary>
    public static SyntaxNode? FindDelegateSharingThis(SemanticModel model, MemberDeclarationSyntax member, TextSpan moved, CancellationToken cancellationToken)
    {
        var functions = member.DescendantNodes()
            .Where(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
            .Select(node => (Node: node, IsMoved: moved.Contains(node.Span), Captured: CapturedFrom(model, node, [], cancellationToken)))
            .Where(function => function.Captured.Any(place => place is TypeDeclarationSyntax))
            .ToList();
        return functions
            .Where(function => function.Captured.Count == 1)
            .Where(function => functions.Any(other => other.IsMoved != function.IsMoved && other.Captured.Any(place => place is not TypeDeclarationSyntax && place.Contains(function.Node))))
            .Select(function => function.Node)
            .FirstOrDefault(function => MayBeCompared(model, function, member, cancellationToken));
    }

    static SyntaxNode? FindFunction(SemanticModel model, MemberDeclarationSyntax member, Func<SyntaxNode, bool> isAffected, CancellationToken cancellationToken)
        => member.DescendantNodes()
            .Where(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
            .FirstOrDefault(function => isAffected(function) && MayBeCompared(model, function, member, cancellationToken));

    static bool LosesCapture(SemanticModel model, SyntaxNode function, IReadOnlyList<SyntaxNode> removed, SyntaxNode? writtenInstead, CancellationToken cancellationToken)
    {
        var lost = CapturedFrom(model, function, [], cancellationToken).ToHashSet();
        lost.ExceptWith(CapturedFrom(model, function, removed, cancellationToken));
        lost.ExceptWith((writtenInstead?.DescendantNodesAndSelf() ?? []).Select(node => PlaceCaptured(model, node, [function], cancellationToken)).OfType<SyntaxNode>());
        return lost.Count > 0;
    }

    /// <summary>The blocks, or other nodes, that declare the variables a function captures, and the type of a captured <c>this</c>.</summary>
    static List<SyntaxNode> CapturedFrom(SemanticModel model, SyntaxNode function, IReadOnlyList<SyntaxNode> removed, CancellationToken cancellationToken)
    {
        var functions = WithLocalFunctionsUsed(model, function, cancellationToken);
        return [.. functions
            .SelectMany(used => used.DescendantNodes())
            .Where(node => !removed.Any(gone => gone.SyntaxTree == node.SyntaxTree && gone.Span.Contains(node.Span)))
            .Select(node => PlaceCaptured(model, node, functions, cancellationToken))
            .OfType<SyntaxNode>()
            .Distinct()];
    }

    /// <summary>A function also captures what a local function that it uses captures.</summary>
    static HashSet<SyntaxNode> WithLocalFunctionsUsed(SemanticModel model, SyntaxNode function, CancellationToken cancellationToken)
    {
        var used = new HashSet<SyntaxNode>();
        var pending = new Stack<SyntaxNode>([function]);
        while (pending.TryPop(out var current))
        {
            if (!used.Add(current))
            {
                continue;
            }

            foreach (var name in current.DescendantNodes().OfType<SimpleNameSyntax>())
            {
                if (model.GetSymbolInfo(name, cancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction, DeclaringSyntaxReferences: [var declaration] })
                {
                    pending.Push(declaration.GetSyntax(cancellationToken));
                }
            }
        }

        return used;
    }

    static SyntaxNode? PlaceCaptured(SemanticModel model, SyntaxNode node, IReadOnlyCollection<SyntaxNode> functions, CancellationToken cancellationToken)
    {
        if (node is ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return ContainingType(functions.First());
        }

        if (node is not SimpleNameSyntax name)
        {
            return null;
        }

        var symbol = model.GetSymbolInfo(name, cancellationToken).Symbol;
        if (symbol is ILocalSymbol { IsConst: false } or IParameterSymbol)
        {
            var declaration = symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken);
            return declaration is null || functions.Any(function => function.Contains(declaration))
                ? null
                : declaration.Ancestors().First(ancestor => ancestor is BlockSyntax or SwitchStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or CompilationUnitSyntax);
        }

        var isQualified = name.Parent is MemberAccessExpressionSyntax access && access.Name == name;
        return !isQualified && symbol is IFieldSymbol { IsStatic: false } or IPropertySymbol { IsStatic: false } or IEventSymbol { IsStatic: false } or IMethodSymbol { IsStatic: false, MethodKind: MethodKind.Ordinary }
            ? ContainingType(functions.First())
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
            .Any(creation => !DelegateIdentity.IsPassedToEnumerable(creation) && !DelegateIdentity.IsOnlyCalled(creation, model, cancellationToken));
    }
}
