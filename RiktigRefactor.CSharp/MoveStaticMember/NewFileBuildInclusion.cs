using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Decides, conservatively, whether a project's build would compile a new file without editing a project or build file.
/// It does, without customization, for an SDK-style project, whose default items include every `.cs` file under its directory.
/// So it reads every file the build imports that isn't part of the .NET SDK:
/// the project file and its `.user` file, the `Directory.Build.props`, `Directory.Build.targets` and `Directory.Packages.props` above it, the files restore wrote to `obj`, and the packages those import.
/// It refuses when any of them could remove the file or turn default items off, or imports a file it can't find.
/// </summary>
public static class NewFileBuildInclusion
{
    const string ThisFileDirectory = "$(MSBuildThisFileDirectory)";

    /// <summary>Properties that make MSBuild read the files this check reads from somewhere else. Those that name a file to import are in <see cref="BuildFiles.IsImportingProperty"/>.</summary>
    static readonly string[] MovingProperties = ["BaseIntermediateOutputPath", "MSBuildProjectExtensionsPath", "UseArtifactsOutput", "ArtifactsPath", "NuGetPackageRoot", "MSBuildUserExtensionsPath"];

    static readonly string[] AncestorBuildFiles = ["Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props"];

    /// <summary>The two ways MSBuild's documentation imports the `Directory.Build` file of a parent directory.</summary>
    static readonly Regex ParentBuildFileImport = new(
        @"^\$\(\[MSBuild\]::GetPathOfFileAbove\(\s*'?Directory\.Build\.(props|targets)'?\s*,\s*'?\$\(MSBuildThisFileDirectory\)\.\.[\\/]?'?\s*\)\)$"
            + @"|^\$\(\[MSBuild\]::GetDirectoryNameOfFileAbove\(\s*'?\$\(MSBuildThisFileDirectory\)\.\.[\\/]?'?\s*,\s*'?Directory\.Build\.(props|targets)'?\s*\)\)[\\/]Directory\.Build\.(props|targets)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    /// <summary>An import that is skipped while the property that names the file is empty.</summary>
    static readonly Regex PropertyAlone = new(@"^\$\((\w+)\)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    static readonly Regex ItemAlone = new(@"^@\((\w+)\)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    static readonly Regex OfOneName = new(@"^\s*'%\(FileName\)'\s*==\s*'([\w.-]+)'\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>Why the build might not compile &lt;paramref name="newFilePath"/&gt;, or null when it would. A project with no file is built from its documents, so the new document is enough.</summary>
    public static RefusalReason? FindProblem(Project project, string newFilePath)
    {
        if (project.FilePath is not { } projectPath)
        {
            return null;
        }

        var problem = FindProblemOnDisk(Path.GetFullPath(projectPath), Path.GetFullPath(newFilePath));
        return problem is null
            ? null
            : new RefusalReason(RefusalCodes.NewFileNotInBuild, $"The build might not include the new file: {problem}", null, "Create the target type yourself, then move the member to it.");
    }

    static string? FindProblemOnDisk(string projectPath, string newFilePath)
    {
        if (!string.Equals(Path.GetExtension(projectPath), ".csproj", StringComparison.OrdinalIgnoreCase))
        {
            return "the project is not a `.csproj`.";
        }

        var projectDirectory = Path.GetDirectoryName(projectPath)!;
        var segments = Path.GetRelativePath(projectDirectory, newFilePath).Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);
        var directories = segments[..^1];
        if (Path.IsPathRooted(segments[0]) || directories.Any(directory => directory == ".." || directory.StartsWith('.'))
            || (directories.Length > 0 && (directories[0].Equals("bin", StringComparison.OrdinalIgnoreCase) || directories[0].Equals("obj", StringComparison.OrdinalIgnoreCase))))
        {
            return "it would be outside the project's directory, or in a directory that default items exclude.";
        }

        if (FilesAbove(projectDirectory, "Directory.Build.rsp").FirstOrDefault() is { } responseFile)
        {
            return $"`{responseFile}` can set properties on MSBuild's command line.";
        }

        if (File.Exists(Path.ChangeExtension(newFilePath, ".resx")))
        {
            return "it would change the name of the embedded resource next to it, which the build takes from the first class in a source file of the same name.";
        }

        var userFile = projectPath + ".user";
        IEnumerable<string> buildFiles = [.. File.Exists(userFile) ? [userFile] : Array.Empty<string>(), .. AncestorBuildFiles.SelectMany(name => FilesAbove(projectDirectory, name))];
        return FindProblemInBuildFile(projectPath, projectDirectory, isProjectFile: true)
            ?? buildFiles.Select(path => FindProblemInBuildFile(path, projectDirectory, isProjectFile: false)).FirstOrDefault(found => found is not null)
            ?? FindProblemInRestoreOutput(projectPath, projectDirectory, newFilePath);
    }

    static IEnumerable<string> FilesAbove(string directory, string name)
    {
        for (var current = new DirectoryInfo(directory); current is not null; current = current.Parent)
        {
            var path = Path.Combine(current.FullName, name);
            if (File.Exists(path))
            {
                yield return path;
            }
        }
    }

    /// <summary>A file of the project or its repository, which must not mention compile items at all, and may import only the `Directory.Build` files above the project, which are read too.</summary>
    static string? FindProblemInBuildFile(string path, string projectDirectory, bool isProjectFile)
    {
        if (Load(path) is not { } elements)
        {
            return $"`{Path.GetFileName(path)}` can't be read as XML.";
        }

        if (isProjectFile && FindSdkProblem(elements) is { } sdkProblem)
        {
            return sdkProblem;
        }

        var customization = elements.FirstOrDefault(element => BuildFiles.IsNamed(element, "Compile")
            || ChangesDefaultItems(element)
            || BuildFiles.IsImportingProperty(element)
            || BuildFiles.ImportsPublishProfile(element, path, projectDirectory)
            || (element.Name.LocalName == "Import" && !IsAncestorBuildFileImport(element.Attribute("Project")?.Value, path, projectDirectory)));
        return Describe(path, customization);
    }

    static string? FindSdkProblem(List<XElement> elements)
    {
        var root = elements[0];
        var sdks = (root.Attribute("Sdk")?.Value.Split(';') ?? [])
            .Concat(elements.Where(element => element.Name.LocalName == "Sdk").Select(element => element.Attribute("Name")?.Value ?? string.Empty))
            .Concat(elements.Where(element => element.Name.LocalName == "Import").Select(element => element.Attribute("Sdk")?.Value).OfType<string>())
            .Select(sdk => sdk.Split('/')[0].Trim())
            .ToList();
        if (sdks.Count == 0)
        {
            return "the project file is not SDK-style, so it lists its files.";
        }

        return sdks.FirstOrDefault(sdk => !sdk.Equals("Microsoft.NET.Sdk", StringComparison.OrdinalIgnoreCase) && !sdk.StartsWith("Microsoft.NET.Sdk.", StringComparison.OrdinalIgnoreCase)) is { } other
            ? $"it uses the SDK `{other}`, whose default items might not include the file."
            : null;
    }

    static bool IsAncestorBuildFileImport(string? imported, string importingFile, string projectDirectory)
    {
        if (imported is null)
        {
            return false;
        }

        if (ParentBuildFileImport.IsMatch(imported.Trim()))
        {
            return true;
        }

        if (imported.IndexOfAny(['$', '@', '%', '*', '?', ';']) >= 0)
        {
            return false;
        }

        var resolved = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(importingFile)!, imported.Trim()));
        var name = Path.GetFileName(resolved);
        return (name.Equals("Directory.Build.props", StringComparison.OrdinalIgnoreCase) || name.Equals("Directory.Build.targets", StringComparison.OrdinalIgnoreCase))
            && FilesAbove(projectDirectory, name).Any(found => string.Equals(found, resolved, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// MSBuild imports every `obj/&lt;project file&gt;.*.props` and `.*.targets`.
    /// NuGet's own import packages' build files, which may add compile items but must not remove them; any other file is read like the project's.
    /// </summary>
    static string? FindProblemInRestoreOutput(string projectPath, string projectDirectory, string newFilePath)
    {
        var projectExtensions = Path.Combine(projectDirectory, "obj");
        var projectFileName = Path.GetFileName(projectPath);
        if (!File.Exists(Path.Combine(projectExtensions, projectFileName + ".nuget.g.props")))
        {
            return "the project has not been restored, so the packages it imports can't be read.";
        }

        List<string> files = [.. Directory.EnumerateFiles(projectExtensions, projectFileName + ".*.props"), .. Directory.EnumerateFiles(projectExtensions, projectFileName + ".*.targets")];
        var inputs = new BuildInputs(
            PackageFolders(Path.Combine(projectExtensions, projectFileName + ".nuget.g.props")),
            [projectPath, projectPath + ".user", .. AncestorBuildFiles.SelectMany(name => FilesAbove(projectDirectory, name)), .. files],
            Path.GetFileNameWithoutExtension(newFilePath));
        foreach (var path in files)
        {
            var name = Path.GetFileName(path);
            var isNuGets = name.Equals(projectFileName + ".nuget.g.props", StringComparison.OrdinalIgnoreCase) || name.Equals(projectFileName + ".nuget.g.targets", StringComparison.OrdinalIgnoreCase);
            var problem = isNuGets ? FindProblemInNuGetImports(path, inputs) : FindProblemInBuildFile(path, projectDirectory, isProjectFile: false);
            if (problem is not null)
            {
                return problem;
            }
        }

        return null;
    }

    /// <summary>The folders restore put packages in, which NuGet's `.props` names.</summary>
    static List<string> PackageFolders(string nuGetProps)
        => [.. (Load(nuGetProps) ?? []).Where(element => element.Name.LocalName is "NuGetPackageFolders" or "NuGetPackageRoot")
            .SelectMany(element => ExpandEnvironmentProperties(element.Value).Split(';'))
            .Select(folder => folder.Trim())
            .Where(folder => folder.Length > 0 && !folder.Contains("$(", StringComparison.Ordinal))];

    static string? FindProblemInNuGetImports(string path, BuildInputs inputs)
    {
        if (Load(path) is not { } elements)
        {
            return $"`{Path.GetFileName(path)}` can't be read as XML.";
        }

        foreach (var element in elements)
        {
            if (element.Name.LocalName == "Import")
            {
                var problem = FindProblemInPackageImport(element, inputs);
                if (problem is not null)
                {
                    return problem;
                }
            }
            else if (BuildFiles.IsNamed(element, "Compile") || BuildFiles.IsImportingProperty(element) || (ChangesDefaultItems(element) && element.Name.LocalName != "NuGetPackageRoot"))
            {
                return Describe(path, element);
            }
        }

        return null;
    }

    /// <summary>The package, its version and the path in it of a file that restore imports; empty for a file that is not in a package.</summary>
    static string[] PlaceInPackages(string? imported)
    {
        const string PackageRoot = "$(NuGetPackageRoot)";
        return imported?.StartsWith(PackageRoot, StringComparison.OrdinalIgnoreCase) == true ? imported[PackageRoot.Length..].Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries) : [];
    }

    static string? FindProblemInPackageImport(XElement import, BuildInputs inputs)
    {
        var imported = import.Attribute("Project")?.Value;
        var parts = PlaceInPackages(imported);
        if (parts.Length < 3)
        {
            return $"restore imports `{imported}`, which is not in a package.";
        }

        // Restore put every package it imports in a package folder, so one that isn't there can't be read, not one that MSBuild skips.
        var packageDirectory = inputs.PackageFolders.Select(folder => Path.Combine(folder, parts[0], parts[1])).FirstOrDefault(Directory.Exists);
        return packageDirectory is null
            ? $"the package `{parts[0]}` that restore imports can't be found."
            : FindProblemInPackage(parts[0], packageDirectory, inputs);
    }

    /// <summary>A package may add compile items, but not remove them, change default items, or import anything outside itself.</summary>
    static string? FindProblemInPackage(string package, string packageDirectory, BuildInputs inputs)
    {
        foreach (var path in BuildFilesOf(packageDirectory))
        {
            if (Load(path) is not { } elements)
            {
                return $"`{path}` can't be read as XML.";
            }

            var customization = elements.FirstOrDefault(element => (BuildFiles.IsNamed(element, "Compile") && element.Attribute("Remove") is not null && !RemovesOnlyOtherFiles(element, inputs))
                || ChangesDefaultItems(element)
                || BuildFiles.IsAboutPublishProfile(element)
                || (BuildFiles.IsImportingProperty(element) && !ImportsOnlyWithinPackage(element, path, packageDirectory))
                || (element.Name.LocalName == "Import" && !IsImportWithinPackage(element.Attribute("Project")?.Value, path, packageDirectory) && !IsSkippedImport(element, package, inputs)));
            if (customization is not null)
            {
                return Describe(path, customization);
            }
        }

        return null;
    }

    static IEnumerable<string> BuildFilesOf(string packageDirectory)
        => Directory.EnumerateFiles(packageDirectory, "*.props", SearchOption.AllDirectories).Concat(Directory.EnumerateFiles(packageDirectory, "*.targets", SearchOption.AllDirectories));

    /// <summary>
    /// True for an import that asks whether a property is empty, and imports the file that it names, when nothing gives the property a value, such as the `$(_Xunit_ImportPropsFile)` of xunit, which is for a runner of its own.
    /// The property must have the name of the package in it, so that it isn't one that the SDK sets, whose files are not read.
    /// </summary>
    static bool IsSkippedImport(XElement import, string package, BuildInputs inputs)
    {
        if (PropertyAlone.Match(import.Attribute("Project")?.Value.Trim() ?? string.Empty) is not { Success: true } match)
        {
            return false;
        }

        var property = match.Groups[1].Value;
        var reference = match.Value;
        var condition = import.Attribute("Condition")?.Value.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (condition != $"'{reference}'!=''" || !property.Contains(package.Split('.')[0], StringComparison.OrdinalIgnoreCase) || Environment.GetEnvironmentVariable(property) is not null)
        {
            return false;
        }

        // Whatever the way to set a property is, it names the property without `$(…)`.
        return inputs.AllFiles().All(path => !File.ReadAllText(path).Replace(reference, string.Empty, StringComparison.OrdinalIgnoreCase).Contains(property, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// True for a removal of compile items that takes only those with one name, which the new file does not have, as Microsoft.NET.Test.Sdk does with its generated program:
    /// <c>&lt;Old Include="@(Compile)" Condition="'%(FileName)' == 'Program'" /&gt;</c> and <c>&lt;Compile Remove="@(Old)" /&gt;</c>.
    /// </summary>
    static bool RemovesOnlyOtherFiles(XElement compile, BuildInputs inputs)
    {
        if (ItemAlone.Match(compile.Attribute("Remove")?.Value.Trim() ?? string.Empty) is not { Success: true } match)
        {
            return false;
        }

        var definitions = inputs.AllFiles().SelectMany(path => Load(path) ?? []).Where(element => element.Name.LocalName.Equals(match.Groups[1].Value, StringComparison.OrdinalIgnoreCase)).ToList();
        return definitions.Count > 0 && definitions.TrueForAll(definition => definition.Attributes().All(attribute => attribute.Name.LocalName is "Include" or "Condition")
            && definition.Attribute("Include")?.Value.Trim() == "@(Compile)"
            && OfOneName.Match(definition.Attribute("Condition")?.Value ?? string.Empty) is { Success: true } condition
            && !condition.Groups[1].Value.Equals(inputs.NewName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// True for an import relative to the importing file that stays in the package, so that the package's files, which are all read, include it.
    /// One whose path is computed by property functions stays in the package if it can't climb out with `..`.
    /// </summary>
    static bool IsImportWithinPackage(string? imported, string importingFile, string packageDirectory)
    {
        if (imported is null)
        {
            return false;
        }

        var isFromThisFile = imported.StartsWith(ThisFileDirectory, StringComparison.OrdinalIgnoreCase);
        var relative = (isFromThisFile ? imported[ThisFileDirectory.Length..] : imported).Replace("$(MSBuildThisFileName)", Path.GetFileNameWithoutExtension(importingFile), StringComparison.OrdinalIgnoreCase);
        var importingDirectory = Path.GetDirectoryName(importingFile)!;
        if (relative.IndexOfAny(['$', '@', '%', ';']) < 0)
        {
            return !Path.IsPathRooted(relative) && IsWithin(Path.GetFullPath(Path.Combine(importingDirectory, relative)), packageDirectory);
        }

        var depth = Path.GetRelativePath(packageDirectory, importingDirectory).Split(['\\', '/']).Count(segment => segment is not ("." or ""));
        return isFromThisFile && relative.Split(['\\', '/']).Count(segment => segment == "..") <= depth;
    }

    /// <summary>
    /// True for a property that adds files of the package to those that the SDK imports, as Verify does:
    /// <c>&lt;AfterMicrosoftNetSdkProps&gt;$(AfterMicrosoftNetSdkProps);$(MSBuildThisFileDirectory)Verify.AfterMicrosoftNetSdk.props&lt;/AfterMicrosoftNetSdkProps&gt;</c>.
    /// </summary>
    static bool ImportsOnlyWithinPackage(XElement property, string path, string packageDirectory)
        => property.Value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).All(file => file.Equals($"$({property.Name.LocalName})", StringComparison.OrdinalIgnoreCase)
            || (file.StartsWith(ThisFileDirectory, StringComparison.OrdinalIgnoreCase) && IsImportWithinPackage(file, path, packageDirectory)));

    static bool IsWithin(string path, string directory)
        => path.StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    /// <summary>True for a property that decides which files default items include, or that moves the ones this check reads.</summary>
    static bool ChangesDefaultItems(XElement element)
    {
        var name = element.Name.LocalName;
        return name.StartsWith("EnableDefault", StringComparison.OrdinalIgnoreCase)
            || name.Contains("DefaultItemExcludes", StringComparison.OrdinalIgnoreCase)
            || name.Equals("DefaultExcludesInProjectFolder", StringComparison.OrdinalIgnoreCase)
            || MovingProperties.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>MSBuild reads environment variables as properties, as in NuGet's `$(UserProfile)\.nuget\packages\`.</summary>
    static string ExpandEnvironmentProperties(string text)
        => Regex.Replace(text, @"\$\(([A-Za-z_][A-Za-z0-9_]*)\)", match => Environment.GetEnvironmentVariable(match.Groups[1].Value) ?? match.Value, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    static List<XElement>? Load(string path) => BuildFiles.ReadXml(path) is { } root ? [.. root.DescendantsAndSelf()] : null;

    static string? Describe(string path, XElement? customization)
        => customization is null ? null : $"`{Path.GetFileName(path)}` has `<{customization.Name.LocalName}>`, which can change which files are compiled.";

    /// <param name="PackageFolders">Where restore put the packages.</param>
    /// <param name="OwnFiles">The build files that are not in a package; not all have to exist.</param>
    /// <param name="NewName">The name of the new file, without its extension.</param>
    record BuildInputs(IReadOnlyList<string> PackageFolders, IReadOnlyList<string> OwnFiles, string NewName)
    {
        /// <summary>Every build file that is not part of the SDK, also those of all packages that restore imports.</summary>
        public IEnumerable<string> AllFiles()
            => OwnFiles.Where(File.Exists).Concat(OwnFiles.Where(IsNuGets)
                .SelectMany(path => File.Exists(path) ? Load(path) ?? [] : [])
                .Where(element => element.Name.LocalName == "Import")
                .Select(element => PlaceInPackages(element.Attribute("Project")?.Value))
                .Where(place => place.Length > 2)
                .SelectMany(place => PackageFolders.Select(folder => Path.Combine(folder, place[0], place[1])))
                .Where(Directory.Exists)
                .Distinct()
                .SelectMany(BuildFilesOf));

        static bool IsNuGets(string path) => path.EndsWith(".nuget.g.props", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".nuget.g.targets", StringComparison.OrdinalIgnoreCase);
    }
}
