using System.Text.Json;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds projects whose packages are not restored.
/// Such a project is loaded without its packages and without a word about it, and it may even compile:
/// a call that the build binds to a package can bind to other code, and a package can bring source files and generators.
/// </summary>
public static class MissingPackages
{
    /// <summary>What a restore writes next to the project's other intermediate files.</summary>
    const string AssetsFile = "project.assets.json";

    const string CentralVersions = "ManagePackageVersionsCentrally";

    /// <summary>Properties that give the assets file another place than `obj`.</summary>
    static readonly string[] PropertiesThatMoveIt = ["BaseIntermediateOutputPath", "MSBuildProjectExtensionsPath", "UseArtifactsOutput", "ArtifactsPath"];

    public static RefusalReason? FindProblem(IEnumerable<Project> projects)
    {
        foreach (var project in projects.Where(project => project.FilePath is not null).DistinctBy(project => project.FilePath, StringComparer.Ordinal))
        {
            var elements = BuildFiles.Elements(project.FilePath);
            var references = References(elements);
            if (references.Count == 0)
            {
                continue;
            }

            if (FindAssetsFile(project) is not { } assetsFile)
            {
                // Where a property says it is somewhere else and it is not found, only the errors of the compiler tell.
                if (elements.Any(element => PropertiesThatMoveIt.Contains(element.Name.LocalName, StringComparer.OrdinalIgnoreCase)))
                {
                    continue;
                }

                return Refuse($"The packages of `{Path.GetFileName(project.FilePath)}` are not restored, so the tool can't see their code, and the meaning of the code that uses them can't be known.");
            }

            var restored = RestoredPackages(assetsFile);
            var missing = references.Where(reference => IsUnconditional(reference) && (IsOrdinary(reference) || AreGlobalPackagesCertain(elements)))
                .SelectMany(reference => Names(reference.Attribute("Include")!.Value).Except(Removed(elements, reference.Name.LocalName), StringComparer.OrdinalIgnoreCase))
                .FirstOrDefault(name => !restored.Contains(name) && !name.Contains("$(", StringComparison.Ordinal) && !name.Contains("@(", StringComparison.Ordinal));
            if (missing is not null)
            {
                return Refuse($"The package `{missing}` of `{Path.GetFileName(project.FilePath)}` was not there yet when its packages were last restored, so the tool can't see its code.");
            }
        }

        return null;
    }

    /// <summary>The packages that the project may use. NuGet adds each `GlobalPackageReference` of any build file to them, but only with central package versions.</summary>
    static List<XElement> References(List<XElement> elements)
    {
        var mayHaveGlobalPackages = ValuesOf(elements, CentralVersions).Any(value => !value.Trim().Equals("false", StringComparison.OrdinalIgnoreCase));
        return [.. elements.Where(element => (IsOrdinary(element) || (mayHaveGlobalPackages && BuildFiles.IsNamed(element, "GlobalPackageReference"))) && element.Attribute("Include") is not null)];
    }

    static bool IsOrdinary(XElement reference) => BuildFiles.IsNamed(reference, "PackageReference");

    static bool AreGlobalPackagesCertain(List<XElement> elements)
        => elements.Where(element => BuildFiles.IsNamed(element, CentralVersions)).All(element => IsUnconditional(element) && element.Value.Trim().Equals("true", StringComparison.OrdinalIgnoreCase))
            && !ValuesOf(elements, "RestoreEnableGlobalPackageReference").Any();

    static IEnumerable<string> ValuesOf(List<XElement> elements, string property) => elements.Where(element => BuildFiles.IsNamed(element, property)).Select(element => element.Value);

    /// <summary>Removing a package from the ordinary references doesn't remove it from the global ones, which NuGet adds later.</summary>
    static IEnumerable<string> Removed(List<XElement> elements, string itemType)
        => elements.Where(element => BuildFiles.IsNamed(element, itemType)).Select(element => element.Attribute("Remove")?.Value).OfType<string>().SelectMany(Names);

    static RefusalReason Refuse(string message) => new(RefusalCodes.InputHasErrors, message, null, "Run `dotnet restore`, and try again.");

    static IEnumerable<string> Names(string items) => items.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>A target's items are not there when packages are restored, and a condition can leave an item out.</summary>
    static bool IsUnconditional(XElement reference)
        => reference.AncestorsAndSelf().All(element => element.Attribute("Condition") is null && element.Name.LocalName is not ("Target" or "Otherwise"));

    /// <summary>The file is in `obj`, or, where a property gives the intermediate files another place, above the source files that the build writes there.</summary>
    static string? FindAssetsFile(Project project)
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

        return directories.Select(directory => Path.Combine(directory, AssetsFile)).FirstOrDefault(File.Exists);
    }

    /// <summary>The names of the packages that the project itself asked for, for any target framework, when it was last restored.</summary>
    static HashSet<string> RestoredPackages(string assetsFile)
    {
        using var assets = JsonDocument.Parse(File.ReadAllText(assetsFile));
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (assets.RootElement.TryGetProperty("project", out var project) && project.TryGetProperty("frameworks", out var frameworks))
        {
            foreach (var framework in frameworks.EnumerateObject())
            {
                if (framework.Value.TryGetProperty("dependencies", out var dependencies))
                {
                    names.UnionWith(dependencies.EnumerateObject().Select(dependency => dependency.Name));
                }
            }
        }

        return names;
    }
}
