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

    /// <summary>Game engines call methods of the types that derive from theirs by name, private ones too: `Awake`, `Update`, `OnEnable`, `_Ready` and many more.</summary>
    static readonly string[] NamespacesOfEnginesThatCallByName = ["UnityEngine", "UnityEditor", "Godot"];

    /// <summary>True for an attribute that neither the workspace declares nor the compiler, the runtime or the standard library acts on.</summary>
    public static bool IsFrameworkAttribute(INamedTypeSymbol? type)
        => type is { TypeKind: not TypeKind.Error, DeclaringSyntaxReferences.IsEmpty: true } && !RecognizedNames.MayBeRecognized(type.ToDisplayString());

    /// <summary>The warnings for a method that is changed: its attributes, its name and the engine its type derives from.</summary>
    /// <param name="newType">The type the method moves to, or null if it stays.</param>
    public static IEnumerable<Warning> FindWarnings(IMethodSymbol method, INamedTypeSymbol? newType = null)
        => FindEveryWarning(method, newType ?? method.ContainingType).Distinct();

    static IEnumerable<Warning> FindEveryWarning(IMethodSymbol method, INamedTypeSymbol newType)
    {
        var location = Ranges.FromLocation(method.Locations[0]);
        var attributes = method.GetAttributes().Concat(method.GetReturnTypeAttributes()).Concat(method.Parameters.SelectMany(parameter => parameter.GetAttributes()));
        foreach (var name in attributes.Where(attribute => IsFrameworkAttribute(attribute.AttributeClass)).Select(attribute => attribute.AttributeClass!.Name).Distinct(StringComparer.Ordinal))
        {
            yield return Warn($"`[{name}]` may make a framework find or call `{method.Name}`, which the change does not account for.", location);
        }

        foreach (var warning in FindWarnings(method.Name, method.ContainingType, location).Concat(FindWarnings(method.Name, newType, location)))
        {
            yield return warning;
        }
    }

    /// <summary>The warnings for a method named <paramref name="name"/> in <paramref name="type"/>.</summary>
    public static IEnumerable<Warning> FindWarnings(string name, INamedTypeSymbol type, FileRange? location)
    {
        if (Names.Contains(name))
        {
            yield return Warn($"A framework may look for a method named `{name}`, which the change does not account for.", location);
        }

        if (FindEngineType(type) is { } engineType)
        {
            yield return Warn($"`{type.Name}` derives from `{engineType.Name}`, whose engine calls methods it finds by name, which the change does not account for.", location);
        }
    }

    /// <summary>The warning for an attribute of a framework that is given the name of a member that moves.</summary>
    public static Warning WarnAboutNameInAttribute(string name, FileRange? location)
        => Warn($"An attribute of a framework is given the name of `{name}`, and may look for it in the type it was in, as test data attributes do.", location);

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
