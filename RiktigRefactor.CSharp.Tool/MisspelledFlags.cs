using System.CommandLine;
using System.CommandLine.Invocation;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Suggests the flag that is meant by a shortened one, such as <c>--name</c> for <c>--new-name</c>, for which the parser suggests flags that look alike.</summary>
public static class MisspelledFlags
{
    public static void SuggestLongerNames(ParseResult parseResult, TextWriter standardError)
    {
        var flags = parseResult.CommandResult.Command.Options.Select(option => option.Name).ToList();
        var suggestions = parseResult.UnmatchedTokens.Where(token => token.StartsWith("--", StringComparison.Ordinal))
            .Select(token => (Token: token, Meant: flags.Where(flag => flag.EndsWith(token[1..], StringComparison.Ordinal)).ToList()))
            .Where(suggestion => suggestion.Meant.Count > 0)
            .ToList();
        if (suggestions.Count == 0)
        {
            return;
        }

        suggestions.ForEach(suggestion => standardError.WriteLine($"There is no option `{suggestion.Token}`. Did you mean {string.Join(" or ", suggestion.Meant.Select(flag => $"`{flag}`"))}?"));
        if (parseResult.Action is ParseErrorAction errorAction)
        {
            errorAction.ShowTypoCorrections = false;
        }
    }
}
