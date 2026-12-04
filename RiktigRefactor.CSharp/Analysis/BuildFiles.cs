using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Reads the build files of a project: the project file, its user file, the `Directory.Build` files above it, and what they import.
/// Files of the SDK and of packages are not read.
/// </summary>
public static class BuildFiles
{
    static readonly string[] NamesAbove = ["Directory.Build.props", "Directory.Build.targets"];

    /// <returns>All elements of the files. The contents of an imported file are inside its `Import` element, so the conditions around an element are those of its ancestors.</returns>
    public static List<XElement> Elements(string? projectPath)
    {
        if (projectPath is null || !File.Exists(projectPath))
        {
            return [];
        }

        var fullPath = Path.GetFullPath(projectPath);
        var paths = new List<string> { fullPath, fullPath + ".user" };
        for (var directory = Directory.GetParent(fullPath); directory is not null; directory = directory.Parent)
        {
            paths.AddRange(NamesAbove.Select(name => Path.Combine(directory.FullName, name)));
        }

        return [.. paths.Select(path => Load(path, Path.GetDirectoryName(fullPath)!, [])).OfType<XElement>().SelectMany(root => root.Descendants())];
    }

    /// <summary>Whether an element that can make the build write files names this file. Elements that only say what to compile or to show don't count.</summary>
    public static bool MayWrite(List<XElement> elements, string fileName)
    {
        var name = new Regex($@"(?<![\w.-]){Regex.Escape(fileName)}(?![\w.-])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        return elements.Where(element => !OnlyReadsFiles(element))
            .SelectMany(element => element.Attributes().Select(attribute => attribute.Value).Concat(element.Nodes().OfType<XText>().Select(text => text.Value)))
            .Any(name.IsMatch);
    }

    static bool OnlyReadsFiles(XElement element)
        => element.Name.LocalName == "DependentUpon"
            || (element.Name.LocalName is "Compile" or "None" or "Content" or "EmbeddedResource" or "AdditionalFiles"
                && !element.Ancestors().Any(ancestor => ancestor.Name.LocalName == "Target"));

    static XElement? Load(string path, string projectDirectory, string[] importedBy)
    {
        if (!File.Exists(path) || importedBy.Contains(path, StringComparer.OrdinalIgnoreCase))
        {
            return null;
        }

        try
        {
            var root = XDocument.Load(path).Root!;
            foreach (var import in root.Descendants().Where(element => element.Name.LocalName == "Import").ToList())
            {
                if (import.Attribute("Project") is { } imported)
                {
                    import.Add(Load(ImportedPath(path, projectDirectory, imported.Value), projectDirectory, [.. importedBy, path]));
                }
            }

            return root;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    static string ImportedPath(string importingFile, string projectDirectory, string imported)
    {
        var directory = Path.GetDirectoryName(importingFile)!;
        var expanded = imported.Replace("$(MSBuildThisFileDirectory)", directory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            .Replace("$(MSBuildProjectDirectory)", projectDirectory, StringComparison.OrdinalIgnoreCase)
            .Replace('\\', Path.DirectorySeparatorChar);
        return Path.GetFullPath(Path.Combine(directory, expanded));
    }
}
