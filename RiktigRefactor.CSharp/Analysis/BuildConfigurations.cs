using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>The configurations and platforms that the build files of a project and the loaded solution name, and those that every project has.</summary>
public class BuildConfigurations
{
    static readonly char[] Separators = [';', ',', ' ', '\r', '\n', '\t'];

    static readonly Regex Comparison = new(
        @"'\s*(?<left>\$\(Configuration\)\|\$\(Platform\)|\$\(Configuration\)|\$\(Platform\))\s*'\s*(==|!=)\s*'(?<right>[^'$@%]*)'",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    static readonly Regex OfProjectInSolution = new(@"^\s*\{[^}]+\}\.[^=]+\.(ActiveCfg|Build\.0)\s*=\s*(?<pair>.+?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    readonly HashSet<string> _platforms = new(StringComparer.OrdinalIgnoreCase) { "AnyCPU" };

    /// <summary>Gets the names of the configurations.</summary>
    public HashSet<string> Names { get; } = new(StringComparer.OrdinalIgnoreCase) { "Debug", "Release" };

    /// <summary>Gets a value indicating whether every name could be read.</summary>
    public bool IsComplete { get; private set; } = true;

    /// <summary>Gets every configuration with every platform.</summary>
    public IEnumerable<(string Configuration, string Platform)> All => Names.SelectMany(name => this._platforms.Select(platform => (name, platform)));

    /// <param name="elements">All elements of the build files.</param>
    /// <param name="solutionPath">The solution that is loaded, or null if a project is.</param>
    public static BuildConfigurations Read(List<XElement> elements, string? solutionPath)
    {
        var configurations = new BuildConfigurations();
        foreach (var element in elements)
        {
            if (element.Attribute("Condition") is { } condition)
            {
                configurations.AddFromCondition(condition.Value);
            }

            switch (element.Name.LocalName.ToUpperInvariant())
            {
                case "CONFIGURATION" or "CONFIGURATIONS":
                    configurations.AddList(configurations.Names, element.Value);
                    break;
                case "PLATFORM" or "PLATFORMS":
                    configurations.AddList(configurations._platforms, element.Value);
                    break;
            }
        }

        if (solutionPath is not null)
        {
            configurations.AddFromSolution(solutionPath);
        }

        return configurations;
    }

    /// <summary>Reads a condition that is one comparison of the configuration, of the platform, or of both with `|` between them, for equality.</summary>
    /// <returns>What it asks for, where null stands for any; or null if it is anything else.</returns>
    public static (string? Configuration, string? Platform)? ReadCondition(string condition)
    {
        var match = Comparison.Match(condition);
        if (!match.Success || match.Value != condition.Trim() || match.Groups[1].Value != "==")
        {
            return null;
        }

        var parts = match.Groups["right"].Value.Split('|', StringSplitOptions.TrimEntries);
        return (match.Groups["left"].Value.Contains('|', StringComparison.Ordinal), parts) switch
        {
            (true, [{ Length: > 0 } configuration, { Length: > 0 } platform]) => (configuration, platform),
            (false, [{ Length: > 0 } only]) => match.Groups["left"].Value.Contains("Platform", StringComparison.OrdinalIgnoreCase) ? (null, only) : (only, null),
            _ => null,
        };
    }

    void AddFromCondition(string condition)
    {
        foreach (var match in Comparison.Matches(condition).Cast<Match>())
        {
            var (left, right) = (match.Groups["left"].Value, match.Groups["right"].Value);
            if (left.Contains('|', StringComparison.Ordinal))
            {
                AddPair(right);
            }
            else
            {
                Add(left.Contains("Platform", StringComparison.OrdinalIgnoreCase) ? this._platforms : Names, right);
            }
        }

        var rest = Comparison.Replace(condition, string.Empty);
        IsComplete &= !rest.Contains("$(Configuration", StringComparison.OrdinalIgnoreCase) && !rest.Contains("$(Platform)", StringComparison.OrdinalIgnoreCase) && !rest.Contains("$(Platform.", StringComparison.OrdinalIgnoreCase);
    }

    void AddList(HashSet<string> names, string list)
    {
        foreach (var name in list.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (name.Equals("$(Configurations)", StringComparison.OrdinalIgnoreCase) || name.Equals("$(Platforms)", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            Add(names, name);
        }
    }

    void AddPair(string pair)
    {
        if (pair.Split('|') is [var configuration, var platform])
        {
            Add(Names, configuration);
            Add(this._platforms, platform);
        }
        else
        {
            IsComplete &= string.IsNullOrWhiteSpace(pair);
        }
    }

    void Add(HashSet<string> names, string name)
    {
        IsComplete &= !name.Contains('(', StringComparison.Ordinal);
        var trimmed = name.Trim();
        if (trimmed.Length > 0 && trimmed != "*")
        {
            names.Add(trimmed.Equals("Any CPU", StringComparison.OrdinalIgnoreCase) ? "AnyCPU" : trimmed);
        }
    }

    void AddFromSolution(string path)
    {
        try
        {
            switch (Path.GetExtension(path).ToUpperInvariant())
            {
                case ".SLN":
                    foreach (var match in OfProjectInSolution.Matches(File.ReadAllText(path)).Cast<Match>())
                    {
                        AddPair(match.Groups["pair"].Value);
                    }

                    break;
                case ".SLNX":
                    AddFromXml(XDocument.Load(path));
                    break;
                default:
                    IsComplete = false;
                    break;
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or XmlException)
        {
            IsComplete = false;
        }
    }

    /// <summary>The solution's own names count too, since a project has them unless a rule gives it another.</summary>
    void AddFromXml(XDocument solution)
    {
        foreach (var element in solution.Descendants().Where(element => element.Name.LocalName is "BuildType" or "Platform"))
        {
            Add(element.Name.LocalName == "Platform" ? this._platforms : Names, (element.Attribute("Name") ?? element.Attribute("Project"))?.Value ?? string.Empty);
        }
    }
}
