using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds what a restore writes next to the project's other intermediate files, and what else MSBuild imports from there.</summary>
public static class RestoreOutput
{
    const string AssetsFile = "project.assets.json";

    /// <summary>Properties that give it another place than `obj`.</summary>
    static readonly string[] PropertiesThatMoveIt = ["BaseIntermediateOutputPath", "MSBuildProjectExtensionsPath", "UseArtifactsOutput", "ArtifactsPath"];

    public static bool IsMovedBy(XElement element) => BuildFiles.IsNamed(element, PropertiesThatMoveIt);

    public static string? FindAssetsFile(Project project) => Directories(project).Select(directory => Path.Combine(directory, AssetsFile)).FirstOrDefault(File.Exists);

    /// <summary>The files that MSBuild imports because of their place and name, without those of NuGet, which import only files of packages.</summary>
    public static IEnumerable<string> FindImportedFiles(Project project)
    {
        var projectFile = Path.GetFileName(project.FilePath!);
        string[] writtenByNuGet = [projectFile + ".nuget.g.props", projectFile + ".nuget.g.targets"];
        return Directories(project).Distinct(StringComparer.Ordinal).Where(Directory.Exists)
            .SelectMany(directory => Directory.EnumerateFiles(directory, projectFile + ".*.props").Concat(Directory.EnumerateFiles(directory, projectFile + ".*.targets")))
            .Where(path => !writtenByNuGet.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>Where it can be: in `obj`, or, where a property gives the intermediate files another place, above the source files that the build writes there.</summary>
    static List<string> Directories(Project project)
    {
        const int LevelsBelowAssetsFile = 4;
        var projectDirectory = Path.GetDirectoryName(Path.GetFullPath(project.FilePath!))!;
        var directories = new List<string> { Path.Combine(projectDirectory, "obj") };
        foreach (var file in project.Documents.Select(document => document.FilePath).OfType<string>().Where(file => file.EndsWith(".AssemblyInfo.cs", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".AssemblyAttributes.cs", StringComparison.OrdinalIgnoreCase)))
        {
            var directory = new FileInfo(file).Directory;
            for (var level = 0; level < LevelsBelowAssetsFile && directory is not null; level++, directory = directory.Parent)
            {
                directories.Add(directory.FullName);
            }
        }

        return directories;
    }
}
