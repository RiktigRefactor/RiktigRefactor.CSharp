using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Reads the build files of a project: the project file, its user file, the `Directory.Build` files and `Directory.Packages.props` above it, those for the project in `obj` that NuGet doesn't write, and what they import or make the SDK import by a property.
/// Files of the SDK and of packages are not read.
/// </summary>
public static class BuildFiles
{
    static readonly string[] NamesAbove = ["Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props"];

    /// <summary>Properties whose value the SDK imports, unless it always sets them itself: those in an `Import` of its `.props` and `.targets` files as `Project="$(Name)"`, but for other languages.</summary>
    static readonly string[] ImportedProperties =
    [
        "DirectoryBuildPropsPath", "DirectoryBuildTargetsPath", "DirectoryPackagesPropsPath", "AlternateCommonProps", "LanguageTargets",
        "CustomBeforeDirectoryBuildProps", "CustomAfterDirectoryBuildProps", "CustomBeforeDirectoryBuildTargets", "CustomAfterDirectoryBuildTargets",
        "CustomBeforeMicrosoftCommonProps", "CustomAfterMicrosoftCommonProps", "CustomBeforeMicrosoftCommonTargets", "CustomAfterMicrosoftCommonTargets",
        "CustomBeforeMicrosoftCommonCrossTargetingTargets", "CustomAfterMicrosoftCommonCrossTargetingTargets", "CustomBeforeMicrosoftCSharpTargets", "CustomAfterMicrosoftCSharpTargets",
        "AfterMicrosoftNetSdkProps", "BeforeMicrosoftNETSdkTargets", "AfterMicrosoftNETSdkTargets", "BeforeTargetFrameworkInferenceTargets", "AfterTargetFrameworkInferenceTargets",
        "CSharpCoreTargetsPath", "CSharpDesignTimeTargetsPath", "CSharpDevKitAdditionalProjectDataTargets", "CrossGenTargetsPath", "ILCompilerTargetsPath", "ILLinkTargetsPath",
        "CodeAnalysisTargets", "MicrosoftNETBuildExtensionsTargets", "MsAppxPackageTargets", "MsTestToolsTargets", "ReportingServicesTargets", "VSTestTargets",
        "NuGetBuildTasksPackTargets", "NuGetPropsFile", "NuGetRestoreTargets",
        "NETCoreSdkBundledVersionsProps", "NETCoreSdkBundledCliToolsProps", "NETCoreSdkBundledMSBuildInformationProps",
        "CustomBeforeRazorSdkTargets", "CustomAfterRazorSdkTargets", "RazorSdkCurrentVersionProps", "RazorSdkCurrentVersionTargets", "RazorDesignTimeTargets",
        "CustomBeforeStaticWebAssetsSdkTargets", "CustomAfterStaticWebAssetsSdkTargets", "StaticWebAssetsSdkCurrentVersionProps", "StaticWebAssetsSdkCurrentVersionTargets",
        "CustomBeforeBlazorWebAssemblySdkTargets", "CustomAfterBlazorWebAssemblySdkTargets",
        "_BlazorWebAssemblyPropsFile", "_BlazorWebAssemblyTargetsFile", "_BlazorWebAssemblyVersionedTargetsFile", "_WebAssemblyPropsFile", "_WebAssemblyTargetsFile",
    ];

    /// <summary>Properties that the SDK puts into the path of an `Import`, as a directory or the name of a file, unless it always sets them itself.</summary>
    static readonly string[] PartsOfImportedPaths =
    [
        "MSBuildExtensionsPath", "MSBuildExtensionsPath32", "MSBuildUserExtensionsPath", "RoslynTargetsPath",
        "_DirectoryBuildPropsFile", "_DirectoryBuildPropsBasePath", "_DirectoryBuildTargetsFile", "_DirectoryBuildTargetsBasePath", "_DirectoryPackagesPropsFile", "_DirectoryPackagesPropsBasePath",
        "_PublishProfilesDir", "_PublishTargetsDir", "_TransformTargetsDir", "_CopyTargetsDir", "_ComputeTargetsDir", "_DotNetCLIToolTargetsDir",
    ];

    /// <summary>Properties that say which publish profile the SDK imports, in `Microsoft.NET.Sdk.ImportPublishProfile.targets`, in every build and not only to publish.</summary>
    static readonly string[] PropertiesOfPublishProfile = ["PublishProfile", "PublishProfileName", "PublishProfileFullPath", "WebPublishProfileFile", "AppDesignerFolder", "_PublishProfileRootFolder"];

