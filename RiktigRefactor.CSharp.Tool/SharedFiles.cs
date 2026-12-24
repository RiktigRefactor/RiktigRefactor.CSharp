using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>
/// Gives a file one path in every project that compiles it.
/// Projects can share a file through a symbolic link to it or to a directory around it, and then each knows it by another path.
/// With one path, the documents count as linked, as those of a `Compile` item with a `Link` do, so a change is checked for each project and written once.
/// </summary>
public static class SharedFiles
{
    /// <param name="workspaceRoot">The directory of the workspace. It may be reached through a link itself, which the paths keep.</param>
    public static Solution WithOnePathEach(Solution solution, string workspaceRoot)
    {
        var realRoot = RealPath.Of(workspaceRoot);
        var realDirectories = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            if (document.FilePath is { } path && PathInWorkspace(path, workspaceRoot, realRoot, realDirectories) is { } onePath && onePath != path)
            {
                solution = solution.WithDocumentFilePath(document.Id, onePath);
            }
        }

        return solution;
    }

    /// <returns>Null if the file is not in the workspace; no such file is changed.</returns>
    static string? PathInWorkspace(string path, string workspaceRoot, string realRoot, Dictionary<string, string> realDirectories)
    {
        // Most files are in few directories, and following the links of each directory once is much less work.
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        if (!realDirectories.TryGetValue(directory, out var realDirectory))
        {
            realDirectory = RealPath.Of(directory);
            realDirectories[directory] = realDirectory;
        }

        var inRealDirectory = Path.Combine(realDirectory, Path.GetFileName(path));
        var realPath = new FileInfo(inRealDirectory).LinkTarget is null ? inRealDirectory : RealPath.Of(inRealDirectory);
        return RealPath.IsInside(realRoot, realPath) ? Path.Combine(workspaceRoot, Path.GetRelativePath(realRoot, realPath)) : null;
    }
}
