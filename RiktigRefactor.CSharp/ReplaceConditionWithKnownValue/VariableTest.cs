using System.Globalization;
using System.Numerics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.IfStatements;

namespace RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

/// <summary>A test that a variable has a value, such as <c>kind == null</c>; the variable of <c>if (isNew)</c> is tested for <c>true</c>.</summary>
/// <param name="Value">A <see cref="BigInteger"/> for a number, a character or a member of an enumeration, a string, a <c>bool</c>, or null.</param>
/// <param name="IsNegated">True if the condition holds when the variable does not have the value.</param>
/// <param name="HasNamedConstant">True if the value comes from a name of the program or a library.</param>
public record VariableTest(ISymbol Variable, object? Value, bool IsNegated, bool HasNamedConstant)
{
    /// <returns>The test, or null if the condition is not one of a variable that <see cref="HarmlessCondition"/> accepts.</returns>
    public static VariableTest? Read(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
    {
        var expression = AndOperands.WithoutParentheses(condition);
        return HarmlessCondition.FindProblem(model, expression, cancellationToken) is not null
            ? null
            : model.GetOperation(expression, cancellationToken) switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison => ReadComparison(model, comparison, cancellationToken),
                IIsPatternOperation pattern => VariableOf(pattern.Value) is { } tested ? new VariableTest(tested, null, IsNegatedPattern(pattern.Pattern), false) : null,
                { } alone => VariableOf(alone) is { } flag ? new VariableTest(flag, true, false, false) : null,
                null => null,
            };
    }

    /// <summary>What this test gives when <paramref name="known"/>, which is about the same variable, gave <paramref name="outcome"/>; null when that says nothing.</summary>
    public bool? ResultAfter(VariableTest known, bool outcome)
    {
        var hadValue = outcome != known.IsNegated;
        bool? hasValue = hadValue ? Equals(Value, known.Value)
            : Equals(Value, known.Value) ? false
            : IsOtherBoolean(known) ? true
            : null;
        return hasValue is { } has ? has != IsNegated : null;
    }

    /// <summary>A `bool` that is not `true` is `false`, unless it can be null.</summary>
    bool IsOtherBoolean(VariableTest known)
        => Value is bool && known.Value is bool && TypeOf(Variable).SpecialType == SpecialType.System_Boolean;

    static VariableTest? ReadComparison(SemanticModel model, IBinaryOperation comparison, CancellationToken cancellationToken)
    {
        var syntax = (BinaryExpressionSyntax)comparison.Syntax;
        var isLeft = VariableOf(comparison.LeftOperand) is not null;
        var constantSide = AndOperands.WithoutParentheses(isLeft ? syntax.Right : syntax.Left);
        return (VariableOf(comparison.LeftOperand) ?? VariableOf(comparison.RightOperand)) is { } variable && model.GetConstantValue(constantSide, cancellationToken) is { HasValue: true, Value: var constant }
            ? new VariableTest(variable, ValueOf(constant), comparison.OperatorKind == BinaryOperatorKind.NotEquals, constantSide.DescendantNodesAndSelf().Any(node => node is SimpleNameSyntax))
            : null;
    }

    static bool IsNegatedPattern(IPatternOperation pattern) => pattern is INegatedPatternOperation negated && !IsNegatedPattern(negated.Pattern);

    static ISymbol? VariableOf(IOperation operation) => operation switch
    {
        IConversionOperation { IsImplicit: true } conversion => VariableOf(conversion.Operand),
        ILocalReferenceOperation { Local.IsConst: false } local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        _ => null,
    };

    static ITypeSymbol TypeOf(ISymbol variable) => variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;

    /// <summary>The conversions of a comparison keep the value of a number, so numbers of different types can be compared as numbers.</summary>
    static object? ValueOf(object? constant) => constant switch
    {
        null or bool or string => constant,
        char character => new BigInteger(character),
        _ => BigInteger.Parse(Convert.ToString(constant, CultureInfo.InvariantCulture)!, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture),
    };
}
