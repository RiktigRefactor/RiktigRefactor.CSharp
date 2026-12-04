using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds projects that compile other files in another configuration or on another platform.
/// The workspace has the files of one configuration, so code in the others can't be changed or checked.
/// Files that depend on the target framework are no problem, because every target framework is loaded.
/// </summary>
public static class ConditionalSourceFiles
{
    static readonly string[] BuildFilesAbove = ["Directory.Build.props", "Directory.Build.targets"];

    /// <summary>Properties that the same project can be built with different values of, and the function that asks for the operating system.</summary>
    static readonly string[] VaryingProperties = ["Configuration", "Platform", "PlatformTarget", "OS", "RuntimeIdentifier", "IsOSPlatform"];

    static readonly Regex Word = new(@"\w+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    public static RefusalReason? FindProblem(Solution solution)
    {
        foreach (var path in solution.Projects.Select(project => project.FilePath).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).Where(File.Exists))
        {
            var elements = BuildFiles(Path.GetFullPath(path)).SelectMany(file => file.Descendants()).ToList();
            var varying = VaryingNames(elements);
            var conditional = elements.FirstOrDefault(element => ChoosesSourceFiles(element) && TextsThatDecide(element).Any(text => Mentions(text, varying)));
            if (conditional is not null)
            {
                return new RefusalReason(
                    RefusalCodes.ConditionalSourceFile,
                    $"`{Path.GetFileName(path)}` compiles different files in another configuration or on another platform (`{conditional.ToString(SaveOptions.DisableFormatting)}`), and only those of one are loaded.",
                    null,
                    null);
            }
        }

        return null;
    }

    static bool ChoosesSourceFiles(XElement element) => element.Name.LocalName is "Compile" or "EnableDefaultCompileItems" or "EnableDefaultItems" or "DefaultItemExcludes";

    /// <summary>What the element says, and the conditions on it and around it, including those of the other branches of a `Choose`.</summary>
    static IEnumerable<string> TextsThatDecide(XElement element)
        => element.Attributes().Select(attribute => attribute.Value)
            .Append(element.Value)
            .Concat(element.Ancestors().Attributes("Condition").Select(condition => condition.Value))
            .Concat(element.Ancestors().Where(ancestor => ancestor.Name.LocalName == "Choose").Elements().Attributes("Condition").Select(condition => condition.Value));

    /// <summary>The varying properties, and the properties whose values are decided by them.</summary>
    static HashSet<string> VaryingNames(List<XElement> elements)
    {
        var names = VaryingProperties.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var properties = elements.Where(element => element.Parent?.Name.LocalName == "PropertyGroup").ToList();
        while (properties.Where(property => !names.Contains(property.Name.LocalName) && TextsThatDecide(property).Any(text => Mentions(text, names))).ToList() is { Count: > 0 } dependent)
        {
            names.UnionWith(dependent.Select(property => property.Name.LocalName));
        }

        return names;
    }

    static bool Mentions(string text, HashSet<string> properties)
        => text.Contains("$(", StringComparison.Ordinal) && Word.Matches(text).Any(word => properties.Contains(word.Value));

    static IEnumerable<XElement> BuildFiles(string projectPath)
    {
        var pending = new Queue<string>([projectPath]);
        for (var directory = Directory.GetParent(projectPath); directory is not null; directory = directory.Parent)
        {
            foreach (var name in BuildFilesAbove)
            {
                pending.Enqueue(Path.Combine(directory.FullName, name));
            }
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (pending.TryDequeue(out var path))
        {
            if (!seen.Add(path) || Load(path) is not { } root)
            {
                continue;
            }

            yield return root;
            foreach (var imported in root.Descendants().Where(element => element.Name.LocalName == "Import").Attributes("Project"))
            {
                pending.Enqueue(ImportedPath(path, imported.Value));
            }
        }
    }

    static string ImportedPath(string importingFile, string imported)
    {
        var directory = Path.GetDirectoryName(importingFile)!;
        var expanded = imported.Replace("$(MSBuildThisFileDirectory)", directory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            .Replace("$(MSBuildProjectDirectory)", directory, StringComparison.OrdinalIgnoreCase)
            .Replace('\\', Path.DirectorySeparatorChar);
        return Path.GetFullPath(Path.Combine(directory, expanded));
    }

    static XElement? Load(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return XDocument.Load(path).Root;
        }
        catch (XmlException)
        {
            return null;
        }
    }
}
