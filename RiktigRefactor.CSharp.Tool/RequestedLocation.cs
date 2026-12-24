using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>A location as a request gives it: positions, a pattern that checks them, or a pattern alone.</summary>
/// <param name="File">The file, or null for a further location in the file of the main one.</param>
public record RequestedLocation(string? File, Position? Start, Position? End, string? SelectionPattern);
