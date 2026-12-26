using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds the preprocessor symbols that the build files of a project define in the same way for every configuration, such as <c>&lt;DefineConstants&gt;$(DefineConstants);TASKS&lt;/DefineConstants&gt;</c> without a condition.
/// A target framework may make a difference, because each is loaded.
/// Configurations are those that the build files name, and `Debug` and `Release`. That a build is given `DefineConstants` as an option, which replaces what the files say, is not considered, as for the symbols of the SDK.
/// </summary>
public static class ProjectSymbols
{
    const string DefineConstants = "DefineConstants";

    static readonly char[] Separators = [';', ',', ' ', '\r', '\n', '\t'];

    static readonly Regex OfConfiguration = new(@"^\s*'\$\(Configuration\)(\|\$\(Platform\))?'\s*==\s*'(?<configuration>[^'|]+)(\|[^']*)?'\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <param name="elements">All elements of the build files.</param>
    public static HashSet<string> SameInEveryConfiguration(List<XElement> elements)
    {
        var definitions = elements.Where(element => element.Name.LocalName.Equals(DefineConstants, StringComparison.OrdinalIgnoreCase)).Select(Definition.Read).ToList();
        if (elements.Exists(BuildFiles.IsUnknownImport))
        {
            return [];
        }

        var configurations = Named(elements, "Configurations").SelectMany(element => element.Value.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
            .Concat(["Debug", "Release"])
            .Concat(definitions.Select(definition => definition.Configuration).OfType<string>())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. definitions.SelectMany(definition => definition.Symbols).Distinct(StringComparer.Ordinal).Where(symbol => IsSame(symbol, definitions, configurations))];
    }

    static bool IsSame(string symbol, List<Definition> definitions, HashSet<string> configurations)
    {
        // What neither defines the symbol nor replaces what was defined before makes no difference.
        var deciding = definitions.Where(definition => definition.Symbols.Contains(symbol) || !definition.KeepsOthers).ToList();
        if (deciding.TrueForAll(definition => definition.IsFixed))
        {
            // The SDK defines the name of the configuration, so a definition for one target framework leaves the others to it.
            return !IsNameOfConfiguration(symbol, configurations) || deciding.TrueForAll(definition => definition.HasNoCondition && definition.Symbols.Contains(symbol));
        }

        // As old project files do: a group for each configuration, all of which define it.
        return deciding.TrueForAll(definition => (definition.HasNoCondition || definition.Configuration is not null) && (definition.Symbols.Contains(symbol) || definition.HasNoCondition))
            && definitions.Where(definition => definition.Configuration is not null).All(definition => definition.Symbols.Contains(symbol))
            && deciding.Where(definition => definition.HasNoCondition).All(definition => definition.KeepsOthers || definition.Symbols.Contains(symbol))
            && configurations.All(configuration => definitions.Exists(definition => configuration.Equals(definition.Configuration, StringComparison.OrdinalIgnoreCase)));
    }

    static bool IsNameOfConfiguration(string symbol, HashSet<string> configurations)
        => symbol == "TRACE" || configurations.Any(configuration => symbol.Equals(configuration.Replace('-', '_').Replace('.', '_').Replace(' ', '_'), StringComparison.OrdinalIgnoreCase));

    static IEnumerable<XElement> Named(List<XElement> elements, string name)
        => elements.Where(element => element.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <param name="KeepsOthers">Whether it adds to what is defined before, instead of replacing it.</param>
    /// <param name="IsFixed">Whether only the target framework decides that it counts.</param>
    /// <param name="Configuration">The only configuration that it is for, or null.</param>
    record Definition(HashSet<string> Symbols, bool KeepsOthers, bool HasNoCondition, bool IsFixed, string? Configuration)
    {
        public static Definition Read(XElement element)
        {
            var isInTarget = element.Ancestors().Any(ancestor => ancestor.Name.LocalName is "Target");
            var isInChoose = element.Ancestors().Any(ancestor => ancestor.Name.LocalName is "Choose");
            var conditions = element.AncestorsAndSelf().Attributes("Condition").Select(condition => condition.Value).ToList();
            var names = ConditionalSourceFiles.TextsThatDecide(element).SelectMany(ConditionalSourceFiles.MentionedNames).Where(name => !name.Equals(DefineConstants, StringComparison.OrdinalIgnoreCase));
            var asksForConstants = conditions.Exists(condition => condition.Contains(DefineConstants, StringComparison.OrdinalIgnoreCase));
            return new Definition(
                [.. element.Value.Split(Separators, StringSplitOptions.RemoveEmptyEntries)],
                element.Value.Contains($"$({DefineConstants})", StringComparison.OrdinalIgnoreCase),
                HasNoCondition: conditions.Count == 0 && !isInTarget && !isInChoose,
                IsFixed: !isInTarget && !asksForConstants && names.All(ConditionalSourceFiles.IsFixed) && !conditions.Exists(condition => condition.Contains("Exists", StringComparison.OrdinalIgnoreCase)),
                !isInTarget && !isInChoose && conditions is [var only] && OfConfiguration.Match(only) is { Success: true } match ? match.Groups["configuration"].Value : null);
        }
    }
}
