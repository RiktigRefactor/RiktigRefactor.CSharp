using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>The operands of a chain of <c>&amp;&amp;</c>, such as <c>a</c>, <c>b</c> and <c>c</c> in <c>a &amp;&amp; b &amp;&amp; c</c>; parentheses inside the condition keep a group together.</summary>
public static class AndOperands
{
    public static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        return expression;
    }

    public static IReadOnlyList<ExpressionSyntax> Of(ExpressionSyntax condition)
        => condition is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalAndExpression } and ? [.. Of(and.Left), and.Right] : [condition];

    public static ExpressionSyntax Join(IEnumerable<ExpressionSyntax> operands)
        => operands.Aggregate((left, right) => SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, left, right));

    /// <summary>
    /// Refuses a condition that calls or converts anything to test its operands, or that has an operand with a constant value.
    /// When every operand is a <c>bool</c> and every <c>&amp;&amp;</c> is the predefined one, nesting tests the same values in the same order.
    /// </summary>
    public static RefusalReason? FindProblem(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
    {
        foreach (var and in condition.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>().Where(node => node.IsKind(SyntaxKind.LogicalAndExpression) && IsInChain(node, condition)))
        {
            if (!IsPredefinedAnd(model.GetOperation(and, cancellationToken)))
            {
                return CursorContext.RefuseAt(and, RefusalCodes.UnsupportedCondition, $"`{and}` is not the predefined `&&` of two `bool` values, so testing its operands one by one could call other operators.");
            }
        }

        return Of(condition).Prepend(condition).Select(operand => FindOperandProblem(model, operand, cancellationToken)).FirstOrDefault(problem => problem is not null);
    }

    static RefusalReason? FindOperandProblem(SemanticModel model, ExpressionSyntax operand, CancellationToken cancellationToken)
    {
        if (model.GetTypeInfo(operand, cancellationToken).Type?.SpecialType != SpecialType.System_Boolean)
        {
            return CursorContext.RefuseAt(operand, RefusalCodes.UnsupportedCondition, $"`{operand}` is not a `bool` itself, so an operator or a conversion decides whether it is true.");
        }

        return model.GetConstantValue(operand, cancellationToken).HasValue
            ? CursorContext.RefuseAt(operand, RefusalCodes.UnsupportedCondition, $"`{operand}` is a constant, which decides what code the compiler finds reachable.")
            : null;
    }

    static bool IsInChain(BinaryExpressionSyntax and, ExpressionSyntax condition)
    {
        SyntaxNode node = and;
        while (node != condition && node.Parent is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalAndExpression } parent && parent.Left == node)
        {
            node = parent;
        }

        return node == condition;
    }

    public static bool IsPredefinedAnd(IOperation? operation)
        => operation is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd, OperatorMethod: null, Type.SpecialType: SpecialType.System_Boolean };
}
