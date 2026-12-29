using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Proves two arguments of one call independent, as the specification defines it, with everything that is done to pass them, such as their implicit conversions.
/// Only simple arguments are proven: constants, variables, fields of <c>this</c>, and arithmetic on them that can't fail.
/// </summary>
public class ArgumentIndependence(SemanticModel model, CancellationToken cancellationToken)
{
    readonly Dictionary<ISymbol, VariableUses> _uses = [with(SymbolEqualityComparer.Default)];

    public bool AreIndependent(IArgumentOperation first, IArgumentOperation second)
        => !DeclaresNameUsedIn(first.Syntax, second.Syntax)
            && !DeclaresNameUsedIn(second.Syntax, first.Syntax)
            && ((HasNoEffect(first) && HasNoEffect(second)) || IsUnaffectedBy(first, second) || IsUnaffectedBy(second, first));

    /// <summary>The scope of a variable that an argument declares starts there, so an argument that uses it must stay after it.</summary>
    static bool DeclaresNameUsedIn(SyntaxNode declaring, SyntaxNode other)
    {
        var declared = declaring.DescendantNodes().OfType<SingleVariableDesignationSyntax>().Select(designation => designation.Identifier.ValueText).ToHashSet(StringComparer.Ordinal);
        return declared.Count > 0 && other.DescendantNodes().OfType<IdentifierNameSyntax>().Any(name => declared.Contains(name.Identifier.ValueText));
    }

    /// <summary>True if evaluating the argument changes nothing and can't fail.</summary>
    bool HasNoEffect(IArgumentOperation argument) => IsPassedVariable(argument) || HasNoEffect(argument.Value, null);

    /// <summary>True if the argument has no effect, and evaluating <paramref name="other"/> first can't change what it passes.</summary>
    bool IsUnaffectedBy(IArgumentOperation argument, IArgumentOperation other) => IsPassedVariable(argument) || HasNoEffect(argument.Value, other.Syntax);

    /// <summary>
    /// True for a variable passed by <c>ref</c> or <c>out</c>: which variable it is can't change, and its value is not read.
    /// What a <c>ref</c> variable refers to can, so one is not accepted. For <c>in</c>, the compiler may pass a copy, so the value matters.
    /// </summary>
    static bool IsPassedVariable(IArgumentOperation argument)
        => argument is { Parameter.RefKind: RefKind.Ref or RefKind.Out }
            && argument.Value is IDiscardOperation
                or IDeclarationExpressionOperation { Expression: ILocalReferenceOperation or IDiscardOperation }
                or ILocalReferenceOperation { Local.IsRef: false }
                or IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol { MethodKind: not MethodKind.Constructor } } };

    /// <param name="other">Code that may run first, or null to ask only whether the value has no effect of its own.</param>
    bool HasNoEffect(IOperation value, SyntaxNode? other)
    {
        if (value.ConstantValue.HasValue)
        {
            return true;
        }

        return value switch
        {
            ILiteralOperation or IDefaultValueOperation => true,
            IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } self => other is null || self.Type is { IsReferenceType: true },
            IConversionOperation conversion => IsConversionWithoutEffect(conversion) && HasNoEffect(conversion.Operand, other),
            ILocalReferenceOperation { Local: { IsRef: false } local } => other is null || UsesOf(local).IsUnchangedBy(other),
            IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter } => other is null || UsesOf(parameter).IsUnchangedBy(other),
            IFieldReferenceOperation { Field: { IsStatic: false, IsVolatile: false, IsFixedSizeBuffer: false }, Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } } => other is null,
            IUnaryOperation unary => IsArithmeticThatCannotFail(unary) && HasNoEffect(unary.Operand, other),
            IBinaryOperation binary => IsArithmeticThatCannotFail(binary) && HasNoEffect(binary.LeftOperand, other) && HasNoEffect(binary.RightOperand, other),
            _ => false,
        };
    }

    static bool IsConversionWithoutEffect(IConversionOperation operation)
    {
        var conversion = operation.GetConversion();
        return conversion is { IsImplicit: true, IsUserDefined: false }
            && (conversion.IsIdentity || conversion.IsNumeric || conversion.IsReference || conversion.IsBoxing || conversion.IsNullable || conversion.IsNullLiteral || conversion.IsEnumeration || conversion.IsConstantExpression || conversion.IsDefaultLiteral);
    }

    static bool IsArithmeticThatCannotFail(IUnaryOperation unary)
        => unary is { OperatorMethod: null, IsChecked: false, IsLifted: false, OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus or UnaryOperatorKind.Not or UnaryOperatorKind.BitwiseNegation }
            && IsPrimitive(unary.Operand.Type);

    static bool IsArithmeticThatCannotFail(IBinaryOperation binary)
        => binary is { OperatorMethod: null, IsChecked: false, IsLifted: false }
            && binary.OperatorKind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply
                or BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr or BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr
                or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
                or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
            && IsPrimitive(binary.LeftOperand.Type)
            && IsPrimitive(binary.RightOperand.Type);

    /// <summary>Not <c>decimal</c>, whose arithmetic throws on overflow.</summary>
    static bool IsPrimitive(ITypeSymbol? type)
        => type?.SpecialType is SpecialType.System_Boolean or SpecialType.System_Char
            or SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
            or SpecialType.System_Single or SpecialType.System_Double;

    VariableUses UsesOf(ISymbol variable)
    {
        if (!this._uses.TryGetValue(variable, out var uses))
        {
            uses = new VariableUses(model, variable, cancellationToken);
            this._uses[variable] = uses;
        }

        return uses;
    }
}
