using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds indexing with a range on a type that has no indexer for one, where the compiler calls `Slice` instead.</summary>
public static class ImplicitIndexers
{
    /// <summary>
    /// True for the `1..3` in `text[1..3]`, which the compiler turns into the arguments of `Slice`.
    /// When a value of type <see cref="Range"/> is in its place, the compiler has to read the length first.
    /// </summary>
    public static bool IsRangeInImplicitIndexer(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => WithoutParentheses(expression) is RangeExpressionSyntax range
            && range.Ancestors().OfType<BaseArgumentListSyntax>().FirstOrDefault()?.Parent is { } indexing
            && model.GetOperation(indexing, cancellationToken) is IImplicitIndexerReferenceOperation;

    static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;
}
