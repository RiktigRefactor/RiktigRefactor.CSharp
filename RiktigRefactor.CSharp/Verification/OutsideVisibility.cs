using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

public static class OutsideVisibility
{
    /// <summary>One warning for each declaration that code outside the workspace could be using, which the tool can't update.</summary>
    /// <param name="changed">The declarations that are renamed, moved, removed or given another signature.</param>
    /// <param name="whatOutsideCodeSees">What happens to such code, as the end of a sentence.</param>
    public static IEnumerable<Warning> FindWarnings(IEnumerable<ISymbol> changed, string whatOutsideCodeSees)
        => changed
            .Where(MayBeUsedOutside)
            .Select(symbol => (Name: SymbolIdentity.DeclaringTokenText(symbol), Location: symbol.Locations.First(location => location.IsInSource)))
            .DistinctBy(declaration => declaration.Location)
            .OrderBy(declaration => declaration.Location.SourceTree!.FilePath, StringComparer.Ordinal)
            .ThenBy(declaration => declaration.Location.SourceSpan.Start)
            .Select(declaration => new Warning(WarningCodes.VisibleOutsideWorkspace, $"`{declaration.Name}` can be used from outside the workspace, {whatOutsideCodeSees}.", Ranges.FromLocation(declaration.Location)));

    static bool MayBeUsedOutside(ISymbol symbol) => symbol switch
    {
        ILocalSymbol or ILabelSymbol or IAliasSymbol or IRangeVariableSymbol or ITypeParameterSymbol or IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction } => false,
        IParameterSymbol parameter => MayBeUsedOutside(parameter.ContainingSymbol),
        INamespaceSymbol declared => MethodTargets.AllTypes(declared).Any(IsVisibleOutsideAssembly),
        _ => IsVisibleOutsideAssembly(symbol),
    };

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
                Accessibility.NotApplicable => true,
                _ => false,
            };
            if (!isVisible)
            {
                return false;
            }
        }

        return true;
    }

    internal static RefactoringResult WithUnseenCallerWarnings(RefactoringResult result, IMethodSymbol method)
    {
        return result
            .WithWarnings(FrameworkUse.FindWarnings(method))
            .WithWarnings(OutsideVisibility.FindWarnings([method], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }
}
