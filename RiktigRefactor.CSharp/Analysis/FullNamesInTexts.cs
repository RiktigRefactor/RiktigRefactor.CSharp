using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds texts anywhere in the workspace that have the full name of a type or namespace, or those of a type and of its member.
/// Such a text is nearly always there to be looked up, wherever it is kept before that, so only one that a call shows to people is left out.
/// Names that are put together when the program runs are not found.
/// </summary>
public static class FullNamesInTexts
{
    /// <summary>A warning for each text that names <paramref name="renamed"/> in full, by its old or its new name.</summary>
    public static async Task<IReadOnlyList<Warning>> FindTypeAsync(Solution solution, INamespaceOrTypeSymbol renamed, string newName, CancellationToken cancellationToken)
    {
        var names = new[] { FullName.Of(renamed), FullName.Of(renamed, newName) };
        var texts = await LookedUpAsync(solution, renamed, cancellationToken).ConfigureAwait(false);
        var comparison = await ComparisonAsync(solution, comparison => texts.Any(text => names.Any(name => name.IsIn(text.Value, comparison))), cancellationToken).ConfigureAwait(false);
        return [.. from text in texts
                   let named = names.FirstOrDefault(name => name.IsIn(text.Value, comparison))
                   where named is not null
                   select WarningAt(text, $"has the full name `{named.Dotted}`")];
    }

    /// <summary>A warning for each text that has one of <paramref name="names"/> of a member, when a text has the full name of one of <paramref name="types"/>, or of a type that inherits from one, too.</summary>
    /// <param name="renamed">A declaration that is renamed, whose `nameof` gives the new name, or null.</param>
    public static async Task<IReadOnlyList<Warning>> FindMemberAsync(Solution solution, IReadOnlyList<INamedTypeSymbol> types, IReadOnlyList<string> names, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var texts = await LookedUpAsync(solution, renamed, cancellationToken).ConfigureAwait(false);
        var spellings = names.SelectMany(ReflectionLookups.SpellingsOf).ToList();
        if (!texts.Any(text => spellings.Any(name => IdentifierText.Mentions(text.Value, name, StringComparison.OrdinalIgnoreCase))))
        {
            return [];
        }

        var owners = await OwnersAsync(solution, types, cancellationToken).ConfigureAwait(false);
        var comparison = await ComparisonAsync(solution, comparison => Find(comparison).Count > 0, cancellationToken).ConfigureAwait(false);
        return [.. Find(comparison).Select(text => WarningAt(text, $"has the name of the member `{names[0]}`, and a string has the full name of a type with it"))];

        List<SpelledText> Find(StringComparison comparison)
        {
            var isOwnerNamed = texts.Any(text => NamesOwner(text, comparison));
            return isOwnerNamed ? [.. texts.Where(text => NamesMember(text, comparison))] : [];
        }

        bool NamesOwner(SpelledText text, StringComparison comparison) => owners.Any(owner => spellings.Any(name => owner.IsOwnerIn(text.Value, name, comparison)));

        bool NamesMember(SpelledText text, StringComparison comparison)
            => spellings.Any(name => text.Value.Equals(name, comparison) || (IdentifierText.Mentions(text.Value, name, comparison) && NamesOwner(text, comparison)));
    }

    static async Task<List<SpelledText>> LookedUpAsync(Solution solution, ISymbol? renamed, CancellationToken cancellationToken)
        => [.. (await SpelledTexts.InAsync(solution, renamed, cancellationToken).ConfigureAwait(false)).Where(text => !text.IsOnlyShown)];

    /// <summary>Case matters, unless a text has the name only in another case, and the workspace has a lookup that may ignore case.</summary>
    static async Task<StringComparison> ComparisonAsync(Solution solution, Func<StringComparison, bool> finds, CancellationToken cancellationToken)
        => !finds(StringComparison.Ordinal) && finds(StringComparison.OrdinalIgnoreCase) && await ReflectionLookups.AnyMayIgnoreCaseAsync(solution, cancellationToken).ConfigureAwait(false)
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

    /// <summary>The full names of the types, and of those that inherit from them.</summary>
    static async Task<HashSet<FullName>> OwnersAsync(Solution solution, IReadOnlyList<INamedTypeSymbol> types, CancellationToken cancellationToken)
    {
        var owners = new HashSet<FullName>();
        foreach (var type in types.Select(type => type.OriginalDefinition).Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default))
        {
            var heirs = await HeirsAsync(solution, type, cancellationToken).ConfigureAwait(false);
            owners.UnionWith(heirs.Prepend(type).Select(owner => FullName.Of(owner)));
        }

        return owners;
    }

    static async Task<IEnumerable<INamedTypeSymbol>> HeirsAsync(Solution solution, INamedTypeSymbol type, CancellationToken cancellationToken)
        => type.TypeKind == TypeKind.Interface
            ? (await SymbolFinder.FindDerivedInterfacesAsync(type, solution, cancellationToken: cancellationToken).ConfigureAwait(false))
                .Concat(await SymbolFinder.FindImplementationsAsync(type, solution, cancellationToken: cancellationToken).ConfigureAwait(false))
            : await SymbolFinder.FindDerivedClassesAsync(type, solution, cancellationToken: cancellationToken).ConfigureAwait(false);

    static Warning WarningAt(SpelledText text, string reason)
        => new(
            WarningCodes.DynamicAccess,
            $"The string `{text.Place}` {reason}, so code that looks it up when it runs would find something else, or nothing, after the change.",
            Ranges.FromSpan(text.Place.SyntaxTree, text.Place.Span));
}
