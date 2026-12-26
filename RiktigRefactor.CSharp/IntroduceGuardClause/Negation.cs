using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.IntroduceGuardClause;

/// <summary>The opposite of a condition: `!x` becomes `x`, a simple condition gets a `!`, and any other gets `!(...)`; comparisons are not inverted.</summary>
public static class Negation
{
    /// <summary>A type can define `!`, `true` and a conversion to `bool` that disagree, so only the `!` of `bool` is known to give the opposite.</summary>
    public static bool IsPredefined(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
        => IsBool(model, condition, cancellationToken) && IsBool(model, Negated(condition)?.Operand ?? condition, cancellationToken);

    public static ExpressionSyntax Of(ExpressionSyntax condition)
        => Negated(condition)?.Operand
            ?? SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, IsSimple(condition) ? condition : SyntaxFactory.ParenthesizedExpression(condition));

    /// <summary>The text of the opposite, which moves the text of the condition.</summary>
    public static IReadOnlyList<SourcePiece> Pieces(DocumentId document, ExpressionSyntax condition)
    {
        if (Negated(condition) is { } negation)
        {
            return [new CopyPiece(document, negation.Operand.Span)];
        }

        return IsSimple(condition)
            ? [new LiteralPiece("!"), new CopyPiece(document, condition.Span)]
            : [new LiteralPiece("!("), new CopyPiece(document, condition.Span), new LiteralPiece(")")];
    }

    static PrefixUnaryExpressionSyntax? Negated(ExpressionSyntax condition) => condition is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation ? negation : null;

    static bool IsSimple(ExpressionSyntax condition)
        => condition is IdentifierNameSyntax or InvocationExpressionSyntax or MemberAccessExpressionSyntax or ParenthesizedExpressionSyntax or ElementAccessExpressionSyntax or ThisExpressionSyntax;

    static bool IsBool(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => model.GetTypeInfo(expression, cancellationToken) is { Type.SpecialType: SpecialType.System_Boolean, ConvertedType.SpecialType: SpecialType.System_Boolean };
}
