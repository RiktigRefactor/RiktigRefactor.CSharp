using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>Tells whether a lookup of a member by its <c>nameof</c> finds what is renamed, and finds it under the new name too.</summary>
/// <param name="solution">The solution before the rename.</param>
/// <param name="renamed">Everything that gets the new name.</param>
public class RenamedMemberLookups(Solution solution, IReadOnlyCollection<ISymbol> renamed, string newName)
{
    const BindingFlags DefaultFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

    /// <summary>What a library calls the parameter of an attribute that takes the name of a member to look up. Data has other names, such as <c>name</c> or <c>propertyName</c> for a JSON key.</summary>
    static readonly string[] EndingsOfParametersForMembers = ["memberName", "sourceName", "methodName"];

    /// <summary>Compared as places, because each project has symbols of its own for a declaration.</summary>
    readonly HashSet<(string File, TextSpan Span)> _renamedPlaces = [.. renamed.SelectMany(PlacesOf)];

    /// <summary>Whether <paramref name="argument"/> is the name in a call such as <c>typeof(Order).GetProperty(nameof(Order.Total))</c>.</summary>
    public bool FindsByReflection(IArgumentOperation argument, INameOfOperation nameOf)
    {
        if (argument is not { Parameter.Name: "name", Parent: IInvocationOperation { Instance: ITypeOfOperation { TypeOperand: INamedTypeSymbol searched } } lookup }
            || lookup.TargetMethod.ContainingType.ToDisplayString() != "System.Type"
            || FlagsOf(lookup) is not { } flags)
        {
            return false;
        }

        return OnlyMembersNamed(nameOf, searched) is { } members
            && members.Any(member => IsOfKind(member, lookup.TargetMethod.Name) && IsVisible(member, searched, flags));
    }

    /// <summary>Whether <paramref name="nameOf"/> is the name in an attribute such as <c>[MemberData(nameof(Cases))]</c>.</summary>
    public async Task<bool> FindsFromAttributeAsync(IAttributeOperation attribute, INameOfOperation nameOf, CancellationToken cancellationToken)
    {
        if (attribute.Operation is not IObjectCreationOperation { Constructor: { } constructor } creation
            || constructor.ContainingType.Locations.Any(location => location.IsInSource)
            || nameOf.Parent is not IArgumentOperation { Parameter: { Type.SpecialType: SpecialType.System_String } parameter }
            || !TakesNameOfMember(parameter)
            || IsOnRenamedMember(attribute)
            || TypeSearchedBy(creation) is not { } searched
            || OnlyMembersNamed(nameOf, searched) is null)
        {
            return false;
        }

        // The attribute is inherited with the member it is on, and may then search the derived type first.
        var derived = await SymbolFinder.FindDerivedClassesAsync(searched.OriginalDefinition, solution, cancellationToken: cancellationToken).ConfigureAwait(false);
        return derived.SelectMany(type => type.GetMembers()).All(member => IsRenamed(member) || !HasOneOfTheNames(member, nameOf));
    }

