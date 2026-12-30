using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds projects that may compile other files than the loaded ones, in another configuration, on another platform, or because of a target that loading doesn't run.
/// Code in those files can't be changed or checked.
/// What chooses the files may depend only on what is the same in every configuration, and on the target framework, because every target framework is loaded.
/// </summary>
public static class ConditionalSourceFiles
{
    static readonly string[] FixedProperties =
    [
        "TargetFramework", "TargetFrameworks", "TargetFrameworkIdentifier", "TargetFrameworkVersion", "TargetPlatformIdentifier", "TargetPlatformVersion",
        "MSBuildThisFile", "MSBuildThisFileName", "MSBuildThisFileDirectory", "MSBuildThisFileFullPath",
        "MSBuildProjectFile", "MSBuildProjectName", "MSBuildProjectDirectory", "MSBuildProjectFullPath", "MSBuildProjectExtension", "ProjectDir", "BaseIntermediateOutputPath",
    ];

    /// <summary>Properties that the SDK sets by configuration or platform, so that the build files' own definitions don't tell all their values.</summary>
    static readonly string[] VaryingProperties =
    [
        "Configuration", "Platform", "PlatformTarget", "PlatformName", "ConfigurationName", "OS", "RuntimeIdentifier", "NETCoreSdkRuntimeIdentifier",
        "Optimize", "DebugSymbols", "DebugType", "DefineConstants", "OutputPath", "OutDir", "TargetDir", "TargetPath", "PublishDir", "IntermediateOutputPath",
    ];

    /// <summary>What decides, besides the source files, how the compiler understands them. A target that changes it may run in a build and not when the workspace is loaded.</summary>
    static readonly string[] CompilerInputs =
    [
        "DefineConstants", "LangVersion", "Nullable", "ImplicitUsings", "CheckForOverflowUnderflow", "AllowUnsafeBlocks", "CodePage", "StartupObject", "Features", "InterceptorsNamespaces",
        "@Using", "@Reference", "@ReferencePath", "@ReferencePathWithRefAssemblies", "@ProjectReference", "@PackageReference", "@Analyzer", "@AdditionalFiles", "@EditorConfigFiles",
    ];

    static readonly string[] FixedFunctions =
    [
        "MSBuild.GetTargetFrameworkIdentifier", "MSBuild.GetTargetFrameworkVersion", "MSBuild.GetTargetPlatformIdentifier", "MSBuild.GetTargetPlatformVersion", "MSBuild.IsTargetFrameworkCompatible",
        "MSBuild.VersionEquals", "MSBuild.VersionNotEquals", "MSBuild.VersionGreaterThan", "MSBuild.VersionGreaterThanOrEquals", "MSBuild.VersionLessThan", "MSBuild.VersionLessThanOrEquals",
        "MSBuild.EnsureTrailingSlash", "MSBuild.NormalizePath", "MSBuild.NormalizeDirectory", "MSBuild.MakeRelative", "MSBuild.GetPathOfFileAbove", "MSBuild.GetDirectoryNameOfFileAbove",
        "System.IO.Path.Combine", "System.IO.Path.GetFullPath", "System.IO.Path.GetDirectoryName", "System.IO.Path.GetFileName",
    ];

