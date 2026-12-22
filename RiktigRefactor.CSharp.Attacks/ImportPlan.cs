using System.Text.RegularExpressions;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>Which programs of a pass belong in the corpus, and why the others do not.</summary>
public partial class ImportPlan(string passName, string corpus, IReadOnlyCollection<string> limitations)
{
    static readonly TimeSpan LongestRun = TimeSpan.FromSeconds(60);

    readonly Dictionary<string, string> _additions = new(StringComparer.Ordinal);
    readonly List<AttackResult> _stillWrong = [];
    readonly List<string> _leftOut = [];
    readonly List<string> _hazardsRows = [];

    /// <summary>Gets the text of each file to add to the corpus.</summary>
    public IReadOnlyDictionary<string, string> Additions => this._additions;

    public IReadOnlyList<AttackResult> StillWrong => this._stillWrong;

    public IReadOnlyList<string> LeftOut => this._leftOut;

    /// <summary>Gets a row for each refactoring for the table of passes in <c>docs/hazards.md</c>, in the form that <see cref="PassHistory"/> reads.</summary>
    public IReadOnlyList<string> HazardsRows => this._hazardsRows;

    public async Task AddAsync(AttackedRefactoring refactoring, IReadOnlyList<string> files, CancellationToken cancellationToken)
    {
        var results = await new AttackRunner(refactoring, LongestRun, runsOriginalTwice: true).TryAllAsync(files, cancellationToken).ConfigureAwait(false);
        this._stillWrong.AddRange(results.Where(result => result is { Problem: not null, IsUnusableProgram: false } && !IsLimitation(result.Program, result.Attack)));
        this._hazardsRows.Add($"| {DateTime.Today:yyyy-MM-dd} | {results.Count(result => !result.IsUnusableProgram)}, by MODEL, on {refactoring.Title} only | FOUND. What held: HELD |");

        var target = Path.Combine(corpus, refactoring.Name);
        var known = Directory.Exists(target) ? Directory.EnumerateFiles(target, "*.cs").Select(file => Normalize(File.ReadAllText(file))).ToHashSet(StringComparer.Ordinal) : [];
        var unusable = results.Where(result => result.IsUnusableProgram).ToDictionary(result => result.Program, result => result.Verdict, StringComparer.Ordinal);
        foreach (var file in files)
        {
            var name = Path.GetFileNameWithoutExtension(file);
            var text = WithoutLimitations(name, await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false));
            if ((unusable.GetValueOrDefault(name) ?? FindReasonToLeaveOut(text, known)) is { } reason)
            {
                this._leftOut.Add($"  {refactoring.Name}/{name}: {reason}");
                continue;
            }

            this._additions[Path.Combine(target, $"{passName}-{name}.cs")] = text;
        }
    }

    static string? FindReasonToLeaveOut(string text, HashSet<string> known)
    {
        if (!AttackLine().IsMatch(text))
        {
            return "only has limitations";
        }

        return known.Add(Normalize(text)) ? null : "is in the corpus already";
    }

    static string Normalize(string text) => WhiteSpace().Replace(text, " ").Trim();

    string WithoutLimitations(string program, string text)
        => AttackLine().Replace(text, line => IsLimitation(program, line.Groups["id"].Value) ? string.Empty : line.Value);

    bool IsLimitation(string program, string attack) => limitations.Contains($"{program}/{attack}");

    [GeneratedRegex(@"^// ATTACK (?<id>\w+) .*\n", RegexOptions.Multiline)]
    private static partial Regex AttackLine();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}
