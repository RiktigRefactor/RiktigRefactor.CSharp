using System.Text.RegularExpressions;
using System.Xml.Linq;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Finds where the build says that embedded resources are, when that is not where their files are; it names them after that place.
/// That is the `TargetPath` or `Link` of the item, or, for a file outside the project's directory, the `Link` that the SDK gives it, in <c>Microsoft.NET.Sdk.DefaultItems.targets</c>: `%(LinkBase)/%(RecursiveDir)%(Filename)%(Extension)`.
/// </summary>
public static class ResourceLinks
{
    static readonly Regex Reference = new(@"[$@%]\(", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    static readonly Regex MetadataOfFile = new(@"%\(\s*(EmbeddedResource\.)?(?<name>RecursiveDir|Filename|Extension)\s*\)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <returns>Paths relative to the project's directory, and whether each is complete: it ends before the first property, item or metadata whose value is not known.</returns>
    public static IEnumerable<(string Path, bool IsComplete)> Places(List<XElement> elements, string projectDirectory)
        => elements.Where(element => BuildFiles.IsNamed(element, "EmbeddedResource")).SelectMany(resource => Places(resource, projectDirectory)).Select(UpToUnknown);

    static IEnumerable<string> Places(XElement resource, string projectDirectory)
    {
        var links = BuildFiles.Metadata(resource, "TargetPath").Concat(BuildFiles.Metadata(resource, "Link")).Where(link => !string.IsNullOrWhiteSpace(link)).ToList();
        var files = new[] { resource.Attribute("Include"), resource.Attribute("Update") }.OfType<XAttribute>()
            .SelectMany(include => include.Value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .SelectMany(include => Files(include.Replace('\\', '/'), projectDirectory)).ToList();
        if (links.Count > 0)
        {
            return links.SelectMany(link => MetadataOfFile.IsMatch(link) && files.Count > 0 ? files.Select(file => Expand(link, file)) : [link]);
        }

        var linkBase = BuildFiles.Metadata(resource, "LinkBase").FirstOrDefault(string.Empty);
        return files.Where(file => file.IsOutsideProject).Select(file => Path.Combine(linkBase, file.RecursiveDirectory, file.Name));
    }

    static string Expand(string link, ResourceFile file)
        => MetadataOfFile.Replace(link, match => match.Groups["name"].Value.ToUpperInvariant() switch
        {
            "RECURSIVEDIR" => file.RecursiveDirectory,
            "FILENAME" => Path.GetFileNameWithoutExtension(file.Name),
            _ => Path.GetExtension(file.Name),
        });

    /// <summary>The files that the item includes. Of one in a directory that a property names, only the name is known, and nothing of a pattern in one or of another item.</summary>
    static IEnumerable<ResourceFile> Files(string include, string projectDirectory)
    {
        if (Reference.IsMatch(include))
        {
            var name = include[(include.LastIndexOfAny(['/', ')']) + 1)..];
            return name.Length == 0 || name.IndexOfAny(['*', '?']) >= 0 ? [] : [new ResourceFile(name, string.Empty, IsOutsideProject: true)];
        }

        var wildcard = include.IndexOfAny(['*', '?']);
        if (wildcard < 0)
        {
            return [new ResourceFile(Path.GetFileName(include), string.Empty, IsOutside(Path.GetFullPath(Path.Combine(projectDirectory, include)), projectDirectory))];
        }

        var startOfPattern = include.LastIndexOf('/', wildcard) + 1;
        var directory = Path.GetFullPath(Path.Combine(projectDirectory, include[..startOfPattern]));
        var pattern = ResourceNames.MatchingFiles(include[startOfPattern..]);
        return !Directory.Exists(directory)
            ? []
            : Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
                .Where(file => pattern.IsMatch(Path.GetRelativePath(directory, file).Replace('\\', '/')))
                .Select(file => new ResourceFile(Path.GetFileName(file), Path.GetRelativePath(directory, Path.GetDirectoryName(file)!) is not "." and var recursive ? recursive + "/" : string.Empty, IsOutside(file, projectDirectory)));
    }

    static bool IsOutside(string path, string directory) => !path.StartsWith(Path.TrimEndingDirectorySeparator(directory) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    static (string Path, bool IsComplete) UpToUnknown(string place)
        => Reference.Match(place) is { Success: true } unknown ? (place[..unknown.Index], false) : (place, true);

    /// <param name="RecursiveDirectory">The directory between that before the first wildcard and the file, with a `/` at the end; empty without a wildcard.</param>
    record ResourceFile(string Name, string RecursiveDirectory, bool IsOutsideProject);
}
