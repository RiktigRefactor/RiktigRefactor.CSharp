using System.Globalization;
using System.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Writes the options of a request as the JSON of the <c>Refactor:</c> trailer: sorted keys, no spaces, and only the escapes that JSON requires.</summary>
public static class TrailerOptions
{
    /// <param name="options">Options as <see cref="RefactoringRequest.Options"/> holds them.</param>
    public static string ToJson(IReadOnlyDictionary<string, object> options)
        => Object(options.Select(option => (option.Key, (object?)option.Value)));

    static string Value(object value)
        => value switch
        {
            bool flag => flag ? "true" : "false",
            int number => number.ToString(CultureInfo.InvariantCulture),
            string text => Text(text),
            Position position => Object([("line", position.Line), ("column", position.Column)]),
            IReadOnlyDictionary<string, string> names => Object(names.Select(name => (name.Key, (object?)name.Value))),
            RequestedLocation location => Object([("file", location.File), ("start", location.Start), ("end", location.End), ("selectionPattern", location.SelectionPattern)]),
            IEnumerable<object> items => $"[{string.Join(',', items.Select(Value))}]",
            _ => throw new ArgumentException($"An option can't be a {value.GetType().Name}."),
        };

    /// <summary>A member without a value is one that the request did not give, so it is left out.</summary>
    static string Object(IEnumerable<(string Name, object? Value)> members)
    {
        var written = members.Where(member => member.Value is not null).OrderBy(member => member.Name, StringComparer.Ordinal).Select(member => $"{Text(member.Name)}:{Value(member.Value!)}");
        return $"{{{string.Join(',', written)}}}";
    }

    // System.Text.Json escapes more than JSON requires with every encoder, such as characters outside the Basic Multilingual Plane.
    static string Text(string text)
    {
        var json = new StringBuilder("\"");
        foreach (var character in text)
        {
            json.Append(Character(character));
        }

        return json.Append('"').ToString();
    }

    static string Character(char character)
        => character switch
        {
            '"' => "\\\"",
            '\\' => @"\\",
            '\b' => @"\b",
            '\t' => @"\t",
            '\n' => @"\n",
            '\f' => @"\f",
            '\r' => @"\r",
            < ' ' => $"\\u{(int)character:x4}",
            _ => character.ToString(),
        };
}
