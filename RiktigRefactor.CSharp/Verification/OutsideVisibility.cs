using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Verification;

public static class OutsideVisibility
{
    /// <summary>True if code in an assembly outside the workspace can use <paramref name="symbol"/>.</summary>
    public static bool IsVisibleOutsideAssembly(ISymbol symbol)
    {
        var hasFriends = symbol.ContainingAssembly.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.InternalsVisibleToAttribute");
        for (var current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingType)
        {
            var isVisible = current.DeclaredAccessibility switch
            {
                Accessibility.Public => true,
                Accessibility.Protected or Accessibility.ProtectedOrInternal => current.ContainingType is not { IsSealed: true },
                Accessibility.Internal or Accessibility.ProtectedAndInternal => hasFriends,
                _ => false,
            };
            if (!isVisible)
            {
                return false;
            }
        }

        return true;
    }
}
