using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>The end of a value that a caller no longer holds, which matters for an object that does something when it is freed.</summary>
public static class ReleasedValues
{
    /// <summary>True for a type whose values hold no object that does something when it is freed: numbers, <c>bool</c>, <c>char</c>, <c>string</c>, enumerations, and nullable ones.</summary>
    public static bool IsPlainValue(ITypeSymbol type)
        => type.TypeKind == TypeKind.Enum
            || type.SpecialType is (>= SpecialType.System_Boolean and <= SpecialType.System_UIntPtr) or SpecialType.System_DateTime
            || (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] } && IsPlainValue(underlying));
}
