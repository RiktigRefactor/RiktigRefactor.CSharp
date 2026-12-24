using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Where a location of a request is, after its pattern has been checked or has found it.</summary>
/// <param name="File">The full path of the file.</param>
/// <param name="RequestedFile">The file as the request wrote it, or null when it left it out.</param>
public record ResolvedLocation(string File, string? RequestedFile, Position Start, Position End)
{
    public string At => Format(this.Start);

    public string To => Format(this.End);

    static string Format(Position position) => $"{position.Line}:{position.Column}";
}
