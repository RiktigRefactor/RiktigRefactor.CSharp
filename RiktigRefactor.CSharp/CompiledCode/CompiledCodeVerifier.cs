using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>
/// Checks that the compiler writes the same code for every method after a change that only renames or moves declarations.
/// This finds every choice that the compiler makes without a name in the source, also those that its analysis API doesn't tell.
/// </summary>
public static class CompiledCodeVerifier
{
    /// <param name="map">Where an original declaration is now, by its start; null if it is gone.</param>
    public static async Task<RefusalReason?> FindChangeAsync(
        Solution oldSolution,
        Solution newSolution,
        Func<DocumentId, int, (DocumentId Document, int Start)?> map,
        CancellationToken cancellationToken)
    {
        var before = await CompiledProgram.CreateAsync(oldSolution, new OperationDescriber(oldSolution, map), cancellationToken).ConfigureAwait(false);
        var after = await CompiledProgram.CreateAsync(newSolution, new OperationDescriber(newSolution, (document, start) => (document, start)), cancellationToken).ConfigureAwait(false);
        foreach (var oldProject in before.Projects)
        {
            var newProject = after.Projects.FirstOrDefault(project => project.Id == oldProject.Id);
            if (newProject is null)
            {
                // It no longer compiles, which `CompileErrors` reports.
                continue;
            }

            var newCode = Describe(newProject);
            foreach (var (key, (name, code)) in Describe(oldProject))
            {
                if (!newCode.TryGetValue(key, out var found) || found.Code != code)
                {
                    return new RefusalReason(RefusalCodes.BindingWouldChange, $"The compiler would write other code for `{name}`, because it would choose another member there.", null, null);
                }
            }
        }

        return null;
    }

    static Dictionary<string, (string Name, string Code)> Describe(CompiledProject project)
    {
        var described = new Dictionary<string, (string Name, string Code)>(StringComparer.Ordinal);
        foreach (var method in project.DeclaredMethods())
        {
            var name = project.DisplayName(method);
            if (project.IsStaticConstructor(method))
            {
                foreach (var (key, code) in MethodDescriber.DescribeStaticConstructor(project, method))
                {
                    described[key] = (name, code);
                }
            }
            else
            {
                var key = project.Describe(method, null);
                var before = described.TryGetValue(key, out var sameKey) ? sameKey.Code + "\n" : string.Empty;
                described[key] = (name, before + MethodDescriber.Describe(project, method));
            }
        }

        return described;
    }
}
