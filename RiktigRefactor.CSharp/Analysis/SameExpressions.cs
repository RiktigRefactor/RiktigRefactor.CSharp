using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds the expressions that are the same as another one: the same syntax tree, in which every name is bound to the same.
/// Formatting, comments, needless parentheses and the spelling of a literal make no difference.
/// </summary>
public static class SameExpressions
{
    /// <summary>Every expression in <paramref name="scope"/> that is the same as <paramref name="expression"/>, without parentheses around it, in the order of the file. What is only assigned is not included, since it has no value.</summary>
    public static IReadOnlyList<ExpressionSyntax> In(SyntaxNode scope, ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken)
    {
        var searched = WithoutParentheses(expression);
        return
        [
            .. scope.DescendantNodes().OfType<ExpressionSyntax>()
                .Where(candidate => candidate.RawKind == searched.RawKind && IsWholeExpression(candidate) && !IsOnlyAssigned(candidate) && AreSame(searched, candidate, model, cancellationToken)),
        ];
    }

    public static bool AreSame(ExpressionSyntax expression, ExpressionSyntax other, SemanticModel model, CancellationToken cancellationToken)
    {
        var first = WithoutParentheses(expression);
        var second = WithoutParentheses(other);
        return HaveSameTree(first, second)
            && first.DescendantNodesAndSelf().OfType<SimpleNameSyntax>().Zip(second.DescendantNodesAndSelf().OfType<SimpleNameSyntax>())
                .All(names => MeanSame(names.First, first, names.Second, second, model, cancellationToken));
    }

    public static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;

    static SyntaxNode WithoutParentheses(SyntaxNode node) => node is ExpressionSyntax expression ? WithoutParentheses(expression) : node;

    static bool HaveSameTree(SyntaxNodeOrToken first, SyntaxNodeOrToken second)
    {
        if (first.AsNode() is { } node && second.AsNode() is { } other)
        {
            var children = WithoutParentheses(node).ChildNodesAndTokens();
            var otherChildren = WithoutParentheses(other).ChildNodesAndTokens();
            return WithoutParentheses(node).RawKind == WithoutParentheses(other).RawKind
                && children.Count == otherChildren.Count
                && children.Zip(otherChildren).All(pair => HaveSameTree(pair.First, pair.Second));
        }

        return first.IsToken && second.IsToken && AreSame(first.AsToken(), second.AsToken());
    }

    static bool AreSame(SyntaxToken first, SyntaxToken second)
        => first.RawKind == second.RawKind
            && first.IsMissing == second.IsMissing
            && (first.Value is decimal ? first.Text == second.Text : Equals(first.Value, second.Value) && first.Value?.GetType() == second.Value?.GetType() && !IsOtherZero(first.Value, second.Value));

    /// <summary>`0.0` and `-0.0` are equal, though they are not the same.</summary>
    static bool IsOtherZero(object? first, object? second) => first is double or float && Convert.ToDouble(first, null).CompareTo(Convert.ToDouble(second, null)) != 0;

    /// <summary>A name that the expression declares itself, such as the parameter of a lambda, is another one in each.</summary>
    static bool MeanSame(SimpleNameSyntax name, SyntaxNode expression, SimpleNameSyntax other, SyntaxNode otherExpression, SemanticModel model, CancellationToken cancellationToken)
    {
        var symbol = model.GetSymbolInfo(name, cancellationToken).Symbol;
        var otherSymbol = model.GetSymbolInfo(other, cancellationToken).Symbol;
        return SymbolEqualityComparer.Default.Equals(symbol, otherSymbol)
            || (PlaceIn(symbol, expression) is { } place && place == PlaceIn(otherSymbol, otherExpression));
    }

    /// <summary>The number of tokens before the declaration of a symbol, if <paramref name="expression"/> has it.</summary>
    static int? PlaceIn(ISymbol? symbol, SyntaxNode expression)
        => symbol?.DeclaringSyntaxReferences is [var reference] && reference.SyntaxTree == expression.SyntaxTree && expression.Span.Contains(reference.Span)
            ? expression.DescendantTokens().Count(token => token.SpanStart < reference.Span.Start)
            : null;

    /// <summary>False for a name that is only a part of another: the member in `a.b`, the name of an argument, or a part of a type.</summary>
    static bool IsWholeExpression(ExpressionSyntax expression) => expression.Parent switch
    {
        MemberAccessExpressionSyntax access => access.Name != expression,
        MemberBindingExpressionSyntax or NameColonSyntax or ExpressionColonSyntax or NameEqualsSyntax or QualifiedNameSyntax or AliasQualifiedNameSyntax => false,
        AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax { RawKind: (int)SyntaxKind.ObjectInitializerExpression or (int)SyntaxKind.WithInitializerExpression } } assignment => assignment.Left != expression,
        ConditionalAccessExpressionSyntax conditional => conditional.Expression == expression || expression is not (ElementBindingExpressionSyntax or MemberBindingExpressionSyntax),
        _ => true,
    };

    static bool IsOnlyAssigned(ExpressionSyntax expression)
    {
        var outer = ReferencesPassed.WithParenthesesAround(expression);
        return outer.Parent switch
        {
            AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression } assignment => assignment.Left == outer,
            ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.OutKeyword } => true,
            ArgumentSyntax { Parent: TupleExpressionSyntax tuple } => IsOnlyAssigned(tuple),
            ForEachVariableStatementSyntax loop => loop.Variable == outer,
            _ => false,
        };
    }
}
