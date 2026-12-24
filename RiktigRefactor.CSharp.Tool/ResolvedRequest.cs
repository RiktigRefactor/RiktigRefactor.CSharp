namespace RiktigRefactor.CSharp.Tool;

/// <summary>A request whose locations have been found, from which a refactoring takes its arguments.</summary>
public record ResolvedRequest(
    string Workspace,
    ResolvedLocation Location,
    IReadOnlyDictionary<string, object> Options,
    IReadOnlyDictionary<string, IReadOnlyList<ResolvedLocation>> FurtherLocations)
{
    public string File => this.Location.File;

    public string At => this.Location.At;

    public string To => this.Location.To;

    public bool Flag(string name) => this.Options.GetValueOrDefault(name) is true;

    public string Text(string name) => (string)this.Options[name];

    public string? TextOrNull(string name) => (string?)this.Options.GetValueOrDefault(name);

    public IReadOnlyList<string> List(string name) => (IReadOnlyList<string>)this.Options[name];

    public IReadOnlyList<ResolvedLocation> Further(string name) => this.FurtherLocations.GetValueOrDefault(name) ?? [];
}
