using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.SimplifyConstantCondition;

/// <summary>Tells the value of a condition that literals alone decide.</summary>
public static class ConstantCondition
{
    static readonly SyntaxKind[] Comparisons =
    [
        SyntaxKind.EqualsExpression, SyntaxKind.NotEqualsExpression,
        SyntaxKind.LessThanExpression, SyntaxKind.LessThanOrEqualExpression, SyntaxKind.GreaterThanExpression, SyntaxKind.GreaterThanOrEqualExpression,
    ];

    /// <summary>
    /// The value, or null when anything but literals has a part in it.
    /// The compiler finds the value, as it does in the build, which never evaluates such a condition when the program runs.
    /// A name of a constant is refused, because its value can depend on the configuration.
    /// </summary>
    public static bool? Evaluate(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
        => IsDecidedByLiterals(condition) && model.GetConstantValue(condition, cancellationToken) is { HasValue: true, Value: bool value } ? value : null;

    static bool IsDecidedByLiterals(ExpressionSyntax condition) => condition switch
    {
        ParenthesizedExpressionSyntax parenthesized => IsDecidedByLiterals(parenthesized.Expression),
        PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation => IsDecidedByLiterals(negation.Operand),
        BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalAndExpression or (int)SyntaxKind.LogicalOrExpression } logical => IsDecidedByLiterals(logical.Left) && IsDecidedByLiterals(logical.Right),
        BinaryExpressionSyntax comparison when Comparisons.Contains(comparison.Kind()) => IsLiteral(comparison.Left) && IsLiteral(comparison.Right),
        LiteralExpressionSyntax literal => literal.Kind() is SyntaxKind.TrueLiteralExpression or SyntaxKind.FalseLiteralExpression,
        _ => false,
    };

    static bool IsLiteral(ExpressionSyntax operand) => operand switch
    {
        ParenthesizedExpressionSyntax parenthesized => IsLiteral(parenthesized.Expression),
        PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression } sign => IsLiteral(sign.Operand),
        LiteralExpressionSyntax literal => !literal.IsKind(SyntaxKind.DefaultLiteralExpression),
        _ => false,
    };
}
