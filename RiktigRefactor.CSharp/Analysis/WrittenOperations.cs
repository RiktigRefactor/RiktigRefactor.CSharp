using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds what the compiler bound for an expression, also in syntax that has no operation of its own.</summary>
public static class WrittenOperations
{
    /// <summary>The operation of the expression, or of what is in its parentheses, its `checked` or `unchecked`, or before its `!`.</summary>
    public static IOperation? Of(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => model.GetOperation(expression, cancellationToken) ?? expression switch
        {
            ParenthesizedExpressionSyntax parenthesized => Of(model, parenthesized.Expression, cancellationToken),
            CheckedExpressionSyntax checkedExpression => Of(model, checkedExpression.Expression, cancellationToken),
            PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed => Of(model, suppressed.Operand, cancellationToken),
            _ => null,
        };
}