    static readonly Regex Property = new(@"\$\(\s*(\w+)", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    static readonly Regex Item = new(@"@\(\s*(\w+)|%\(\s*(\w+)\.", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    static readonly Regex Function = new(@"\[([\w.]+)\]::(\w+)", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    public static RefusalReason? FindProblem(Solution solution) => FindProblems(solution).Select(found => found.Problem).FirstOrDefault();

    /// <summary>Each project that has the problem, once for all its target frameworks, with the elements of its build files.</summary>
    public static IEnumerable<(IReadOnlyList<Project> Projects, List<XElement> Elements, RefusalReason Problem)> FindProblems(Solution solution)
    {
        foreach (var projects in solution.Projects.Where(project => project.FilePath is not null).GroupBy(project => project.FilePath!, StringComparer.OrdinalIgnoreCase))
        {
            var elements = BuildFiles.Elements(projects.First());
            if (FindProblemIn(projects, elements) is { } problem)
            {
                yield return ([.. projects], elements, problem);
            }
        }
    }

    static RefusalReason? FindProblemIn(IGrouping<string, Project> projects, List<XElement> elements)
    {
        var path = projects.Key;
        var loaded = projects.SelectMany(project => project.Documents).Select(document => Path.GetFileName(document.FilePath ?? document.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (elements.FirstOrDefault(element => BuildFiles.IsUnknownImport(element) || MayAddUnloadedCode(element, loaded)) is { } hidden)
        {
            return Refuse(path, hidden);
        }

        var fixedNames = FixedNames(elements);
        var conditional = elements.FirstOrDefault(element => ChoosesSourceFiles(element) && !TextsThatDecide(element).SelectMany(MentionedNames).All(fixedNames.Contains));
        return conditional is null
            ? null
            : new RefusalReason(
                RefusalCodes.ConditionalSourceFile,
                $"`{Path.GetFileName(path)}` may compile different files in another configuration or on another platform (`{conditional.ToString(SaveOptions.DisableFormatting)}`), and only those of one are loaded.",
                null,
                null);
    }

    public static RefusalReason Refuse(string? projectPath, XElement hidden)
        => new(
            RefusalCodes.ConditionalSourceFile,
            $"`{Path.GetFileName(projectPath)}` may give the compiler files or options that are not loaded (`{hidden.ToString(SaveOptions.DisableFormatting)}`).",
            null,
            null);

    /// <summary>True for a property or function whose value only the target framework and the place of the files decide. A property that the build files define is not one, since a build can be given another value for it.</summary>
    public static bool IsFixed(string name) => FixedProperties.Concat(FixedFunctions).Contains(name, StringComparer.OrdinalIgnoreCase);

    static bool MayAddUnloadedCode(XElement element, HashSet<string> loaded)
    {
        if (BuildFiles.IsNamed(element, "CompilerResponseFile", "Csc"))
        {
            return true;
        }

        if (!IsInTarget(element) || DefinedName(element) is not { } name)
        {
            return false;
        }

        return name.Equals("@Compile", StringComparison.OrdinalIgnoreCase)
            ? element.Attribute("Update") is null && !(element.Attribute("Include") is { } include && include.Value.Split(';').All(file => loaded.Contains(Path.GetFileName(WithoutIntermediateDirectory(file).Trim()))))
            : CompilerInputs.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>The directory has another name in each configuration, but the build fills it with the same files.</summary>
    static string WithoutIntermediateDirectory(string text) => text.Replace("$(IntermediateOutputPath)", string.Empty, StringComparison.OrdinalIgnoreCase);

    static bool ChoosesSourceFiles(XElement element)
        => (BuildFiles.IsNamed(element, "Compile") && element.Attribute("Update") is null)
            || BuildFiles.IsNamed(element, "EnableDefaultCompileItems", "EnableDefaultItems", "DefaultItemExcludes")
            || (element.Name.LocalName == "Output" && "@Compile".Equals(DefinedName(element), StringComparison.OrdinalIgnoreCase));

    /// <summary>What the element says, and the conditions on it and around it, including those of the other branches of a `Choose`.</summary>
    public static IEnumerable<string> TextsThatDecide(XElement element)
    {
        var conditions = element.AncestorsAndSelf().Concat(element.Ancestors().Where(ancestor => ancestor.Name.LocalName == "Choose").Elements()).Attributes("Condition");
        var contents = element.Name.LocalName == "Output"
            ? element.Parent!.Attributes()
            : element.Attributes().Where(attribute => attribute.Name.LocalName is "Include" or "Exclude" or "Remove");

        return conditions.Select(condition => condition.Value)
            .Concat(contents.Select(content => WithoutIntermediateDirectory(content.Value)))
            .Concat(element.Parent?.Name.LocalName == "PropertyGroup" ? [element.Value] : []);
    }

    /// <summary>The properties, items (with an `@`) and functions that have the same value in every configuration and on every platform.</summary>
    static HashSet<string> FixedNames(List<XElement> elements)
    {
        var names = FixedProperties.Concat(FixedFunctions).Append("@Compile").ToHashSet(StringComparer.OrdinalIgnoreCase);
        var undecided = elements.Where(element => DefinedName(element) is not null)
            .GroupBy(element => DefinedName(element)!, StringComparer.OrdinalIgnoreCase)
            .Where(definitions => !VaryingProperties.Contains(definitions.Key, StringComparer.OrdinalIgnoreCase))
            .ToDictionary(
                definitions => definitions.Key,
                definitions => definitions.SelectMany(TextsThatDecide).SelectMany(MentionedNames).Where(name => !name.Equals(definitions.Key, StringComparison.OrdinalIgnoreCase)).ToList(),
                StringComparer.OrdinalIgnoreCase);
        while (undecided.Where(definition => definition.Value.All(names.Contains)).Select(definition => definition.Key).ToList() is { Count: > 0 } decided)
        {
            names.UnionWith(decided);
            decided.ForEach(name => undecided.Remove(name));
        }

        return names;
    }

    public static bool IsInTarget(XElement element) => element.Ancestors().Any(ancestor => ancestor.Name.LocalName == "Target");

    /// <summary>The property that the element sets, or the kind of item that it adds, removes or changes, with an `@`.</summary>
    public static string? DefinedName(XElement element) => element switch
    {
        { Parent.Name.LocalName: "PropertyGroup" } => element.Name.LocalName,
        { Parent.Name.LocalName: "ItemGroup" } => "@" + element.Name.LocalName,
        { Name.LocalName: "Output" } when element.Attribute("ItemName") is { } item => "@" + item.Value,
        { Name.LocalName: "Output" } => element.Attribute("PropertyName")?.Value,
        _ => null,
    };

    public static IEnumerable<string> MentionedNames(string text)
        => Property.Matches(text).Select(match => match.Groups[1].Value)
            .Concat(Item.Matches(text).Select(match => "@" + match.Groups[1].Value + match.Groups[2].Value))
            .Concat(Function.Matches(text).Select(match => $"{match.Groups[1].Value}.{match.Groups[2].Value}"));
}
