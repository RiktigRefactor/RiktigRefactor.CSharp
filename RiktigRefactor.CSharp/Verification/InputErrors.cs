using System.Globalization;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Refuses to refactor code whose meaning the tool can't know: code that does not compile, or whose packages or generated code are missing.
/// Every refactoring asks this before it does anything else, because what it reads from such code can be wrong in any way:
/// a reference binds to nothing, or to another declaration than in the build, and the checks after the change can't tell the errors it adds.
/// </summary>
public static class InputErrors
{
    /// <summary>
    /// Finds a reason in the projects that a refactoring in <paramref name="documentIds"/> can change, or can read to decide what to change.
    /// The other projects compile none of the files that can change, and nothing that uses them, so what they have wrong makes no difference.
    /// </summary>
    public static async Task<RefactoringResult?> FindRefusalAsync(Solution solution, IReadOnlyList<DocumentId> documentIds, CancellationToken cancellationToken)
    {
        var projects = ConnectedTo(solution, documentIds.Select(document => document.ProjectId));
        if (MissingPackages.FindProblem(projects) is { } missing)
        {
            return RefactoringResult.Refuse(missing);
        }

        if (await MissingGeneratedCode.FindProblemAsync(projects, cancellationToken).ConfigureAwait(false) is { } notGenerated)
        {
            return RefactoringResult.Refuse(notGenerated);
        }

        foreach (var project in projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            if (compilation is not null && CompileErrors.In(compilation, cancellationToken) is [var error, ..])
            {
                return RefactoringResult.Refuse(
                    RefusalCodes.InputHasErrors,
                    $"`{project.Name}` does not compile as the tool loads it, so the meaning of its code can't be known: {error.Id}: {error.GetMessage(CultureInfo.InvariantCulture)}",
                    error.Location.IsInSource ? Ranges.FromLocation(error.Location) : null,
                    "Run `dotnet restore`, and `dotnet build` if the build generates code, and try again. If the build has the error too, fix it first.");
            }
        }

        return null;
    }

    /// <summary>The projects, and every project that is connected to one of them by references in either direction, or by files that both compile; the given ones are first.</summary>
    static List<Project> ConnectedTo(Solution solution, IEnumerable<ProjectId> start)
    {
        var projectsByFile = solution.Projects
            .SelectMany(project => project.Documents.Where(document => document.FilePath is not null).Select(document => (File: document.FilePath!, Project: project.Id)))
            .ToLookup(compiled => compiled.File, compiled => compiled.Project, StringComparer.Ordinal);
        var graph = solution.GetProjectDependencyGraph();
        var found = start.ToHashSet();
        var connected = new List<Project>();
        var remaining = new Queue<ProjectId>(found);
        while (remaining.TryDequeue(out var id))
        {
            var project = solution.GetProject(id)!;
            connected.Add(project);
            var neighbors = graph.GetProjectsThatThisProjectDirectlyDependsOn(id)
                .Concat(graph.GetProjectsThatDirectlyDependOnThisProject(id))
                .Concat(project.Documents.Where(document => document.FilePath is not null).SelectMany(document => projectsByFile[document.FilePath!]));
            foreach (var neighbor in neighbors.Where(found.Add))
            {
                remaining.Enqueue(neighbor);
            }
        }

        return connected;
    }
}
