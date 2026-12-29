using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks the relationships that no reference names: which member fills each interface slot of each type, which member each member overrides, which member of a record holds each of its positional parameters, and which method is the entry point.
/// They decide what runs at a virtual call, and depend on the names and signatures of members that the call never mentions.
/// </summary>
public static class DispatchVerifier
{
    /// <param name="map">Where an original declaration is now, by the start of its name; null if it is gone.</param>
    public static async Task<RefusalReason?> FindChangeAsync(
        Solution oldSolution,
        Solution newSolution,
        Func<DocumentId, int, (DocumentId Document, int Start)?> map,
        CancellationToken cancellationToken)
    {
        var before = new OperationDescriber(oldSolution, map);
        var after = new OperationDescriber(newSolution, (document, start) => (document, start));
        foreach (var project in oldSolution.Projects)
        {
            var oldCompilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            var newCompilation = (await newSolution.GetProject(project.Id)!.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            if (before.Describe(oldCompilation.GetEntryPoint(cancellationToken)) != after.Describe(newCompilation.GetEntryPoint(cancellationToken)))
            {
                return new RefusalReason(RefusalCodes.BindingWouldChange, "The program would start at a different method.", null, null);
            }

            Dictionary<string, INamedTypeSymbol>? newTypes = TypesByDescription(newCompilation, after);

            foreach (var oldType in MethodTargets.AllTypes(oldCompilation.Assembly.GlobalNamespace))
            {
                if (!newTypes.TryGetValue(before.Describe(oldType), out var newType))
                {
                    return Changed(oldType, "a member");
                }

                var newRelationships = Relationships(newType, after, newCompilation).ToDictionary(relationship => relationship.Key, relationship => relationship.Value, StringComparer.Ordinal);
                var oldRelationships = Relationships(oldType, before, oldCompilation).ToList();
                foreach (var (key, value, slot) in oldRelationships)
                {
                    if (newRelationships.GetValueOrDefault(key) != value)
                    {
                        return Changed(oldType, slot);
                    }
                }

                if (newRelationships.Count != oldRelationships.Count)
                {
                    return Changed(oldType, "a member of a base type or interface");
                }
            }
        }

        return null;
    }

    private static Dictionary<string, INamedTypeSymbol> TypesByDescription(Compilation newCompilation, OperationDescriber after)
    {
        var newTypes = new Dictionary<string, INamedTypeSymbol>(StringComparer.Ordinal);
        foreach (var type in MethodTargets.AllTypes(newCompilation.Assembly.GlobalNamespace))
        {
            newTypes[after.Describe(type)] = type;
        }
        return newTypes;
    }

    static IEnumerable<(string Key, string Value, string Slot)> Relationships(INamedTypeSymbol type, OperationDescriber describer, Compilation compilation)
    {
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct)
        {
            foreach (var slot in type.AllInterfaces.SelectMany(@interface => @interface.GetMembers()).Where(IsMemberWithSlot))
            {
                var implementation = type.FindImplementationForInterfaceMember(slot);
                yield return ($"slot {describer.Describe(slot.ContainingType)} {describer.Describe(slot)}", describer.Describe(implementation), slot.ToDisplayString());
                foreach (var method in MethodsTheRuntimeMayFindFor(slot, implementation, type, compilation).Where(method => !SymbolEqualityComparer.Default.Equals(method, implementation)))
                {
                    yield return ($"runtime slot {describer.Describe(slot.ContainingType)} {describer.Describe(slot)} {describer.Describe(method)}", string.Empty, slot.ToDisplayString());
                }
            }
        }

        foreach (var member in type.GetMembers().Where(IsMemberWithSlot))
        {
            var overridden = OverriddenBy(member);
            if (overridden is not null)
            {
                yield return ($"override {describer.Describe(member)}", describer.Describe(overridden), overridden.ToDisplayString());
            }
        }

        foreach (var parameter in PositionalParameters(type))
        {
            yield return ($"positional {describer.Describe(parameter)}", describer.Describe(FindPositionalMember(type, parameter)), $"the value of `{parameter.Name}`");
        }
    }

    /// <summary>
    /// The runtime fills a slot with a virtual method of the same name and signature, where `ref`, `out` and `in` are the same,
    /// so it can choose one that does not implement the slot in C#.
    /// </summary>
    static IEnumerable<IMethodSymbol> MethodsTheRuntimeMayFindFor(ISymbol slot, ISymbol? implementation, INamedTypeSymbol type, Compilation compilation)
    {
        if (slot is not IMethodSymbol slotMethod)
        {
            return [];
        }

        return slotMethod.Parameters.Any(parameter => parameter.RefKind != RefKind.None)
            ? MethodsWithSameByReferenceParameters(slotMethod, type)
            : MethodsWithSameSignature(slotMethod, implementation, type, compilation);
    }

