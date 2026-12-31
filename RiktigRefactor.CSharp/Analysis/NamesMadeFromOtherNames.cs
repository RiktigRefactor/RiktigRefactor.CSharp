using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Names that .NET's own libraries make from the name of another declaration and then look for, so that no string in the program has them.
/// Each entry is here because the documentation of the library says so; the list is not complete, see TODO.md.
/// </summary>
public static class NamesMadeFromOtherNames
{
    /// <summary>What is put before and after the name of a property, to find a member of the same type.</summary>
    static readonly (string Before, string After, string Reader)[] Forms =
    [
        ("ShouldSerialize", "", "`TypeDescriptor` and `XmlSerializer` ask it whether to write the property"),
        ("Reset", "", "`TypeDescriptor` calls it to reset the property"),
        ("", "Specified", "`XmlSerializer` asks it whether the property has a value"),
        ("", "Changed", "`TypeDescriptor` takes it for the event that says the property changed"),
    ];

    /// <summary>A warning for each role that <paramref name="declaration"/> has by its name next to another member, or would have or give as <paramref name="newName"/>.</summary>
    public static IEnumerable<Warning> Find(ISymbol declaration, string oldName, string newName)
    {
        var location = declaration.Locations.FirstOrDefault(place => place.IsInSource) is { } place ? Ranges.FromLocation(place) : null;
        if (declaration.ContainingType is not { } type || declaration is INamedTypeSymbol)
        {
            yield break;
        }

        var others = TypeAndBases(type).SelectMany(owner => owner.GetMembers()).Where(member => !SymbolEqualityComparer.Default.Equals(member, declaration)).Select(member => member.Name).ToHashSet(StringComparer.Ordinal);
        foreach (var name in new[] { oldName, newName })
        {
            foreach (var (before, after, reader) in Forms)
            {
                var isMadeFromOther = name.Length > before.Length + after.Length && name.StartsWith(before, StringComparison.Ordinal) && name.EndsWith(after, StringComparison.Ordinal) && others.Contains(name[before.Length..^after.Length]);
                if (isMadeFromOther || others.Contains(before + name + after))
                {
                    var made = isMadeFromOther ? name : before + name + after;
                    yield return new Warning(WarningCodes.DynamicAccess, $"`{made}` is found by its name, which is made from the name of a property: {reader}. The change would make or break that pair.", location);
                }
            }
        }
    }

    static IEnumerable<INamedTypeSymbol> TypeAndBases(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            yield return current;
        }
    }
}
