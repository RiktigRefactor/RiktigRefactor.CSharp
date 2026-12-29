using System.Text.Json;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Reads a request of the shared protocol from JSON, rejecting anything that it does not have.</summary>
public static class RequestParser
{
    /// <summary>Reads a whole request: <c>refactoring</c>, <c>workspace</c>, <c>location</c> and <c>options</c>.</summary>
    /// <exception cref="ArgumentException">The request is a mistake.</exception>
    public static RefactoringRequest Parse(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return Parse(document.RootElement);
        }
        catch (JsonException exception)
        {
            throw new ArgumentException($"The request is not JSON: {exception.Message}", exception);
        }
    }

    /// <param name="defaultWorkspace">The workspace of a request that has none, or null if it must have one.</param>
    /// <exception cref="ArgumentException">The request is a mistake.</exception>
    public static RefactoringRequest Parse(JsonElement request, string? defaultWorkspace = null)
    {
        var members = Members(request, "The request", "refactoring", "workspace", "location", "options");
        var name = Text(Required(members, "refactoring", "The request"), "refactoring");
        var definition = RefactoringCatalog.Find(name) ?? throw new ArgumentException($"There is no refactoring `{name}`.");
        return Parse(definition, members, defaultWorkspace);
    }

    /// <summary>Reads the members of a request for <paramref name="definition"/>.</summary>
    /// <exception cref="ArgumentException">The request is a mistake.</exception>
    public static RefactoringRequest Parse(RefactoringDefinition definition, IReadOnlyDictionary<string, JsonElement> members, string? defaultWorkspace = null)
    {
        var workspace = Path.GetFullPath(defaultWorkspace is not null && !members.ContainsKey("workspace") ? defaultWorkspace : Text(Required(members, "workspace", "The request"), "workspace"));
        var location = Location(Required(members, "location", "The request"), "location");
        var options = new Dictionary<string, object>(StringComparer.Ordinal);
        if (members.TryGetValue("options", out var given))
        {
            foreach (var (name, value) in Members(given, "options", [.. definition.AllOptions.Select(option => option.Name)]))
            {
                var option = definition.AllOptions.Single(candidate => candidate.Name == name);
                options[name] = Value(option, value);
            }
        }

        return new RefactoringRequest(definition.Name, workspace, RefactoringCommand.WorkspaceRootOf(workspace), location, options);
    }

    /// <summary>MCP tools require every location to have a <c>selectionPattern</c>.</summary>
    /// <exception cref="ArgumentException">A location has none.</exception>
    public static void RequireSelectionPatterns(RefactoringRequest request)
    {
        var further = request.Options.Values.OfType<IReadOnlyList<RequestedLocation>>().SelectMany(locations => locations);
        var all = further.Concat(request.Options.Values.OfType<RequestedLocation>()).Append(request.Location);
        if (all.Any(location => location.SelectionPattern is null))
        {
            throw new ArgumentException("Every location needs a `selectionPattern`.");
        }
    }

    /// <summary>The members of an object, none of which may be other than <paramref name="allowed"/>.</summary>
    /// <exception cref="ArgumentException">It is not an object, or has another member.</exception>
    public static IReadOnlyDictionary<string, JsonElement> Members(JsonElement element, string what, params string[] allowed)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException($"{what} must be an object.");
        }

        var members = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var member in element.EnumerateObject())
        {
            if (!allowed.Contains(member.Name))
            {
                throw new ArgumentException($"{what} has no property `{member.Name}`. It has: {string.Join(", ", allowed)}.");
            }

            members[member.Name] = member.Value;
        }

        return members;
    }

    /// <exception cref="ArgumentException">It is not a boolean.</exception>
    public static bool Boolean(JsonElement element, string name)
        => element.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? element.GetBoolean()
            : throw new ArgumentException($"`{name}` must be true or false.");

    static JsonElement Required(IReadOnlyDictionary<string, JsonElement> members, string name, string what)
        => members.TryGetValue(name, out var value) ? value : throw new ArgumentException($"{what} needs `{name}`.");

    static string Text(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.String && element.GetString() is { Length: > 0 } text
            ? text
            : throw new ArgumentException($"`{name}` must be a string that is not empty.");

    static object Value(RefactoringOption option, JsonElement value)
        => option.Kind switch
        {
            OptionKind.Boolean => Boolean(value, option.Name),
            OptionKind.Text => Text(value, option.Name),
            OptionKind.LongText => value.ValueKind == JsonValueKind.String ? value.GetString()! : throw new ArgumentException($"`{option.Name}` must be a string."),
            OptionKind.TextList => (IReadOnlyList<string>)[.. Items(value, option.Name).Select(item => Text(item, option.Name))],
            OptionKind.Location => Location(value, option.Name),
            OptionKind.Names => Names(value, option.Name),
            _ => (IReadOnlyList<RequestedLocation>)[.. Items(value, option.Name).Select(item => Location(item, option.Name))],
        };

    static Dictionary<string, string> Names(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.EnumerateObject().Any()
            ? element.EnumerateObject().ToDictionary(member => member.Name, member => Text(member.Value, member.Name), StringComparer.Ordinal)
            : throw new ArgumentException($"`{name}` must be an object that is not empty.");

    static List<JsonElement> Items(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Array && element.GetArrayLength() > 0
            ? [.. element.EnumerateArray()]
            : throw new ArgumentException($"`{name}` must be an array that is not empty.");

    static RequestedLocation Location(JsonElement element, string name)
    {
        var members = Members(element, $"`{name}`", "file", "start", "end", "selectionPattern");
        return new RequestedLocation(
            members.TryGetValue("file", out var file) ? Text(file, "file") : null,
            members.TryGetValue("start", out var start) ? ParsePosition(start, "start") : null,
            members.TryGetValue("end", out var end) ? ParsePosition(end, "end") : null,
            members.TryGetValue("selectionPattern", out var pattern) ? Text(pattern, "selectionPattern") : null);
    }

    static Position ParsePosition(JsonElement element, string name)
    {
        var members = Members(element, $"`{name}`", "line", "column");
        return new Position(Number(Required(members, "line", name), "line"), Number(Required(members, "column", name), "column"));
    }

    static int Number(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var number) && number > 0
            ? number
            : throw new ArgumentException($"`{name}` must be a whole number of at least 1.");
}
