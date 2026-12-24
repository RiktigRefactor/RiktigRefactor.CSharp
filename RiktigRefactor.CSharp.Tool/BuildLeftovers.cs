using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>
/// Removes the `obj` and `bin` directories that loading a workspace makes.
/// Loading runs the part of the build that finds out what the compiler gets, and that part writes files, such as the assembly's attributes.
/// Directories that were there before stay, and so does what loading adds under an `obj` that holds restored packages, as the next build writes it too.
/// </summary>
public static class BuildLeftovers
{
    /// <param name="start">When loading started. Nothing older is removed.</param>
    /// <returns>The solution with the text of the removed files in memory.</returns>
    public static async Task<Solution> RemoveAsync(Solution solution, DateTime start, CancellationToken cancellationToken)
    {
        var directories = solution.Projects.SelectMany(project => NewDirectoriesOf(project, start)).Distinct(StringComparer.Ordinal).ToList();
        foreach (var project in solution.Projects)
        {
            foreach (var document in project.Documents.Concat(project.AdditionalDocuments).Concat(project.AnalyzerConfigDocuments))
            {
                if (document.FilePath is { } path && directories.Any(directory => RealPath.IsInside(directory, path)))
                {
                    solution = WithTextInMemory(solution, document, await document.GetTextAsync(cancellationToken).ConfigureAwait(false));
                }
            }
        }

        foreach (var directory in directories)
        {
            Remove(new DirectoryInfo(directory), start);
        }

        return solution;
    }

    static IEnumerable<string> NewDirectoriesOf(Project project, DateTime start)
    {
        if (project.FilePath is null)
        {
            return [];
        }

        var files = new[] { project.OutputFilePath, project.CompilationOutputInfo.AssemblyPath }.OfType<string>();
        return files.Select(file => FindTopNewDirectory(file, project.FilePath, start)).OfType<string>();
    }

    /// <summary>The highest new directory above the file, but none that holds the project, or that is in a directory with restored packages.</summary>
    static string? FindTopNewDirectory(string file, string projectFile, DateTime start)
    {
        string? top = null;
        for (var directory = Directory.GetParent(Path.GetFullPath(file)); directory is not null && !RealPath.IsInside(directory.FullName, projectFile); directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "project.assets.json")))
            {
                return null;
            }

            if (!directory.Exists)
            {
                continue;
            }

            if (directory.CreationTimeUtc < start)
            {
                break;
            }

            top = directory.FullName;
        }

        return top;
    }

    /// <summary>Removes only what is new, and a directory only when nothing is left in it.</summary>
    static void Remove(DirectoryInfo directory, DateTime start)
    {
        try
        {
            foreach (var file in directory.EnumerateFiles().Where(file => file.CreationTimeUtc >= start))
            {
                file.Delete();
            }

            foreach (var child in directory.EnumerateDirectories().Where(child => child.LinkTarget is null))
            {
                Remove(child, start);
            }

            if (!directory.EnumerateFileSystemInfos().Any())
            {
                directory.Delete();
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Another process, such as a build, uses the directory now, so it is not only a leftover any more.
        }
    }

    static Solution WithTextInMemory(Solution solution, TextDocument document, SourceText text) => document switch
    {
        Document => solution.WithDocumentText(document.Id, text, PreservationMode.PreserveIdentity),
        AnalyzerConfigDocument => solution.WithAnalyzerConfigDocumentText(document.Id, text, PreservationMode.PreserveIdentity),
        _ => solution.WithAdditionalDocumentText(document.Id, text, PreservationMode.PreserveIdentity),
    };
}
