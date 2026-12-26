namespace RiktigRefactor.CSharp.Tool;

/// <summary>The workspace of a command that is given none.</summary>
public static class DefaultWorkspace
{
    /// <summary>The only solution of the directory, or its only project when it has no solution. A solution comes first because it can hold more projects that use the code.</summary>
    /// <exception cref="ArgumentException">There is none, or there are several.</exception>
    public static string FindIn(string directory)
    {
        var solutions = FilesWith(directory, ".sln", ".slnx");
        var candidates = solutions.Count > 0 ? solutions : FilesWith(directory, ".csproj");
        return candidates.Count switch
        {
            1 => candidates[0],
            0 => throw new ArgumentException($"`{directory}` has no .sln, .slnx or .csproj. Give the one to load with `--workspace`."),
            _ => throw new ArgumentException($"`{directory}` has several workspaces: {string.Join(", ", candidates.Select(Path.GetFileName))}. Give the one to load with `--workspace`."),
        };
    }

    // A pattern such as `*.sln` can find `App.slnx` too on Windows.
    static List<string> FilesWith(string directory, params string[] extensions)
        => [.. Directory.EnumerateFiles(directory).Where(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase)).Order(StringComparer.Ordinal)];
}
