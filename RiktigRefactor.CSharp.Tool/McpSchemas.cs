using System.Text.Json;
using System.Text.Json.Nodes;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The input schemas of the MCP tools, which list every property and forbid others.</summary>
public static class McpSchemas
{
    /// <summary>The words that the specification gives for every <c>selectionPattern</c>.</summary>
    public const string SelectionPatternDescription =
        """
        It is important to specify accurately the thing to be refactored: serious mistakes have been made by getting this wrong.
        A wrong location can still succeed, preserving behavior while changing the wrong code.
        Line and column numbers are easy to get wrong.
        In `selectionPattern`, give a regex for the code you intend to change: the whole identifier or keyword for a cursor, or the whole selection for a range.
        Write it from what you mean to change, not by reading back what is at your line and column, or it checks nothing.
        To say which occurrence you mean, include the surrounding code and put a group around the target, as in `var (count) = 0;`.
        Prefer to leave out the line and column: with a group around the target, the tool finds it, and refuses unless the regex matches exactly one place in the file.
        If you do give the line and column, they point at the target, not at the surrounding code.
        Use only one capturing group; write any others as `(?:…)`.
        Escape regex characters such as `(`, `.` and `[`.
        If the call is refused for a mismatch, correct the line and column or leave them out; do not loosen the regex to something like `.*`.
        It is a .NET regular expression with the Singleline and Multiline options; `\A` and `\z` are the start and end of the file.
        """;

    public static JsonElement ForRefactoring(RefactoringDefinition definition)
    {
        var options = new JsonObject();
        foreach (var option in definition.AllOptions)
        {
            options[option.Name] = ForOption(option);
        }

        string[] requiredOptions = [.. definition.Options.Where(option => option.IsRequired).Select(option => option.Name)];
        var cursorOrRange = definition.Location == LocationKind.Cursor ? "A cursor." : "A range.";
        var properties = new JsonObject
        {
            ["workspace"] = Text("The absolute path of the .sln, .slnx or .csproj."),
            ["location"] = Location($"{cursorOrRange} {definition.LocationMustCover}", "file", "selectionPattern"),
            ["options"] = ObjectSchema(options, requiredOptions),
            ["apply"] = Boolean("Write the changes to disk. By default false: nothing is written."),
        };
        string[] required = requiredOptions.Length > 0 ? ["workspace", "location", "options"] : ["workspace", "location"];
        return ToElement(ObjectSchema(properties, required));
    }

    /// <summary>The options of an action are those of its refactoring, whose own tool lists them.</summary>
    public static JsonElement ForBatch()
    {
        var action = ObjectSchema(
            new JsonObject
            {
                ["refactoring"] = new JsonObject { ["type"] = "string", ["enum"] = new JsonArray([.. RefactoringCatalog.All.Select(definition => (JsonNode)definition.Name)]), ["description"] = "The refactoring." },
                ["location"] = Location("The cursor or range of the refactoring, as in its own tool.", "file", "selectionPattern"),
                ["options"] = new JsonObject { ["type"] = "object", ["description"] = "The options of the refactoring, as in its own tool." },
            },
            ["refactoring", "location"]);
        var properties = new JsonObject
        {
            ["workspace"] = Text("The absolute path of the .sln, .slnx or .csproj."),
            ["actions"] = List(action, "The refactorings, in any order. When two conflict, the later one is refused."),
            ["bestEffort"] = Boolean("Apply the actions that succeed without conflict, even if others are refused. By default false."),
            ["apply"] = Boolean("Write the changes to disk. By default false: nothing is written."),
        };
        return ToElement(ObjectSchema(properties, ["workspace", "actions"]));
    }

    public static JsonElement ForExplainRefusal()
        => ToElement(ObjectSchema(new JsonObject { ["code"] = Text("The code of a refusal or a warning, from a result.") }, ["code"]));

    public static JsonElement ForNothing() => ToElement(ObjectSchema([], []));

    static JsonElement ToElement(JsonObject schema)
    {
        using var document = JsonDocument.Parse(schema.ToJsonString());
        return document.RootElement.Clone();
    }

    static JsonObject ForOption(RefactoringOption option)
        => option.Kind switch
        {
            OptionKind.Boolean => Boolean(option.Description),
            OptionKind.Text => Text(option.Description),
            OptionKind.LongText => new JsonObject { ["type"] = "string", ["description"] = option.Description },
            OptionKind.Names => new JsonObject { ["type"] = "object", ["additionalProperties"] = Text("The new name."), ["minProperties"] = 1, ["description"] = option.Description },
            OptionKind.TextList => List(Text("A name."), option.Description),
            OptionKind.Location => Location($"{option.Description} Its file defaults to that of `location`.", "selectionPattern"),
            _ => List(Location("One occurrence. Its file defaults to that of `location`.", "selectionPattern"), option.Description),
        };

    static JsonObject ObjectSchema(JsonObject properties, IReadOnlyList<string> required)
        => new()
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = new JsonArray([.. required.Select(name => (JsonNode)name)]),
            ["additionalProperties"] = false,
        };

    static JsonObject Boolean(string description) => new() { ["type"] = "boolean", ["description"] = description };

    static JsonObject Text(string description) => new() { ["type"] = "string", ["minLength"] = 1, ["description"] = description };

    static JsonObject List(JsonObject items, string description)
        => new() { ["type"] = "array", ["items"] = items, ["minItems"] = 1, ["description"] = description };

    static JsonObject Location(string description, params string[] required)
    {
        var properties = new JsonObject
        {
            ["file"] = Text("The file, relative to the workspace's directory (`workspaceRoot` in results), or absolute."),
            ["selectionPattern"] = Text(SelectionPatternDescription),
            ["start"] = Position("Where the selection starts, or the cursor. Optional."),
            ["end"] = Position("Just after the selection. Only for a range, together with `start`."),
        };
        var schema = ObjectSchema(properties, required);
        schema["description"] = description;
        return schema;
    }

    static JsonObject Position(string description)
    {
        var properties = new JsonObject
        {
            ["line"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1, ["description"] = "1-based line." },
            ["column"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1, ["description"] = "1-based column, counted in Unicode scalar values." },
        };
        var schema = ObjectSchema(properties, ["line", "column"]);
        schema["description"] = description;
        return schema;
    }
}
