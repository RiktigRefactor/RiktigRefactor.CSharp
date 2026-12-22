namespace RiktigRefactor.CSharp.Tool;

/// <summary>A file that differs from the last commit, staged or not.</summary>
/// <param name="File">The full path.</param>
/// <param name="RelativePath">The path from the root of the repository.</param>
/// <param name="IsDeleted">True if the file is deleted, or renamed to another.</param>
/// <param name="IsUntracked">True if git does not track the file, nor ignores it.</param>
public record UncommittedChange(string File, string RelativePath, bool IsDeleted, bool IsUntracked);
