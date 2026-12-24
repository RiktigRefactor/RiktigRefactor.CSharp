using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

public static class NullableTypes
{
    /// <summary>The <c>T</c> of a <c>T?</c> of a value type, or null for any other type.</summary>
    public static ITypeSymbol? ValueTypeIn(ITypeSymbol? type)
        => type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : null;
}
