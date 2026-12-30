using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds identifiers in text that is not parsed, such as code in a disabled region.</summary>
public static class IdentifierText
{
    static readonly Regex Escape = new(@"\\(?:u([0-9a-fA-F]{4})|U([0-9a-fA-F]{8}))", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>Whether the text has the identifier, also when it is written with Unicode escapes or with formatting characters, which the compiler ignores.</summary>
    public static bool Mentions(string text, string identifier, StringComparison comparison = StringComparison.Ordinal)
    {
        var plain = string.Concat(Escape.Replace(text, Unescape).Where(character => char.GetUnicodeCategory(character) != UnicodeCategory.Format));
        for (var start = plain.IndexOf(identifier, comparison); start >= 0; start = plain.IndexOf(identifier, start + 1, comparison))
        {
            var end = start + identifier.Length;
            if ((start == 0 || !SyntaxFacts.IsIdentifierPartCharacter(plain[start - 1])) && (end == plain.Length || !SyntaxFacts.IsIdentifierPartCharacter(plain[end])))
            {
                return true;
            }
        }

        return false;
    }

    static string Unescape(Match match)
    {
        var code = int.Parse(match.Groups[1].Value + match.Groups[2].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return code is >= 0 and <= 0x10FFFF and not (>= 0xD800 and <= 0xDFFF) ? char.ConvertFromUtf32(code) : match.Value;
    }

    internal static bool IsIdentifierCharacter(char character) => char.IsLetterOrDigit(character) || character == '_';
}
