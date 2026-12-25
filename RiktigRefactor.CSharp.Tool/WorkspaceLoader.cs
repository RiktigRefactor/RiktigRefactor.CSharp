using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace RiktigRefactor.CSharp.Tool;

public static class WorkspaceLoader
{
    /// <summary>Loads a solution or project, throwing <see cref="WorkspaceLoadException"/> if anything fails to load.</summary>
    public static async Task<Solution> LoadAsync(string path, CancellationToken cancellationToken)
    {
        var start = DateTime.UtcNow;
        var failures = new List<string>();
        using var workspace = MSBuildWorkspace.Create();
        workspace.RegisterWorkspaceFailedHandler(args =>
        {
            if (args.Diagnostic.Kind == WorkspaceDiagnosticKind.Failure)
            {
                failures.Add(args.Diagnostic.Message);
            }
        });

        Solution solution;
        try
        {
            solution = await OpenAsync(workspace, path, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (MissingSdk.FindExplanation(exception.Message) is { } explanation)
        {
            throw new WorkspaceLoadException($"The .NET SDK to load `{path}` is not installed. {explanation}");
        }

        try
        {
            await CheckAsync(path, solution, failures, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            solution = await BuildLeftovers.RemoveAsync(solution, start, cancellationToken).ConfigureAwait(false);
        }

        return SharedFiles.WithOnePathEach(solution, Path.GetDirectoryName(path)!);
    }

    static async Task<Solution> OpenAsync(MSBuildWorkspace workspace, string path, CancellationToken cancellationToken)
        => Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".sln" or ".slnx" or ".slnf" => await workspace.OpenSolutionAsync(path, cancellationToken: cancellationToken).ConfigureAwait(false),
            ".csproj" => (await workspace.OpenProjectAsync(path, cancellationToken: cancellationToken).ConfigureAwait(false)).Solution,
            _ => throw new WorkspaceLoadException($"Unsupported workspace `{path}`. Use a .sln, .slnx or .csproj."),
        };

    static async Task CheckAsync(string path, Solution solution, List<string> failures, CancellationToken cancellationToken)
    {
        if (solution.Projects.FirstOrDefault(project => project.Language != LanguageNames.CSharp) is { } other)
        {
            throw new WorkspaceLoadException($"`{path}` has the {other.Language} project `{other.Name}`, which the tool can't change or check.");
        }

        if (solution.Projects.SelectMany(project => project.Documents).FirstOrDefault(document => document.FilePath is { } file && !File.Exists(file)) is { } missing)
        {
            throw new WorkspaceLoadException($"`{missing.Project.Name}` compiles `{missing.FilePath}`, which does not exist. If the build writes it, build the project first.");
        }

        // Roslyn reads a file when its text is first needed, and gives a file that can't be read empty text, so each one is read here first.
        foreach (var document in solution.Projects.SelectMany(project => project.Documents.Concat(project.AdditionalDocuments).Concat(project.AnalyzerConfigDocuments)))
        {
            if (document.FilePath is { } file && File.Exists(file))
            {
                await using var readable = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            }

            await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        }

        if (failures.Count > 0 && await BuildWarnings.WithoutWarningsAsync(failures, solution, cancellationToken).ConfigureAwait(false) is { Count: > 0 } errors)
        {
            throw new WorkspaceLoadException($"Failed to load `{path}`:\n{string.Join("\n", errors.Distinct())}");
        }
    }
}
