using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Tells which preprocessor symbols of a project are the same in every configuration, first of all those that only the SDK decides about.
/// These are what its targets named <c>Generate...DefineConstants</c> define for the target framework, in <c>Microsoft.NET.Sdk.BeforeCommon.targets</c>.
/// A project can define symbols too, for every configuration (<see cref="ProjectSymbols"/>), or only for one configuration or operating system: its build files tell.
/// </summary>
public class SdkSymbols
{
    const string DefineConstants = "DefineConstants";

    static readonly Regex FrameworkSymbol = new(@"^(NETFRAMEWORK|NET(\d+(_\d+)*(_OR_GREATER)?)?|(NETCOREAPP|NETSTANDARD)(\d+(_\d+)*(_OR_GREATER)?)?)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>The platforms are those that a target framework can name, as <c>net10.0-ios</c>: each <c>SdkSupportedTargetPlatformIdentifier</c>, and `browser` and `wasi`, which the WebAssembly workloads support.</summary>
    static readonly Regex PlatformSymbol = new(@"^(?<platform>WINDOWS|ANDROID|IOS|MACCATALYST|MACOS|TVOS|BROWSER|WASI)(\d+(_\d+)*(_OR_GREATER)?)?$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>A property or an item other than the constants defined so far.</summary>
    static readonly Regex OtherValue = new($@"[$@%]\((?!{DefineConstants}\))", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    static readonly SdkSymbols Unknown = new([], [], [], mayDefineAny: true);
    static readonly ConditionalWeakTable<Project, SdkSymbols> ByProject = [];

    readonly HashSet<string> _definedByProject;
    readonly HashSet<string> _fixedByProject;
    readonly HashSet<string> _definedHere;
    readonly bool _mayDefineAny;

    /// <param name="definedByProject">What the build files define, on any condition. Whether the SDK defines it too makes no difference.</param>
    /// <param name="fixedByProject">What of that they define in the same way for every configuration.</param>
    /// <param name="definedHere">What is defined in the loaded configuration, for any target framework of the project.</param>
    /// <param name="mayDefineAny">Whether the build files define something that can't be told, or stop the SDK from defining its symbols.</param>
    SdkSymbols(HashSet<string> definedByProject, HashSet<string> fixedByProject, HashSet<string> definedHere, bool mayDefineAny)
    {
        this._definedByProject = definedByProject;
        this._fixedByProject = fixedByProject;
        this._definedHere = definedHere;
        this._mayDefineAny = mayDefineAny;
    }

    /// <param name="project">Null for a project that is not known, in which every symbol may differ.</param>
    public static SdkSymbols Of(Project? project) => project is null ? Unknown : ByProject.GetValue(project, Read);

    /// <summary>
    /// Whether another configuration can define a symbol that this one does not, or the reverse.
    /// A symbol of a platform that no target framework of the project has is not the SDK's, even when no build file defines it: a build can be given it as an option.
    /// </summary>
    public bool MayDiffer(string symbol)
    {
        if (this._mayDefineAny || this._definedByProject.Contains(symbol))
        {
            return this._mayDefineAny || !this._fixedByProject.Contains(symbol);
        }

        var platform = PlatformSymbol.Match(symbol);
        return platform.Success ? !this._definedHere.Contains(platform.Groups["platform"].Value) : !FrameworkSymbol.IsMatch(symbol);
    }

    static SdkSymbols Read(Project project)
    {
        var elements = BuildFiles.Elements(project.FilePath);
        var definitions = Named(elements, DefineConstants).Select(element => element.Value).ToList();
        var targetFrameworks = project.Solution.Projects.Where(other => other.Id == project.Id || (project.FilePath is not null && other.FilePath == project.FilePath));
        return new SdkSymbols(
            [.. definitions.SelectMany(definition => definition.Split([';', ',', ' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries))],
            ProjectSymbols.SameInEveryConfiguration(elements, project.Solution.FilePath),
            [.. targetFrameworks.SelectMany(framework => framework.ParseOptions?.PreprocessorSymbolNames ?? [])],
            mayDefineAny: definitions.Exists(OtherValue.IsMatch) || Named(elements, "DisableImplicitFrameworkDefines").Any());
    }

    static IEnumerable<XElement> Named(List<XElement> elements, string name)
        => elements.Where(element => element.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
}
