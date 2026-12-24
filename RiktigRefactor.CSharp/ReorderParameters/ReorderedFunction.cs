using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>A function in one solution, before or after its parameters are reordered.</summary>
/// <param name="Id">What <see cref="SymbolIdentity.Describe"/> gives for the function in <paramref name="Solution"/>.</param>
public record ReorderedFunction(Solution Solution, string Id, string Name, bool IsConstructor)
{
    public static ReorderedFunction Create(Solution solution, IMethodSymbol function)
        => new(solution, SymbolIdentity.Describe(solution, function), SymbolIdentity.DeclaringTokenText(function), function.MethodKind == MethodKind.Constructor);

    public bool Is(ISymbol? symbol) => symbol is IMethodSymbol && SymbolIdentity.Describe(Solution, symbol) == Id;
}