    /// <summary>An attribute that is given the name of the member it is on does not look it up, but says what the member is called elsewhere.</summary>
    bool IsOnRenamedMember(IAttributeOperation attribute)
        => attribute.Syntax.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } member && attribute.SemanticModel!.GetDeclaredSymbol(member) is { } symbol && IsRenamed(symbol);

    static bool TakesNameOfMember(IParameterSymbol parameter)
        => parameter.ContainingType.ToDisplayString() is "System.ComponentModel.DefaultPropertyAttribute" or "System.ComponentModel.DefaultEventAttribute"
            || EndingsOfParametersForMembers.Any(ending => parameter.Name.EndsWith(ending, StringComparison.OrdinalIgnoreCase));

    static INamedTypeSymbol? TypeSearchedBy(IObjectCreationOperation attribute)
    {
        var given = attribute.Arguments.Select(argument => (argument.Parameter?.Type, argument.Value))
            .Concat(attribute.Initializer?.Initializers.OfType<ISimpleAssignmentOperation>().Select(assignment => (assignment.Target.Type, assignment.Value)) ?? [])
            .Where(pair => pair.Type?.ToDisplayString() is "System.Type" or "System.Type?")
            .Select(pair => pair.Value)
            .ToList();
        if (given.Count > 0)
        {
            return given is [ITypeOfOperation { TypeOperand: INamedTypeSymbol type }] ? type : null;
        }

        var around = attribute.Syntax.FirstAncestorOrSelf<TypeDeclarationSyntax>();
        return around is null ? null : attribute.SemanticModel!.GetDeclaredSymbol(around) as INamedTypeSymbol;
    }

    /// <summary>
    /// The members that a lookup of the string in <paramref name="searched"/> can find, or null unless all of them are renamed and no other member has the new name.
    /// Then the lookup finds the same members before and after, whichever of them it chooses.
    /// </summary>
    List<ISymbol>? OnlyMembersNamed(INameOfOperation nameOf, INamedTypeSymbol searched)
    {
        var named = new List<ISymbol>();
        for (var type = searched; type is not null; type = type.BaseType)
        {
            named.AddRange(type.GetMembers().Where(member => HasOneOfTheNames(member, nameOf)));
        }

        return named.Count > 0 && named.All(IsRenamed) ? named : null;
    }

    bool HasOneOfTheNames(ISymbol member, INameOfOperation nameOf)
    {
        var oldName = nameOf.ConstantValue.Value as string;
        return new[] { member.Name, member.MetadataName }.Any(name => name == oldName || name == newName);
    }

    bool IsRenamed(ISymbol member) => PlacesOf(member).Any(this._renamedPlaces.Contains);

    static IEnumerable<(string File, TextSpan Span)> PlacesOf(ISymbol symbol)
        => symbol.OriginalDefinition.Locations.Where(location => location.IsInSource).Select(location => (location.SourceTree!.FilePath, location.SourceSpan));

    /// <summary>What the lookup searches; null when that is not known, or when it takes names that differ in case.</summary>
    static BindingFlags? FlagsOf(IInvocationOperation lookup)
    {
        var argument = lookup.Arguments.FirstOrDefault(candidate => candidate.Parameter?.Type.ToDisplayString() == "System.Reflection.BindingFlags");
        if (argument is null)
        {
            return DefaultFlags;
        }

        return argument.Value.ConstantValue.Value is int value && !((BindingFlags)value).HasFlag(BindingFlags.IgnoreCase) ? (BindingFlags)value : null;
    }

    static bool IsOfKind(ISymbol member, string lookup) => lookup switch
    {
        "GetProperty" => member is IPropertySymbol,
        "GetField" => member is IFieldSymbol,
        "GetMethod" => member is IMethodSymbol,
        "GetEvent" => member is IEventSymbol,
        "GetNestedType" => member is INamedTypeSymbol { Arity: 0 },
        "GetMember" => member is not INamedTypeSymbol { Arity: > 0 },
        _ => false,
    };

    static bool IsVisible(ISymbol member, INamedTypeSymbol searched, BindingFlags flags)
    {
        var isInherited = !SymbolEqualityComparer.Default.Equals(member.ContainingType.OriginalDefinition, searched.OriginalDefinition);
        var accessibility = member.DeclaredAccessibility == Accessibility.Public ? BindingFlags.Public : BindingFlags.NonPublic;
        if (!flags.HasFlag(accessibility))
        {
            return false;
        }

        if (member is INamedTypeSymbol)
        {
            return !isInherited;
        }

        var isInstance = !member.IsStatic;
        return flags.HasFlag(isInstance ? BindingFlags.Instance : BindingFlags.Static)
            && (!isInherited || (!flags.HasFlag(BindingFlags.DeclaredOnly) && member.DeclaredAccessibility != Accessibility.Private && (isInstance || flags.HasFlag(BindingFlags.FlattenHierarchy))));
    }
}
