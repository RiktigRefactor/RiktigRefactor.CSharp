using Microsoft.VisualStudio.SolutionPersistence.Model;
using Microsoft.VisualStudio.SolutionPersistence.Serializer;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The workspace of a command that is given none.</summary>
public static class DefaultWorkspace
{
    /// <summary>
    /// The only solution of the directory.
    /// Without one, it is the only solution of a directory around it, up to the root of the repository, that has the only project of the directory, because the other projects of the solution can use the code;
    /// and without that, the project.
    /// </summary>
    /// <returns>The file, and whether it is a solution of another directory, which the caller may not expect.</returns>
    /// <exception cref="ArgumentException">There is none, or there are several.</exception>
    public static async Task<(string Path, bool IsElsewhere)> FindAsync(string directory, CancellationToken cancellationToken)
    {
        if (OnlyOne(directory, SolutionsIn(directory)) is { } solution)
        {
            return (solution, false);
        }

        // A filter leaves out projects of its solution, so it is only right for a caller who asks for it.
        if (FilesWith(directory, ".slnf") is [var filter, ..])
        {
            throw new ArgumentException($"`{directory}` has the solution filter `{Path.GetFileName(filter)}`, which is only a part of a solution. Give the workspace to load with `--workspace`.");
        }

        var project = OnlyOne(directory, FilesWith(directory, ".csproj")) ?? throw new ArgumentException($"`{directory}` has no .sln, .slnx or .csproj. Give the one to load with `--workspace`.");
        var around = new List<string>();
        foreach (var candidate in DirectoriesAround(directory).SelectMany(SolutionsIn))
        {
            if (await HasProjectAsync(candidate, project, cancellationToken).ConfigureAwait(false))
            {
                around.Add(candidate);
            }
        }

        return around.Count switch
        {
            0 => (project, false),
            1 => (around[0], true),
            _ => throw new ArgumentException($"Several solutions have `{Path.GetFileName(project)}`: {string.Join(", ", around.Select(file => $"`{file}`"))}. Give the one to load with `--workspace`."),
        };
    }

    static string? OnlyOne(string directory, List<string> candidates)
        => candidates.Count <= 1
            ? candidates.SingleOrDefault()
            : throw new ArgumentException($"`{directory}` has several workspaces: {string.Join(", ", candidates.Select(Path.GetFileName))}. Give the one to load with `--workspace`.");

    /// <summary>The directories that hold the directory, up to the root of its repository; none when it is in no repository.</summary>
    static IReadOnlyList<string> DirectoriesAround(string directory)
    {
        var around = new List<string>();
        for (var current = new DirectoryInfo(directory); current is not null; current = current.Parent)
        {
            around.Add(current.FullName);
            var git = Path.Combine(current.FullName, ".git");
            if (Directory.Exists(git) || File.Exists(git))
            {
                return around[1..];
            }
        }

        return [];
    }

    static async Task<bool> HasProjectAsync(string solution, string project, CancellationToken cancellationToken)
    {
        try
        {
            var serializer = SolutionSerializers.GetSerializerByMoniker(solution) ?? throw new ArgumentException($"`{solution}` can't be read.");
            var model = await serializer.OpenAsync(solution, cancellationToken).ConfigureAwait(false);
            var realProject = RealPath.Of(project);
            return model.SolutionProjects.Any(candidate => RealPath.Of(Path.Combine(Path.GetDirectoryName(solution)!, candidate.FilePath.Replace('\\', Path.DirectorySeparatorChar))) == realProject);
        }
        catch (SolutionException exception)
        {
            throw new ArgumentException($"`{solution}` might have `{Path.GetFileName(project)}`, but can't be read: {exception.Message} Give the workspace to load with `--workspace`.", exception);
        }
    }

    static List<string> SolutionsIn(string directory) => FilesWith(directory, ".sln", ".slnx");

    // A pattern such as `*.sln` can find `App.slnx` too on Windows.
    static List<string> FilesWith(string directory, params string[] extensions)
        => [.. Directory.EnumerateFiles(directory).Where(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase)).Order(StringComparer.Ordinal)];
}
