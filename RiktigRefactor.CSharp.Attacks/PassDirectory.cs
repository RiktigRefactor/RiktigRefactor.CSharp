namespace RiktigRefactor.CSharp.Attacks;

/// <summary>The directory of one adversarial pass, which is outside the repo: the brief, the frozen tool, the programs and their verdicts.</summary>
public record PassDirectory(string Path)
{
    /// <summary>Gets the name that the pass's programs get in the corpus, as a prefix.</summary>
    public string Name => System.IO.Path.GetFileName(System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(Path)));

    public string Brief => System.IO.Path.Combine(Path, "brief.md");

    public string Specification => System.IO.Path.Combine(Path, "spec");

    public string Tool => System.IO.Path.Combine(Path, "tool");

    public string Checker => System.IO.Path.Combine(Path, "checker");

    public string Details => System.IO.Path.Combine(Path, "details");

    public string Verdicts(AttackedRefactoring refactoring) => System.IO.Path.Combine(Path, $"verdicts.{refactoring.Name}.txt");

    public string Programs(AttackedRefactoring refactoring) => System.IO.Path.Combine(Path, "corpus", refactoring.Name);

    /// <summary>The refactorings that have programs here, with the files of those whose name contains <paramref name="filter"/>.</summary>
    public IEnumerable<(AttackedRefactoring Refactoring, IReadOnlyList<string> Files)> FindPrograms(string filter = "")
        => AttackedRefactoring.All
            .Where(refactoring => Directory.Exists(Programs(refactoring)))
            .Select(refactoring => (refactoring, FilesIn(Programs(refactoring), filter)))
            .Where(found => found.Item2.Count > 0);

    static IReadOnlyList<string> FilesIn(string directory, string filter)
        => [.. Directory.EnumerateFiles(directory, "*.cs")
            .Where(file => System.IO.Path.GetFileNameWithoutExtension(file).Contains(filter, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)];
}
