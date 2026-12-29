using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks source files that a resource file depends on, such as `Texts.cs` next to `Texts.resx`.
/// The build names the embedded resource after the first class in the source file, and the program finds it by that name.
/// </summary>
public static class ResourceNames
{
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var documentId in newSolution.GetChanges(oldSolution).GetProjectChanges().SelectMany(changes => changes.GetChangedDocuments()))
        {
            var oldDocument = oldSolution.GetDocument(documentId)!;
            if (NamesResource(oldDocument)
                && !(await TypeNamesAsync(oldDocument, cancellationToken).ConfigureAwait(false)).SequenceEqual(await TypeNamesAsync(newSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false), StringComparer.Ordinal))
            {
                return new RefusalReason(
                    RefusalCodes.StringNamesSymbol,
                    $"A resource file depends on `{Path.GetFileName(oldDocument.FilePath)}`, so the build names the embedded resource after the first class in it, and code that finds the resource by name would not be updated.",
                    null,
                    null);
            }
        }

        return null;
    }

    /// <summary>
    /// Refuses to rename a type or namespace whose name begins the name of an embedded resource, which code finds by the type, as `new ResourceManager(typeof(Texts))` does.
    /// The build names a resource after the project's root namespace and the path of the file, so that name doesn't change with the type.
    /// </summary>
    public static RefusalReason? FindNamedAfter(Solution solution, ISymbol target)
    {
        if (target is not (INamedTypeSymbol or INamespaceSymbol))
        {
            return null;
        }

        var fullName = target.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", string.Empty, StringComparison.Ordinal);
        var resource = solution.Projects.SelectMany(EmbeddedResourceNames)
            .FirstOrDefault(name => name.MayStartWith(fullName + "."));
        return resource is null
            ? null
            : new RefusalReason(
                RefusalCodes.StringNamesSymbol,
                $"The embedded resource `{resource.Text}` is named like `{fullName}`, and code may find it by the type, which the rename would not update.",
                null,
                null);
    }

    /// <summary>The names the build gives the project's resource files, by its default convention, for the place of the file or its `Link`, or by `LogicalName`.</summary>
    static IEnumerable<ResourceName> EmbeddedResourceNames(Project project)
    {
        if (project.FilePath is not { } projectPath || Path.GetDirectoryName(projectPath) is not { } directory || !Directory.Exists(directory))
        {
            return [];
        }

        var elements = BuildFiles.Elements(project);
        var includes = elements.Where(element => BuildFiles.IsNamed(element, "EmbeddedResource")).Attributes("Include").SelectMany(include => include.Value.Split(';')).ToLookup(IsPattern);
        var included = includes[false].Select(file => Path.GetFullPath(Path.Combine(directory, file.Trim())));
        var patterns = includes[true].Select(MatchingFiles).ToList();
        var found = Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
            .Where(file => file.EndsWith(".resx", StringComparison.OrdinalIgnoreCase) || patterns.Exists(pattern => pattern.IsMatch(Path.GetRelativePath(directory, file).Replace('\\', '/'))))
            .Where(file => !Path.GetRelativePath(directory, file).Split('/', '\\').Any(part => part.Equals("bin", StringComparison.OrdinalIgnoreCase) || part.Equals("obj", StringComparison.OrdinalIgnoreCase)));
        var root = project.DefaultNamespace ?? Path.GetFileNameWithoutExtension(projectPath);
        var conventional = found.Concat(included).Select(file => new ResourceName(NameByConvention(Path.GetRelativePath(directory, file))));
        var linked = ResourceLinks.Places(elements, directory).Select(place => new ResourceName(NameByConvention(place.Path), place.IsComplete));
        return conventional.Concat(linked).Concat(elements.SelectMany(element => BuildFiles.Metadata(element, "LogicalName")).Select(name => new ResourceName(name.Trim())));

        string NameByConvention(string place)
            => root + "." + (Path.GetExtension(place).Equals(".resx", StringComparison.OrdinalIgnoreCase) ? Path.ChangeExtension(place, ".resources") : place).Replace('/', '.').Replace('\\', '.');
    }

    static bool IsPattern(string include) => include.IndexOfAny(['$', '@', '%', '*', '?']) >= 0;

    /// <summary>A pattern with a property, or an item or metadata, whose value is not known here, may match any file that is not source.</summary>
    public static Regex MatchingFiles(string include)
    {
        var pattern = include.Trim().Replace('\\', '/');
        var expression = pattern.IndexOfAny(['$', '@', '%']) >= 0
            ? @"(?<!\.cs)$"
            : $"^{Regex.Escape(pattern).Replace(@"\*\*/", "(.*/)?", StringComparison.Ordinal).Replace(@"\*", "[^/]*", StringComparison.Ordinal).Replace(@"\?", "[^/]", StringComparison.Ordinal)}$";
        return new Regex(expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    }

    static bool NamesResource(Document document)
    {
        if (document.FilePath is not { } path || Path.GetDirectoryName(path) is not { } directory || !Directory.Exists(directory))
        {
            return false;
        }

        var fileName = Path.GetFileName(path);
        return Directory.EnumerateFiles(directory, Path.GetFileNameWithoutExtension(path) + ".*").Any(file => Path.GetExtension(file).ToUpperInvariant() is ".RESX" or ".RESTEXT" or ".RESOURCES" or ".TXT")
            || BuildFiles.Elements(document.Project)
                .Where(element => BuildFiles.IsNamed(element, "EmbeddedResource"))
                .SelectMany(resource => BuildFiles.Metadata(resource, "DependentUpon"))
                .Any(source => Path.GetFileName(source.Trim()).Equals(fileName, StringComparison.OrdinalIgnoreCase) || source.Contains("%(", StringComparison.Ordinal));
    }

    static async Task<List<string>> TypeNamesAsync(Document document, CancellationToken cancellationToken)
    {
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        return [.. root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Select(type => model.GetDeclaredSymbol(type, cancellationToken)!.ToDisplayString())];
    }

    /// <param name="IsComplete">Whether nothing that is not known follows the text.</param>
    record ResourceName(string Text, bool IsComplete = true)
    {
        public bool MayStartWith(string beginning) => Text.StartsWith(beginning, StringComparison.Ordinal) || (!IsComplete && beginning.StartsWith(Text, StringComparison.Ordinal));
    }
}
