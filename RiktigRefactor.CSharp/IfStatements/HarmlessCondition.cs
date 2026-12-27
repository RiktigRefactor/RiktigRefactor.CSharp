using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// The conditions whose evaluation does nothing: no effect, no exception, and no code of the program.
/// They test local variables and parameters: a <c>bool</c> alone, a comparison with a constant by a built-in operator, and a test for <c>null</c>, combined with <c>!</c>, <c>&amp;&amp;</c> and <c>||</c>.
/// </summary>
public static class HarmlessCondition
{
    static readonly HashSet<SpecialType> ComparedTypes =
    [
        SpecialType.System_Boolean, SpecialType.System_Char, SpecialType.System_String,
        SpecialType.System_SByte, SpecialType.System_Byte, SpecialType.System_Int16, SpecialType.System_UInt16,
        SpecialType.System_Int32, SpecialType.System_UInt32, SpecialType.System_Int64, SpecialType.System_UInt64,
    ];

    /// <returns>Why the condition is not one of these, or null.</returns>
    public static string? FindProblem(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
    {
        var expression = AndOperands.WithoutParentheses(condition);
        return model.GetOperation(expression, cancellationToken) switch
        {
            IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null, IsLifted: false, Syntax: PrefixUnaryExpressionSyntax not } => FindProblem(model, not.Operand, cancellationToken),
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr, OperatorMethod: null, IsLifted: false, Syntax: BinaryExpressionSyntax both }
                => FindProblem(model, both.Left, cancellationToken) ?? FindProblem(model, both.Right, cancellationToken),
            { Type.SpecialType: SpecialType.System_Boolean } variable when IsVariable(variable) => null,
            IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals, OperatorMethod: null, Type.SpecialType: SpecialType.System_Boolean } comparison when IsHarmless(comparison) => null,
            IIsPatternOperation { Pattern: var pattern } test when IsVariable(test.Value) && IsNullPattern(pattern) => null,
            _ => $"`{expression}` is not a `bool` variable, a comparison of a local variable or a parameter with a constant by a built-in operator, or a test of one for `null`, so evaluating it could do something.",
        };
    }

    static bool IsHarmless(IBinaryOperation comparison)
    {
        var (left, right) = (WithoutConversions(comparison.LeftOperand), WithoutConversions(comparison.RightOperand));
        var (variable, constant) = IsVariable(left) ? (left, right) : (right, left);
        return IsVariable(variable)
            && constant.ConstantValue.HasValue
            && ((constant.ConstantValue.Value is null && variable.Type is not (IDynamicTypeSymbol or IPointerTypeSymbol or IFunctionPointerTypeSymbol)) || (IsCompared(variable.Type) && IsCompared(comparison.LeftOperand.Type)));
    }

    static bool IsNullPattern(IPatternOperation pattern) => pattern switch
    {
        INegatedPatternOperation { Pattern: var inner } => IsNullPattern(inner),
        IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } => true,
        _ => false,
    };

    /// <summary>A reference can refer to anything, and reading what it refers to can fail.</summary>
    static bool IsVariable(IOperation operation)
        => operation is ILocalReferenceOperation { Local: { IsRef: false, IsConst: false }, IsDeclaration: false } or IParameterReferenceOperation { Parameter.RefKind: RefKind.None }
            && operation.Type is not IDynamicTypeSymbol;

    static IOperation WithoutConversions(IOperation operation)
    {
        while (operation is IConversionOperation { IsImplicit: true, OperatorMethod: null } conversion && !conversion.GetConversion().IsDynamic)
        {
            operation = conversion.Operand;
        }

        return operation;
    }

    static bool IsCompared(ITypeSymbol? type)
    {
        var plain = type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : type;
        return plain is not null && (plain.TypeKind == TypeKind.Enum || ComparedTypes.Contains(plain.SpecialType));
    }
}
