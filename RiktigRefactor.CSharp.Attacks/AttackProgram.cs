using System.Text.RegularExpressions;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>
/// A program of the corpus, with the attacks to try on it: places where a refactoring might change what the program does.
/// The format is described in <c>docs/corpus.md</c>.
/// </summary>
public partial record AttackProgram(string Name, IReadOnlyDictionary<string, string> Files, IReadOnlyList<Attack> Attacks)
{
    const string MainFile = "Program.cs";

    public static AttackProgram Parse(string name, string text)
    {
        var headers = AttackHeader().Matches(text);
        var positions = new Dictionary<string, Selection>(StringComparer.Ordinal);
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (file, content) in SplitFiles(AttackHeader().Replace(text, string.Empty)))
        {
            files[file] = StripMarkers(file, content, positions);
        }

        var attacks = headers.Select(header => new Attack(
            header.Groups["id"].Value,
            positions.TryGetValue(header.Groups["id"].Value, out var place)
                ? place
                : throw new InvalidOperationException($"{name}: no marker for attack {header.Groups["id"].Value}."),
            header.Groups["argument"].Value,
            [.. header.Groups["option"].Captures.Select(option => option.Value)],
            positions));
        return new AttackProgram(name, files, [.. attacks]);
    }

    static IEnumerable<(string File, string Content)> SplitFiles(string text)
    {
        var separators = FileSeparator().Matches(text);
        var main = separators.Count == 0 ? text : text[..separators[0].Index];
        if (!string.IsNullOrWhiteSpace(main))
        {
            yield return (MainFile, main);
        }

        for (var i = 0; i < separators.Count; i++)
        {
            var start = separators[i].Index + separators[i].Length;
            var end = i + 1 < separators.Count ? separators[i + 1].Index : text.Length;
            yield return (separators[i].Groups["file"].Value, text[start..end]);
        }
    }

    static string StripMarkers(string file, string content, Dictionary<string, Selection> positions)
    {
        var removed = 0;
        foreach (Match marker in Marker().Matches(content))
        {
            var id = marker.Groups["id"].Value;
            var offset = marker.Index - removed;
            removed += marker.Length;
            positions[id] = marker.Groups["kind"].Value == "]"
                ? positions[id] with { End = offset }
                : new Selection(file, offset, offset);
        }

        return Marker().Replace(content, string.Empty);
    }

    [GeneratedRegex(@"^// ATTACK (?<id>\w+) (?<argument>\S+)(?: (?<option>--\S+))*\r?\n", RegexOptions.Multiline)]
    private static partial Regex AttackHeader();

    [GeneratedRegex(@"^//// FILE (?<file>\S+)\r?\n", RegexOptions.Multiline)]
    private static partial Regex FileSeparator();

    [GeneratedRegex(@"/\*(?<kind>[\[\]@])(?<id>\w+)\*/")]
    private static partial Regex Marker();
}
