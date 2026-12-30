using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Code as a message quotes it: not longer than a reader needs to find it.</summary>
public static class ShortText
{
    const int Longest = 60;

    static readonly Regex WhiteSpace = new(@"\s+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    public static string Of(SyntaxNode node) => Of(node.ToString());

    public static string Of(string code)
    {
        var text = WhiteSpace.Replace(code.Trim(), " ");
        return text.Length <= Longest ? text : text[..Longest] + "...";
    }

    internal static string CutKeepingLineBreaks(SyntaxNode node)
    {
        var text = node.ToString().Trim();
        return CutAtSixty(text);
    }

    private static string CutAtSixty(string text) => text.Length <= 60 ? text : text[..60] + "...";

    internal static string Truncate(string text) => text.Length <= 60 ? text : text[..60] + "...";
}
