using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds the expressions that mean the same as another one by what is written: the same syntax tree, in which every name is bound to the same.
/// Formatting, comments, needless parentheses, the spelling of a literal or a type, and a written `this.` or name of a type before a member make no difference.
/// </summary>
/// <param name="model">The code that has the expressions.</param>
/// <param name="cancellationToken">Stops the search.</param>
public class SameExpressions(SemanticModel model, CancellationToken cancellationToken)
{
    /// <summary>Every expression in <paramref name="scope"/> that is the same as <paramref name="expression"/>, without parentheses around it, in the order of the file. What is only assigned is not included, since it has no value.</summary>
    public IReadOnlyList<ExpressionSyntax> In(SyntaxNode scope, ExpressionSyntax expression) => [.. ValuesIn(scope).Where(candidate => AreSame(expression, candidate))];

    /// <summary>
    /// Every expression in <paramref name="scope"/> that a reader could take for the same, though it is not among <see cref="In"/>:
    /// it is written with the same names, one of which means something else, or with the operands of a commutative operator the other way around.
    /// </summary>
    public IReadOnlyList<ExpressionSyntax> Resembling(SyntaxNode scope, ExpressionSyntax expression)
        => [.. ValuesIn(scope).Where(candidate => Compare(expression, candidate, new Comparison(expression, candidate, IsOnlyByText: true)) && !AreSame(expression, candidate))];

    public bool AreSame(ExpressionSyntax expression, ExpressionSyntax other) => Compare(expression, other, new Comparison(expression, other, IsOnlyByText: false));

    static IEnumerable<ExpressionSyntax> ValuesIn(SyntaxNode scope)
        => scope.DescendantNodes().OfType<ExpressionSyntax>().Where(candidate => candidate is not ParenthesizedExpressionSyntax && IsWholeExpression(candidate) && !IsOnlyAssigned(candidate));

    public static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;

    /// <summary>The expression without what can be left out: parentheses, and `this` or a type before the name of a member.</summary>
    SyntaxNode Simplest(SyntaxNode node) => node switch
    {
        ParenthesizedExpressionSyntax parenthesized => Simplest(parenthesized.Expression),
        MemberAccessExpressionSyntax { RawKind: (int)SyntaxKind.SimpleMemberAccessExpression } access when access.Expression is ThisExpressionSyntax || IsTypeOrNamespace(access.Expression) => access.Name,
        _ => node,
    };

    bool IsTypeOrNamespace(ExpressionSyntax expression)
        => expression is TypeSyntax or MemberAccessExpressionSyntax && model.GetSymbolInfo(expression, cancellationToken).Symbol is INamespaceOrTypeSymbol;

    bool Compare(SyntaxNode first, SyntaxNode second, Comparison comparison)
    {
        var (node, other) = (Simplest(first), Simplest(second));
        if (node is TypeSyntax type && other is TypeSyntax otherType && TypeOf(type) is { } meant && TypeOf(otherType) is { } otherMeant)
        {
            return SymbolEqualityComparer.IncludeNullability.Equals(meant, otherMeant);
        }

        if (node.RawKind != other.RawKind)
        {
            return false;
        }

        if (node is SimpleNameSyntax name && other is SimpleNameSyntax otherName && !comparison.IsOnlyByText && !MeanSame(name, otherName, comparison))
        {
            return false;
        }

        if (comparison.IsOnlyByText && node is BinaryExpressionSyntax binary && IsCommutative(binary) && other is BinaryExpressionSyntax otherBinary && Compare(binary.Left, otherBinary.Right, comparison) && Compare(binary.Right, otherBinary.Left, comparison))
        {
            return true;
        }

        var children = node.ChildNodesAndTokens();
        var otherChildren = other.ChildNodesAndTokens();
        return children.Count == otherChildren.Count && children.Zip(otherChildren).All(pair => pair.First.AsNode() is { } child
            ? pair.Second.AsNode() is { } otherChild && Compare(child, otherChild, comparison)
            : pair.Second.IsToken && AreSame(pair.First.AsToken(), pair.Second.AsToken()));
    }

    ITypeSymbol? TypeOf(TypeSyntax type) => type is SimpleNameSyntax { Parent: MemberAccessExpressionSyntax } ? null : model.GetSymbolInfo(type, cancellationToken).Symbol as ITypeSymbol;

    static bool IsCommutative(BinaryExpressionSyntax binary) => binary.Kind() is SyntaxKind.AddExpression or SyntaxKind.MultiplyExpression or SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression
        or SyntaxKind.BitwiseAndExpression or SyntaxKind.BitwiseOrExpression or SyntaxKind.ExclusiveOrExpression or SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression;

    static bool AreSame(SyntaxToken first, SyntaxToken second)
        => first.RawKind == second.RawKind
            && first.IsMissing == second.IsMissing
            && (first.Value is decimal ? first.Text == second.Text : Equals(first.Value, second.Value) && first.Value?.GetType() == second.Value?.GetType() && !IsOtherZero(first.Value, second.Value));

    /// <summary>`0.0` and `-0.0` are equal, though they are not the same.</summary>
    static bool IsOtherZero(object? first, object? second) => first is double or float && Convert.ToDouble(first, null).CompareTo(Convert.ToDouble(second, null)) != 0;

    /// <summary>A name that the expression declares itself, such as the parameter of a lambda, is another one in each.</summary>
    bool MeanSame(SimpleNameSyntax name, SimpleNameSyntax other, Comparison comparison)
    {
        var symbol = model.GetSymbolInfo(name, cancellationToken).Symbol;
        var otherSymbol = model.GetSymbolInfo(other, cancellationToken).Symbol;
        return SymbolEqualityComparer.Default.Equals(symbol, otherSymbol)
            || (PlaceIn(symbol, comparison.First) is { } place && place == PlaceIn(otherSymbol, comparison.Second));
    }

    /// <summary>The number of declarations before that of a symbol, if <paramref name="expression"/> has it.</summary>
    static int? PlaceIn(ISymbol? symbol, SyntaxNode expression)
        => symbol?.DeclaringSyntaxReferences is [var reference] && reference.SyntaxTree == expression.SyntaxTree && expression.Span.Contains(reference.Span)
            ? expression.DescendantNodes().Count(node => node is ParameterSyntax or VariableDeclaratorSyntax or SingleVariableDesignationSyntax or QueryClauseSyntax && node.SpanStart < reference.Span.Start)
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

    /// <param name="IsOnlyByText">Whether names are compared by how they are written, and not by what they mean.</param>
    record Comparison(SyntaxNode First, SyntaxNode Second, bool IsOnlyByText);
}
