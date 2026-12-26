namespace RiktigRefactor.CSharp.Tool;

/// <summary>A request of the shared protocol, however it was given: by command line flags, as JSON, or through MCP.</summary>
/// <param name="FileBaseDirectory">What the relative files of the locations are relative to.</param>
/// <param name="Options">Each option's value, by its name: a <see cref="bool"/>, a <see cref="string"/>, a list of strings, a <see cref="RequestedLocation"/> or a list of them.</param>
/// <param name="ReadsMarkers">Whether <see cref="SelectionMarkers"/> in the files give the locations, if there are any. Only the command line reads them.</param>
public record RefactoringRequest(
    string Refactoring,
    string Workspace,
    string FileBaseDirectory,
    RequestedLocation Location,
    IReadOnlyDictionary<string, object> Options,
    bool ReadsMarkers = false);
