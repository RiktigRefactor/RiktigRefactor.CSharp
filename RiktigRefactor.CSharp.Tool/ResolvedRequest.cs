namespace RiktigRefactor.CSharp.Tool;

/// <summary>A request whose locations have been found, from which a refactoring takes its arguments.</summary>
public record ResolvedRequest(
    string Workspace,
    ResolvedLocation Location,
    IReadOnlyDictionary<string, object> Options,
    IReadOnlyDictionary<string, IReadOnlyList<ResolvedLocation>> FurtherLocations)
{
    public string File => Location.File;

    public string At => Location.At;

    public string To => Location.To;

    public bool Flag(string name) => Options.GetValueOrDefault(name) is true;

    public string Text(string name) => (string)Options[name];

    public string? TextOrNull(string name) => (string?)Options.GetValueOrDefault(name);

    public IReadOnlyList<string> List(string name) => (IReadOnlyList<string>)Options[name];

    public IReadOnlyDictionary<string, string> Names(string name) => Options.GetValueOrDefault(name) as IReadOnlyDictionary<string, string> ?? new Dictionary<string, string>();

    public IReadOnlyList<ResolvedLocation> Further(string name) => FurtherLocations.GetValueOrDefault(name) ?? [];
}
