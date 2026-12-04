using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

public static class UnsafeAccessors
{
    const string UnsafeAccessorAttribute = "System.Runtime.CompilerServices.UnsafeAccessorAttribute";

    /// <summary>Refuses when an <c>[UnsafeAccessor]</c> method finds a member with the old or new name, which the runtime does by the attribute's string, or by the method's own name.</summary>
    public static async Task<RefusalReason?> FindAsync(Solution solution, string oldName, string newName, CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var method in MethodTargets.AllTypes(compilation!.Assembly.GlobalNamespace).SelectMany(type => type.GetMembers()).OfType<IMethodSymbol>())
            {
                var accessor = method.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass?.ToDisplayString() == UnsafeAccessorAttribute);
                var writtenName = accessor?.NamedArguments.FirstOrDefault(argument => argument.Key == "Name").Value.Value as string;
                if (accessor is not null && (writtenName ?? method.Name) is { } name && (name == oldName || name == newName))
                {
                    return new RefusalReason(
                        RefusalCodes.StringNamesSymbol,
                        $"The [UnsafeAccessor] method `{method.Name}` finds a member named `{name}` at run time, which the change would not update.",
                        Ranges.FromLocation(method.Locations[0]),
                        null);
                }
            }
        }

        return null;
    }
}
