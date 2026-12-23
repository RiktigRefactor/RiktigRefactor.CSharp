using System.Globalization;
using System.Numerics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ChainExclusiveIfs;

/// <summary>A condition that compares a variable with a constant, such as <c>points == 0</c>.</summary>
/// <param name="ComparedType">The type that both sides are converted to, without <c>?</c>; null when the constant is <c>null</c>, which is unequal to every other constant.</param>
/// <param name="Value">The constant: a <see cref="BigInteger"/> for a number, a character or a member of an enumeration, a string, a <c>bool</c>, or null.</param>
public record ConstantTest(ExpressionSyntax Condition, RefusalReason? Problem, ISymbol? Variable = null, ITypeSymbol? ComparedType = null, object? Value = null, bool IsEnumerationMemberInSource = false)
{
    static readonly SpecialType[] VariableTypes =
    [
        SpecialType.System_Boolean, SpecialType.System_Char, SpecialType.System_String,
        SpecialType.System_SByte, SpecialType.System_Byte, SpecialType.System_Int16, SpecialType.System_UInt16,
        SpecialType.System_Int32, SpecialType.System_UInt32, SpecialType.System_Int64, SpecialType.System_UInt64,
    ];

    public static ConstantTest Read(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
    {
        if (AndOperands.WithoutParentheses(condition) is not BinaryExpressionSyntax { RawKind: (int)SyntaxKind.EqualsExpression } comparison
            || model.GetOperation(comparison, cancellationToken) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals, Type.SpecialType: SpecialType.System_Boolean } operation)
        {
            return Refuse(condition, "is not a comparison `variable == constant`");
        }

        var (left, right) = (AndOperands.WithoutParentheses(comparison.Left), AndOperands.WithoutParentheses(comparison.Right));
        var (variableSide, constantSide) = FindVariable(model, left, cancellationToken) is not null ? (left, right) : (right, left);
        if (FindVariable(model, variableSide, cancellationToken) is not { } variable || !IsConstant(model, constantSide, cancellationToken))
        {
            return Refuse(condition, "does not compare a local variable or parameter with a literal or a member of an enumeration");
        }

        if (operation.OperatorMethod is not null || !IsAccepted(TypeOf(variable)))
        {
            return Refuse(condition, $"compares values of type `{TypeOf(variable)}`, whose equality is not known to have no effect and to tell the constants apart");
        }

        if (constantSide.IsKind(SyntaxKind.NullLiteralExpression))
        {
            return new ConstantTest(condition, null, variable);
        }

        var comparedType = WithoutNullable(operation.LeftOperand.Type!);
        return IsAccepted(comparedType) && SymbolEqualityComparer.Default.Equals(comparedType, WithoutNullable(operation.RightOperand.Type!))
            ? new ConstantTest(condition, null, variable, comparedType, ValueOf(model.GetConstantValue(constantSide, cancellationToken).Value!), IsEnumerationInSource(model, constantSide, cancellationToken))
            : Refuse(condition, $"compares values of type `{comparedType}`");
    }

    static ConstantTest Refuse(ExpressionSyntax condition, string reason)
        => new(condition, CursorContext.RefuseAt(condition, RefusalCodes.UnsupportedCondition, $"`{condition}` {reason}."));

    static ISymbol? FindVariable(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => expression is IdentifierNameSyntax && model.GetSymbolInfo(expression, cancellationToken).Symbol is ILocalSymbol { IsConst: false } or IParameterSymbol
            ? model.GetSymbolInfo(expression, cancellationToken).Symbol
            : null;

    static bool IsConstant(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken) => expression switch
    {
        PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } } => true,
        LiteralExpressionSyntax literal => literal.Kind() is SyntaxKind.NullLiteralExpression || (literal.Kind() is not SyntaxKind.DefaultLiteralExpression && model.GetConstantValue(literal, cancellationToken).HasValue),
        _ => IsEnumerationMember(model, expression, cancellationToken),
    };

    static bool IsEnumerationMember(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => expression is IdentifierNameSyntax or MemberAccessExpressionSyntax
            && model.GetSymbolInfo(expression, cancellationToken).Symbol is IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum, HasConstantValue: true };

    static bool IsEnumerationInSource(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => IsEnumerationMember(model, expression, cancellationToken) && model.GetSymbolInfo(expression, cancellationToken).Symbol!.ContainingType.Locations.Any(location => location.IsInSource);

    static ITypeSymbol TypeOf(ISymbol variable) => variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;

    static bool IsAccepted(ITypeSymbol type)
        => WithoutNullable(type) is var plain && (plain.TypeKind == TypeKind.Enum || (VariableTypes.Contains(plain.SpecialType) && !plain.IsNativeIntegerType));

    static ITypeSymbol WithoutNullable(ITypeSymbol type)
        => type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : type;

    /// <summary>The implicit conversions of constants keep their value, so numbers of different types can be compared as numbers.</summary>
    static object ValueOf(object constant) => constant switch
    {
        bool or string => constant,
        char character => new BigInteger(character),
        _ => BigInteger.Parse(Convert.ToString(constant, CultureInfo.InvariantCulture)!, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture),
    };
}
