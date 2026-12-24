using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Where a location of a request is, after its pattern has been checked or has found it.</summary>
/// <param name="File">The full path of the file.</param>
public record ResolvedLocation(string File, Position Start, Position End)
{
    public string At => Format(Start);

    public string To => Format(End);

    static string Format(Position position) => $"{position.Line}:{position.Column}";
}
