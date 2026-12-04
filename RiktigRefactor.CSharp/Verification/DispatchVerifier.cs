using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks the relationships that no reference names: which member fills each interface slot of each type, which member each member overrides, and which method is the entry point.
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

            var newTypes = new Dictionary<string, INamedTypeSymbol>(StringComparer.Ordinal);
            foreach (var type in MethodTargets.AllTypes(newCompilation.Assembly.GlobalNamespace))
            {
                newTypes[after.Describe(type)] = type;
            }

            foreach (var oldType in MethodTargets.AllTypes(oldCompilation.Assembly.GlobalNamespace))
            {
                if (!newTypes.TryGetValue(before.Describe(oldType), out var newType))
                {
                    return Changed(oldType, "a member");
                }

                var newRelationships = Relationships(newType, after).ToDictionary(relationship => relationship.Key, relationship => relationship.Value, StringComparer.Ordinal);
                var oldRelationships = Relationships(oldType, before).ToList();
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

    static IEnumerable<(string Key, string Value, string Slot)> Relationships(INamedTypeSymbol type, OperationDescriber describer)
    {
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct)
        {
            foreach (var slot in type.AllInterfaces.SelectMany(@interface => @interface.GetMembers()).Where(IsMemberWithSlot))
            {
                yield return ($"slot {describer.Describe(slot.ContainingType)} {describer.Describe(slot)}", describer.Describe(type.FindImplementationForInterfaceMember(slot)), slot.ToDisplayString());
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
