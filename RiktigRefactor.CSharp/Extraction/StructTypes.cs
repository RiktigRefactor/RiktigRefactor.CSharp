using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Extraction;

public static class StructTypes
{
    /// <summary>
    /// True if a struct that this code doesn't name can be in a variable of the type, and have its members called there.
    /// Any code that uses this code can choose it, also code that is not loaded, so nothing is known about what its members do.
    /// </summary>
    public static bool IsOrHoldsTypeParameter(ITypeSymbol? type) => type switch
    {
        ITypeParameterSymbol parameter => !parameter.IsReferenceType,
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named => TypeArgumentsOf(named).Any(IsOrHoldsTypeParameter),
        _ => false,
    };

    public static IEnumerable<ITypeSymbol> TypeArgumentsOf(INamedTypeSymbol type)
        => type.ContainingType is { } outer ? type.TypeArguments.Concat(TypeArgumentsOf(outer)) : type.TypeArguments;
}
