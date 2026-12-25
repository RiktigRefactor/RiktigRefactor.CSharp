using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// What a framework or library may find by its name or an attribute.
/// The tool does not account for it, so a refactoring that changes such a member warns where this can be told cheaply.
/// </summary>
public static class FrameworkUse
{
    /// <summary>Names that common application frameworks and designers look up.</summary>
    static readonly HashSet<string> Names = new(StringComparer.Ordinal) { "Configure", "ConfigureServices", "ConfigureContainer", "InvokeAsync", "InitializeComponent" };

    /// <summary>Game engines find members of the types that derive from theirs by name, private ones too: methods such as `Awake`, `Update`, `OnEnable` and `_Ready`, and the fields that they save.</summary>
    static readonly string[] NamespacesOfEnginesThatCallByName = ["UnityEngine", "UnityEditor", "Godot"];

    /// <summary>True for an attribute that neither the workspace declares nor the compiler, the runtime or the standard library acts on.</summary>
    public static bool IsFrameworkAttribute(INamedTypeSymbol? type)
        => type is { TypeKind: not TypeKind.Error, DeclaringSyntaxReferences.IsEmpty: true } && !RecognizedNames.MayBeRecognized(type.ToDisplayString());

    /// <summary>The warnings for a declaration that is changed: its attributes, and, for a member, its name and the engine its type derives from.</summary>
    /// <param name="changed">The declaration as it was.</param>
    /// <param name="newType">The type the member moves to, or null if it stays.</param>
    /// <param name="newName">The name it gets, or null if it keeps its name.</param>
    public static IEnumerable<Warning> FindWarnings(ISymbol changed, INamedTypeSymbol? newType = null, string? newName = null)
    {
        var location = Ranges.FromLocation(changed.Locations.First(place => place.IsInSource));
        return AttributesOf(changed).Where(attribute => IsFrameworkAttribute(attribute.AttributeClass)).Select(attribute => attribute.AttributeClass!.Name)
            .Select(attribute => Warn($"`[{attribute}]` may make a framework find or call `{changed.Name}`, which the change does not account for.", location))
            .Concat(WarnAboutRole(changed, changed.Name, changed.ContainingType, location))
            .Concat(WarnAboutRole(changed, newName ?? changed.Name, newType ?? changed.ContainingType, location))
            .Distinct();
    }

    static IEnumerable<AttributeData> AttributesOf(ISymbol symbol)
        => symbol is IMethodSymbol method
            ? method.GetAttributes().Concat(method.GetReturnTypeAttributes()).Concat(method.Parameters.SelectMany(parameter => parameter.GetAttributes()))
            : symbol.GetAttributes();

    /// <summary>An engine finds methods by name to call them, and fields and properties to show and save them.</summary>
    static IEnumerable<Warning> WarnAboutRole(ISymbol symbol, string name, INamedTypeSymbol? type, FileRange? location) => symbol switch
    {
        IMethodSymbol { MethodKind: not MethodKind.LocalFunction } when type is not null => FindWarnings(name, type, location),
        IFieldSymbol or IPropertySymbol or IEventSymbol when type is not null => WarnAboutEngine(type, location),
        _ => [],
    };

    /// <summary>The warnings for a method named <paramref name="name"/> in <paramref name="type"/>.</summary>
    public static IEnumerable<Warning> FindWarnings(string name, INamedTypeSymbol type, FileRange? location)
        => Names.Contains(name)
            ? WarnAboutEngine(type, location).Prepend(Warn($"A framework may look for a method named `{name}`, which the change does not account for.", location))
            : WarnAboutEngine(type, location);

    static IEnumerable<Warning> WarnAboutEngine(INamedTypeSymbol type, FileRange? location)
        => FindEngineType(type) is { } engineType
            ? [Warn($"`{type.Name}` derives from `{engineType.Name}`, whose engine finds members by name, which the change does not account for.", location)]
            : [];

    /// <summary>The warning for an attribute of a framework that is given the name of a member that moves.</summary>
    public static Warning WarnAboutNameInAttribute(string name, FileRange? location)
        => Warn($"An attribute of a framework is given the name of `{name}`, and may look for it in the type it was in, as test data attributes do.", location);

    /// <summary>The warning for an attribute around code that moves out of the body it is on.</summary>
    public static Warning WarnAboutCodeUnderAttribute(string attribute, Location location)
        => Warn($"A library or tool may treat the code in the body under `[{attribute}]` by rules of its own, which would not reach the new method.", Ranges.FromLocation(location));

    static Warning Warn(string message, FileRange? location) => new(WarningCodes.FrameworkMayUse, message, location);

    static INamedTypeSymbol? FindEngineType(INamedTypeSymbol type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (NamespacesOfEnginesThatCallByName.Contains(RootNamespace(current), StringComparer.Ordinal))
            {
                return current;
            }
        }

        return type.AllInterfaces.FirstOrDefault(implemented => NamespacesOfEnginesThatCallByName.Contains(RootNamespace(implemented), StringComparer.Ordinal));
    }

    static string RootNamespace(INamedTypeSymbol type)
    {
        var current = type.ContainingNamespace;
        while (current is { IsGlobalNamespace: false, ContainingNamespace.IsGlobalNamespace: false })
        {
            current = current.ContainingNamespace;
        }

        return current?.Name ?? string.Empty;
    }
}