    /// <summary>
    /// Finds the methods next to the implementation that get the slot's signature from type arguments, as `M(T)` and `M(int)` both do in a `B&lt;int&gt;`.
    /// Which of them the compiler and the runtime choose is not specified, and depends on their order.
    /// </summary>
    static IEnumerable<IMethodSymbol> MethodsWithSameSignature(IMethodSymbol slot, ISymbol? implementation, INamedTypeSymbol type, Compilation compilation)
        => implementation?.ContainingType.GetMembers(slot.Name).OfType<IMethodSymbol>()
            .Where(method => IsVirtualForTheRuntime(method, type) && method.Arity == slot.Arity && HaveSameParameterTypes(method, slot, compilation))
            ?? [];

    /// <summary>The types of type parameters of the methods themselves are not compared, which can only find too many.</summary>
    static bool HaveSameParameterTypes(IMethodSymbol first, IMethodSymbol second, Compilation compilation)
        => first.Parameters.Length == second.Parameters.Length
            && first.Parameters.Zip(second.Parameters).All(pair => pair.First.RefKind == pair.Second.RefKind
                && (first.Arity > 0 || compilation.ClassifyCommonConversion(pair.First.Type, pair.Second.Type).IsIdentity));

    /// <summary>The types of the parameters are not compared, which can only find too many.</summary>
    static IEnumerable<IMethodSymbol> MethodsWithSameByReferenceParameters(IMethodSymbol slotMethod, INamedTypeSymbol type)
    {
        for (var container = type; container is not null; container = container.BaseType)
        {
            foreach (var method in container.GetMembers(slotMethod.Name).OfType<IMethodSymbol>())
            {
                if (IsVirtualForTheRuntime(method, type) && method.Arity == slotMethod.Arity && HaveSameByReferenceParameters(method, slotMethod))
                {
                    yield return method;
                }
            }
        }
    }

    /// <summary>The compiler makes a method that implements an interface member virtual, and sealed, when the code does not.</summary>
    static bool IsVirtualForTheRuntime(IMethodSymbol method, INamedTypeSymbol type)
        => !method.IsStatic
            && (method.IsVirtual || method.IsAbstract || method.IsOverride
                || type.AllInterfaces.SelectMany(@interface => @interface.GetMembers()).Any(slot => SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(slot), method)));

    static bool HaveSameByReferenceParameters(IMethodSymbol first, IMethodSymbol second)
        => first.Parameters.Select(parameter => parameter.RefKind != RefKind.None).SequenceEqual(second.Parameters.Select(parameter => parameter.RefKind != RefKind.None));

    static IEnumerable<IParameterSymbol> PositionalParameters(INamedTypeSymbol type)
        => type.IsRecord
            ? type.InstanceConstructors.Where(constructor => constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax() is RecordDeclarationSyntax)).SelectMany(constructor => constructor.Parameters)
            : [];

    /// <summary>The member that the compiler finds by the parameter's name, or else declares. `Deconstruct` reads it.</summary>
    static ISymbol? FindPositionalMember(INamedTypeSymbol record, IParameterSymbol parameter)
    {
        for (var type = record; type is not null; type = type.BaseType)
        {
            if (type.GetMembers(parameter.Name).FirstOrDefault(member => member is IPropertySymbol or IFieldSymbol) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    static bool IsMemberWithSlot(ISymbol member) => member is IMethodSymbol { AssociatedSymbol: null } or IPropertySymbol or IEventSymbol;

    static ISymbol? OverriddenBy(ISymbol member) => member switch
    {
        IMethodSymbol method => method.OverriddenMethod,
        IPropertySymbol property => property.OverriddenProperty,
        IEventSymbol @event => @event.OverriddenEvent,
        _ => null,
    };

    static RefusalReason Changed(INamedTypeSymbol type, string slot)
        => new(
            RefusalCodes.BindingWouldChange,
            $"In `{type.ToDisplayString()}`, {slot} would be implemented or overridden by a different member, which changes what a call through it runs.",
            type.Locations.FirstOrDefault(location => location.IsInSource) is { } location ? Ranges.FromLocation(location) : null,
            null);
}