    static readonly Regex InstalledFile = new(@"^\$\((MSBuildExtensionsPath\w*|MSBuildToolsPath\w*|MSBuildBinPath|MSBuildSDKsPath|VSToolsPath|MicrosoftNET\w*|NuGetPackageRoot|Pkg\w+)\)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>Metadata that says where an IDE shows the file, or where it goes in the output directory, and never names a source file that the build writes.</summary>
    static readonly string[] MetadataAboutPlace = ["DependentUpon", "Link"];

    static readonly string[] AttributesOfReadItems = ["Include", "Exclude", "Remove", "Update", "Condition", .. MetadataAboutPlace];

    /// <returns>All elements of the files. The contents of an imported file are inside its `Import` element, or that of the property that names it, so the conditions around an element are those of its ancestors.</returns>
    public static List<XElement> Elements(Project project)
    {
        if (project.FilePath is not { } projectPath || !File.Exists(projectPath))
        {
            return [];
        }

        var fullPath = Path.GetFullPath(projectPath);
        var paths = new List<string> { fullPath, fullPath + ".user" };
        for (var directory = Directory.GetParent(fullPath); directory is not null; directory = directory.Parent)
        {
            paths.AddRange(NamesAbove.Select(name => Path.Combine(directory.FullName, name)));
        }

        var elements = Read(paths);
        if (RestoreOutput.FindAssetsFile(project) is null)
        {
            elements.FindAll(RestoreOutput.IsMovedBy).ForEach(property => property.AddAnnotation(new UnknownFiles()));
        }

        return [.. elements, .. Read(RestoreOutput.FindImportedFiles(project))];

        List<XElement> Read(IEnumerable<string> files) => [.. files.Select(path => Load(path, Path.GetDirectoryName(fullPath)!, [])).OfType<XElement>().SelectMany(root => root.Descendants())];
    }

    /// <summary>Whether an element that can make the build write files names this file. Elements that only say what to compile or to show don't count.</summary>
    public static bool MayWrite(List<XElement> elements, string fileName)
    {
        var name = new Regex($@"(?<![\w.-]){Regex.Escape(fileName)}(?![\w.-])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        return elements.Where(element => !IsNamed(element, MetadataAboutPlace))
            .SelectMany(element => AttributesThatMayNameOutput(element).Select(attribute => attribute.Value).Concat(element.Nodes().OfType<XText>().Select(text => text.Value)))
            .Any(name.IsMatch);
    }

    /// <summary>Whether the element imports files that this class can't find or read, or moves the `obj` directory to where it can't be found, so that what they say is unknown.</summary>
    public static bool IsUnknownImport(XElement element) => element.Annotation<UnknownFiles>() is not null;

    /// <summary>Whether the element is one of these properties, items, tasks or metadata, in whose names MSBuild ignores case. It doesn't in those of its own elements, such as `ItemGroup`.</summary>
    public static bool IsNamed(XElement element, params string[] names) => names.Contains(element.Name.LocalName, StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the element is a property that names files for the SDK to import, or a part of their path.</summary>
    public static bool IsImportingProperty(XElement element) => IsNamed(element, ImportedProperties) || IsNamed(element, PartsOfImportedPaths);

    public static bool IsAboutPublishProfile(XElement element) => IsNamed(element, PropertiesOfPublishProfile);

    /// <summary>Whether the property, in the file with this path, makes the SDK import a publish profile that exists or can't be found out.</summary>
    public static bool ImportsPublishProfile(XElement element, string path, string projectDirectory)
        => IsAboutPublishProfile(element) && PublishProfiles(element) is { } profiles && ImportedPaths(path, projectDirectory, profiles) is not [];

    /// <summary>The values that an item gives the metadata, as attributes or as elements in it.</summary>
    public static IEnumerable<string> Metadata(XElement item, string name)
        => item.Attributes().Where(attribute => attribute.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase)).Select(attribute => attribute.Value)
            .Concat(item.Elements().Where(child => IsNamed(child, name)).Select(child => child.Value));

    /// <summary>Reads the text as MSBuild does, which ignores the encoding that the XML names, and replaces what is not valid in UTF-8.</summary>
    /// <returns>The root element, or null if the file can't be read, though MSBuild may read it: it accepts some characters that are not valid in XML.</returns>
    public static XElement? ReadXml(string path)
    {
        try
        {
            using var reader = new StreamReader(path);
            // Not the root of an `XDocument`, which adding it to an `Import` would copy without its annotations.
            return XElement.Load(reader);
        }
        catch (Exception exception) when (exception is XmlException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>An item outside of a target names the files that the build reads, and its other attributes are metadata, which can name what it writes, such as `LastGenOutput`.</summary>
    static IEnumerable<XAttribute> AttributesThatMayNameOutput(XElement element)
        => IsNamed(element, "Compile", "None", "Content", "EmbeddedResource", "AdditionalFiles") && !ConditionalSourceFiles.IsInTarget(element)
            ? element.Attributes().Where(attribute => !AttributesOfReadItems.Contains(attribute.Name.LocalName, StringComparer.OrdinalIgnoreCase))
            : element.Attributes();

    /// <returns>The root element, or one with an unknown import if the file can't be read; null if there is nothing to read.</returns>
    static XElement? Load(string path, string projectDirectory, string[] importedBy)
    {
        if (!File.Exists(path) || importedBy.Contains(path, StringComparer.OrdinalIgnoreCase))
        {
            return null;
        }

        if (ReadXml(path) is not { } root)
        {
            var unread = new XElement("Import", new XAttribute("Project", path));
            unread.AddAnnotation(new UnknownFiles());
            return new XElement("Project", unread);
        }

        foreach (var import in root.Descendants().ToList())
        {
            if (ReplacesFilesOfSdk(import))
            {
                import.AddAnnotation(new UnknownFiles());
            }

            if (ImportedFiles(import) is not { } imported)
            {
                continue;
            }

            if (ImportedPaths(path, projectDirectory, imported) is { } importedPaths)
            {
                import.Add(importedPaths.Select(importedPath => Load(importedPath, projectDirectory, [.. importedBy, path])));
            }
            else
            {
                import.AddAnnotation(new UnknownFiles());
            }
        }

        return root;
    }

    /// <summary>Whether the SDK may import other files than its own, because the property gives them another place than one of the SDK or of a package.</summary>
    static bool ReplacesFilesOfSdk(XElement element)
        => element.Parent?.Name.LocalName == "PropertyGroup" && IsNamed(element, PartsOfImportedPaths) && !ConditionalSourceFiles.IsInTarget(element)
            && !string.IsNullOrWhiteSpace(element.Value) && !InstalledFile.IsMatch(element.Value.Trim());

    /// <summary>What the element says to import, itself or by a property that the SDK reads. MSBuild imports files before it runs a target.</summary>
    static string? ImportedFiles(XElement element) => element switch
    {
        { Name.LocalName: "Import" } => element.Attribute("Sdk") is null ? element.Attribute("Project")?.Value : null,
        { Parent.Name.LocalName: "PropertyGroup" } when IsNamed(element, ImportedProperties) && !ConditionalSourceFiles.IsInTarget(element) => element.Value,
        { Parent.Name.LocalName: "PropertyGroup" } when IsAboutPublishProfile(element) && !ConditionalSourceFiles.IsInTarget(element) => PublishProfiles(element),
        _ => null,
    };

    /// <summary>The profile that the property names, or, where it gives the profiles another place, all in that. Each can have a user file.</summary>
    static string? PublishProfiles(XElement property)
    {
        const string DefaultFolder = "Properties";
        var value = property.Value.Trim();
        var profile = property.Name.LocalName.ToUpperInvariant() switch
        {
            "PUBLISHPROFILE" => $"$(MSBuildProjectDirectory)/{DefaultFolder}/PublishProfiles/{NameOfProfile(value)}.pubxml",
            "PUBLISHPROFILENAME" => $"$(MSBuildProjectDirectory)/{DefaultFolder}/PublishProfiles/{value}.pubxml",
            "APPDESIGNERFOLDER" => value == DefaultFolder ? null : $"$(MSBuildProjectDirectory)/{value}/PublishProfiles/*.pubxml",
            "_PUBLISHPROFILEROOTFOLDER" => $"{value}/*.pubxml",
            _ => value,
        };
        return string.IsNullOrEmpty(value) || profile is null ? null : $"{profile};{profile}.user";
    }

    /// <summary>The SDK leaves out the directory and extension that `PublishProfile` may have.</summary>
    static string NameOfProfile(string value) => value.Contains("$(", StringComparison.Ordinal) ? value : Path.GetFileNameWithoutExtension(value.Replace('\\', '/'));

    /// <returns>The files; empty if they belong to the SDK or a package, or are read anyway; null if they can't be found out.</returns>
    static List<string>? ImportedPaths(string importingFile, string projectDirectory, string imported)
    {
        var directory = Path.GetDirectoryName(importingFile)!;
        var paths = new List<string>();
        foreach (var part in imported.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var expanded = part.Replace("$(MSBuildThisFileDirectory)", directory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                .Replace("$(MSBuildThisFile)", Path.GetFileName(importingFile), StringComparison.OrdinalIgnoreCase)
                .Replace("$(MSBuildProjectDirectory)", projectDirectory, StringComparison.OrdinalIgnoreCase)
                .Replace('\\', Path.DirectorySeparatorChar);
            var isReadAnyway = expanded.Contains("GetPathOfFileAbove", StringComparison.OrdinalIgnoreCase) && NamesAbove.Any(name => expanded.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (isReadAnyway || InstalledFile.IsMatch(expanded))
            {
                continue;
            }

            var pattern = Path.GetFileName(expanded);
            var parent = Path.Combine(directory, Path.GetDirectoryName(expanded) ?? string.Empty);
            if (expanded.Contains("$(", StringComparison.Ordinal) || parent.Contains('*', StringComparison.Ordinal) || parent.Contains('?', StringComparison.Ordinal))
            {
                return null;
            }

            if (Directory.Exists(parent))
            {
                paths.AddRange(Directory.EnumerateFiles(Path.GetFullPath(parent), pattern));
            }
        }

        return paths;
    }

    class UnknownFiles;
}
