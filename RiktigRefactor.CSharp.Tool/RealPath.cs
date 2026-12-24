namespace RiktigRefactor.CSharp.Tool;

/// <summary>Finds where a path leads when every symbolic link and Windows junction in it is followed, also those of its directories.</summary>
public static class RealPath
{
    const int MostLinks = 64;

    /// <summary>The path without links. What does not exist, such as a file to create, is kept as it is written.</summary>
    public static string Of(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var current = Path.GetPathRoot(fullPath)!;
        var remaining = new Stack<string>(PartsOf(fullPath).Reverse());
        var links = 0;
        while (remaining.TryPop(out var part))
        {
            if (part == "..")
            {
                current = Path.GetDirectoryName(current) ?? current;
                continue;
            }

            var next = Path.Combine(current, part);
            if (new FileInfo(next).LinkTarget is not { } target)
            {
                current = next;
                continue;
            }

            if (++links > MostLinks)
            {
                throw new IOException($"`{path}` goes through too many links.");
            }

            current = Path.IsPathRooted(target) ? Path.GetPathRoot(target)! : current;
            foreach (var targetPart in PartsOf(target).Reverse())
            {
                remaining.Push(targetPart);
            }
        }

        return current;
    }

    /// <summary>Whether the file or directory is under the directory, as the paths are written.</summary>
    public static bool IsInside(string directory, string path)
    {
        var relative = Path.GetRelativePath(directory, Path.GetFullPath(path));
        return !Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    static IEnumerable<string> PartsOf(string path)
        => path[Path.GetPathRoot(path)!.Length..].Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries).Where(part => part != ".");
}
