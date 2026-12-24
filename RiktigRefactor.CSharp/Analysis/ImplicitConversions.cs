using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Tells which implicit conversions run no code of the program and can't fail.</summary>
public static class ImplicitConversions
{
    /// <summary>
    /// False for a user-defined conversion, which runs code, a <c>dynamic</c> one, which can fail, and anything not known to do neither.
    /// Converting a tuple converts its elements, also inside a nullable conversion, which Roslyn reports as the only one.
    /// </summary>
    public static bool HasNoEffect(Conversion conversion, ITypeSymbol? target)
        => conversion.IsIdentity
            || (conversion is { IsImplicit: true, IsUserDefined: false }
                && (conversion.IsNumeric || conversion.IsReference || conversion.IsBoxing || conversion.IsNullLiteral || conversion.IsEnumeration || conversion.IsConstantExpression || conversion.IsDefaultLiteral
                    || (conversion.IsNullable && !IsNullableTuple(target))));

    /// <summary>True if passing the argument runs no conversion that has an effect.</summary>
    public static bool HaveNoEffect(IArgumentOperation argument)
    {
        for (var value = argument.Value; value is IConversionOperation conversion; value = conversion.Operand)
        {
            if (conversion.IsImplicit && !HasNoEffect(conversion.GetConversion(), conversion.Type))
            {
                return false;
            }
        }

        return true;
    }

    static bool IsNullableTuple(ITypeSymbol? type)
        => type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable && nullable.TypeArguments[0].IsTupleType;
}
