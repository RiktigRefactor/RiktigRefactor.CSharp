using System.Text;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>A document that is not in the original solution, written by <paramref name="Pieces"/> and added to the project of <paramref name="Id"/>.</summary>
/// <param name="Encoding">The encoding to write the file with, or null for UTF-8 without a byte order mark.</param>
public record CreatedDocument(DocumentId Id, string Name, IReadOnlyList<string> Folders, string? FilePath, Encoding? Encoding, IReadOnlyList<SourcePiece> Pieces);
