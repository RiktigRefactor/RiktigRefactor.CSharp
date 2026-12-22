using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks that every <c>[DllImport]</c> method and accessor still calls the same native function.
/// Without an <c>EntryPoint</c> it calls the one with its own name, which for an accessor is such as <c>get_nprocs</c>.
/// </summary>
public static class NativeEntryPoints
{
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var project in oldSolution.Projects)
        {
            var oldCompilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            var newCompilation = (await newSolution.GetProject(project.Id)!.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            var newNames = Imports(newCompilation).Select(import => import.EntryPoint).ToList();
            foreach (var (method, entryPoint) in Imports(oldCompilation))
            {
                if (!newNames.Remove(entryPoint))
                {
                    return new RefusalReason(
                        RefusalCodes.NotRenameable,
                        $"`{method.ToDisplayString()}` calls the native function `{entryPoint}`, which the runtime finds by the name that would change.",
                        Ranges.FromLocation(method.Locations[0]),
                        "Write the `EntryPoint` in the `[DllImport]` first.");
                }
            }
        }

        return null;
    }

    static IEnumerable<(IMethodSymbol Method, string EntryPoint)> Imports(Compilation compilation)
        => from type in MethodTargets.AllTypes(compilation.Assembly.GlobalNamespace)
           from method in type.GetMembers().OfType<IMethodSymbol>()
           from part in new[] { method, method.PartialImplementationPart }.OfType<IMethodSymbol>()
           let import = part.GetDllImportData()
           where import is not null
           select (part, import.EntryPointName ?? part.MetadataName);
}
