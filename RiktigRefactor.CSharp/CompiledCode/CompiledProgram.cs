using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>The assemblies of a solution, as far as they compile.</summary>
public class CompiledProgram
{
    readonly Dictionary<ProjectId, CompiledProject?> _projects = [];

    CompiledProgram()
    {
    }

    /// <summary>The projects that compile, and whose project references do.</summary>
    public IEnumerable<CompiledProject> Projects => this._projects.Values.OfType<CompiledProject>();

    public static async Task<CompiledProgram> CreateAsync(Solution solution, OperationDescriber describer, CancellationToken cancellationToken)
    {
        var program = new CompiledProgram();
        foreach (var id in solution.GetProjectDependencyGraph().GetTopologicallySortedProjects(cancellationToken))
        {
            var project = solution.GetProject(id)!;
            var references = project.ProjectReferences.Select(reference => program._projects.GetValueOrDefault(reference.ProjectId)).ToList();
            var compilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            program._projects[id] = !references.Contains(null) && EmittedAssembly.For(compilation, cancellationToken).Image is { } image
                ? new CompiledProject(id, compilation, image, references.OfType<CompiledProject>(), describer)
                : null;
        }

        return program;
    }
}
