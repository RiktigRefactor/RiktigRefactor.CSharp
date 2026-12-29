using System.Text.RegularExpressions;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>
/// Recognizes the comments that linters, editors and other tools read, anywhere in a comment, as in <c>// why // NOSONAR</c>.
/// <c>docs/change-comment.md</c> lists them for users, with a source for each, and a test compares it with this list.
/// </summary>
public static class CommentsOfTools
{
    const string Sign = @"/[/*]\s*";

    static readonly (string Tool, Regex Pattern)[] Patterns =
    [
        ("ReSharper or Rider", Pattern($@"{Sign}(?:ReSharper\s+(?:disable|restore|enable)|noinspection|@formatter:(?:on|off))\b")),
        ("a linter", Pattern($@"/[/*]lint\s+[-+!]|//-V(?:\d|::)|//V_EXCLUDE_PATH\b|{Sign}skipcq\b|<copyright\s")),
        ("a formatter", Pattern($@"{Sign}(?:csharpier-ignore\b|clang-format\s+(?:on|off)\b)")),
        ("a security scanner", Pattern($@"\bNOSONAR\b|\bnosemgrep\b|\bDevSkim:\s*ignore\b|\bgitleaks:allow\b|\bpragma:\s*allowlist\b|{Sign}(?:lgtm|codeql)\s*\[|\[SuppressMessage\(")),
        ("a spelling checker", Pattern(@"\b(?:cspell|spell-?checker)\s*:|\bcodespell:ignore\b")),
        ("a mutation tester", Pattern($@"{Sign}Stryker\s+(?:disable|restore)\b")),
        ("a coverage tool", Pattern($@"{Sign}ncrunch:")),
        ("a documentation tool", Pattern($@"{Sign}(?:begin-snippet\b|end-snippet\b|</?snippet)")),
        ("a license scanner", Pattern(@"\bSPDX-[A-Z]")),
        ("an editor", Pattern($@"{Sign}(?:lang(?:uage)?\s*=|#(?:end)?region\b|vim?:\s*(?:set?\b|\w+=)|-\*-.*-\*-)")),
    ];

    public static IEnumerable<string> Tools => Patterns.Select(tool => tool.Tool);

    public static string? ToolThatReads(string comment)
        => Patterns.Where(tool => tool.Pattern.IsMatch(comment)).Select(tool => tool.Tool).FirstOrDefault();

    static Regex Pattern(string pattern) => new(pattern, RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
}
