using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Whether a method can run without a call that names it: because of its name, its type or an attribute.</summary>
public static class MethodRoles
{
    /// <summary>Names that the compiler, the runtime or a common framework looks up without the code naming them, beyond <see cref="MethodTargets.PatternNames"/>.</summary>
    public static readonly IReadOnlySet<string> ConventionNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "Main", "Configure", "ConfigureServices", "ConfigureContainer", "InvokeAsync", "Clone", "CompareTo", "InitializeComponent",
        "SetResult", "SetException", "SetStateMachine", "Start", "AwaitOnCompleted", "AwaitUnsafeOnCompleted", "Task",
    };

    /// <summary>The names among <see cref="ConventionNames"/> that mean something only in the builder of an <c>async</c> method.</summary>
    static readonly HashSet<string> NamesInAsyncBuilders = new(StringComparer.Ordinal) { "SetResult", "SetException", "SetStateMachine", "Start", "AwaitOnCompleted", "AwaitUnsafeOnCompleted", "Task" };

    /// <summary>Serializers and designers look for a method with one of these before the name of a property.</summary>
    static readonly string[] PrefixesOfPropertyNames = ["ShouldSerialize", "Reset"];

    /// <summary>
    /// Attributes that make nothing call the function, and say nothing about the position of a parameter.
    /// Those that name a parameter do so by its name.
    /// </summary>
    static readonly HashSet<string> AttributesWithoutRole = new(StringComparer.Ordinal)
    {
        "System.ObsoleteAttribute",
        "System.Diagnostics.DebuggerHiddenAttribute",
        "System.Diagnostics.DebuggerNonUserCodeAttribute",
        "System.Diagnostics.DebuggerStepThroughAttribute",
        "System.Diagnostics.CodeAnalysis.AllowNullAttribute",
        "System.Diagnostics.CodeAnalysis.DisallowNullAttribute",
        "System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute",
        "System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute",
        "System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute",
        "System.Diagnostics.CodeAnalysis.MaybeNullAttribute",
        "System.Diagnostics.CodeAnalysis.MaybeNullWhenAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullWhenAttribute",
        "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute",
        "System.Diagnostics.Contracts.PureAttribute",
        "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute",
        "System.Runtime.CompilerServices.CallerFilePathAttribute",
        "System.Runtime.CompilerServices.CallerLineNumberAttribute",
        "System.Runtime.CompilerServices.CallerMemberNameAttribute",
        "System.Runtime.CompilerServices.MethodImplAttribute",
    };

    /// <summary>These are about the calls of the method that the code writes, which a change of the method keeps.</summary>
    static readonly string[] AttributesThatOnlyMatterAtCalls =
    [
        "System.Diagnostics.ConditionalAttribute",
        "System.ComponentModel.DescriptionAttribute",
        "System.ComponentModel.EditorBrowsableAttribute",
        "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute",
        "System.Diagnostics.CodeAnalysis.RequiresUnreferencedCodeAttribute",
        "System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute",
        "System.Runtime.Versioning.SupportedOSPlatformAttribute",
        "System.Runtime.Versioning.UnsupportedOSPlatformAttribute",
    ];

    static readonly string[] AttributesThatMakeTheRuntimeCall = ["System.Runtime.CompilerServices.ModuleInitializerAttribute", "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute"];

    /// <summary>Game engines call methods of the types that derive from theirs by name, private ones too: `Awake`, `Update`, `OnEnable`, `_Ready` and many more.</summary>
    static readonly string[] NamespacesOfEnginesThatCallByName = ["UnityEngine", "UnityEditor", "Godot"];

    /// <summary>Refuses a method that something looks for by its name, or that a framework may call because of an attribute, for a refactoring that changes its signature, its container or whether it is static.</summary>
    public static RefusalReason? FindRole(IMethodSymbol method)
    {
        if (IsFoundByName(method) || method.GetAttributes().Any(attribute => AttributesThatMakeTheRuntimeCall.Contains(attribute.AttributeClass?.ToDisplayString())))
        {
            return new RefusalReason(
                RefusalCodes.ImplicitReference,
                $"The compiler, the runtime or a framework may call `{method.Name}`, or look for a method with that name, without the code naming it.",
                Ranges.FromLocation(method.Locations[0]),
                null);
        }

        return FindEngineType(method.ContainingType) is { } engineType
            ? new RefusalReason(RefusalCodes.ImplicitReference, $"`{method.ContainingType.Name}` derives from `{engineType.Name}`, whose engine calls methods it finds by name, and the tool does not know which names.", Ranges.FromLocation(method.Locations[0]), null)
            : FindUnknownAttribute(method, AttributesThatOnlyMatterAtCalls);
    }

    /// <summary>Refuses an attribute that may make something call the method, such as one of a test framework, or that may depend on its parameters.</summary>
    /// <param name="alsoAllowed">More attributes, by their full names, that do not matter to the change.</param>
    public static RefusalReason? FindUnknownAttribute(IMethodSymbol method, IReadOnlyCollection<string> alsoAllowed)
    {
        var attributes = method.GetAttributes().Concat(method.GetReturnTypeAttributes()).Concat(method.Parameters.SelectMany(parameter => parameter.GetAttributes()));
        var unknown = attributes.FirstOrDefault(attribute => attribute.AttributeClass is not { } type || !type.DeclaringSyntaxReferences.IsEmpty || !(AttributesWithoutRole.Contains(type.ToDisplayString()) || alsoAllowed.Contains(type.ToDisplayString())));
        return unknown is null
            ? null
            : new RefusalReason(
                RefusalCodes.UnsupportedAttributeOrModifier,
                $"`[{unknown.AttributeClass?.Name}]` on the method or a parameter may make something call the method, or depend on its parameters.",
                unknown.ApplicationSyntaxReference is { } syntax ? Ranges.FromSpan(syntax.SyntaxTree, syntax.Span) : null,
                null);
    }

    /// <summary>The type of a game engine that <paramref name="type"/> derives from, or null.</summary>
    public static INamedTypeSymbol? FindEngineType(INamedTypeSymbol type)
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

    static bool IsFoundByName(IMethodSymbol method)
        => MethodTargets.PatternNames.Contains(method.Name)
            || (ConventionNames.Contains(method.Name) && (!NamesInAsyncBuilders.Contains(method.Name) || !method.ContainingType.GetMembers("SetStateMachine").IsEmpty))
            || PrefixesOfPropertyNames.Any(prefix => method.Name.StartsWith(prefix, StringComparison.Ordinal) && method.Name.Length > prefix.Length && !method.ContainingType.GetMembers(method.Name[prefix.Length..]).IsEmpty);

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
