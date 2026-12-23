using System.Text.RegularExpressions;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>What earlier passes tried without finding anything, read from the table in <c>docs/hazards.md</c>.</summary>
public static partial class PassHistory
{
    static readonly IReadOnlyList<string> CoreTitles =
        [AttackedRefactoring.Rename.Title, AttackedRefactoring.ExtractIife.Title, AttackedRefactoring.ExtractMethod.Title, AttackedRefactoring.MoveStaticMember.Title];

    /// <returns>One Markdown list item for each pass on <paramref name="title"/> that recorded what held, the latest first.</returns>
    public static string WhatHeld(string hazardsDocument, string title)
    {
        var items = Row().Matches(hazardsDocument.ReplaceLineEndings("\n"))
            .Where(row => row.Groups["only"] is not { Success: true, Value: var only } || only == title)
            .Where(row => !row.Value.Contains("on all four core refactorings", StringComparison.Ordinal) || CoreTitles.Contains(title, StringComparer.Ordinal))
            .Select(row => $"- {row.Groups["date"].Value}: {row.Groups["held"].Value}")
            .Reverse();
        return string.Join('\n', items.DefaultIfEmpty("- Nothing is recorded."));
    }

    [GeneratedRegex(@"^\| (?<date>\d{4}-\d\d-\d\d) \| [^|]*?(?:, on (?<only>[^|]+?) only)? \| .*?What held: (?<held>.*) \|$", RegexOptions.Multiline)]
    private static partial Regex Row();
}
