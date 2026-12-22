using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Tells which uncommitted changes can make a commit compile to something else than the files on disk, which are what the refactoring was checked with.</summary>
public class BuildInputs
{
    /// <summary>Files that the build reads without the loaded workspace telling so. Any such file in the repository counts.</summary>
    static readonly string[] BuildFileEndings = [".props", ".targets", ".projitems", ".rsp", ".resx", ".editorconfig", ".globalconfig", "global.json", "nuget.config", "packages.lock.json"];

    static readonly string[] SourceFileEndings = [".cs", ".csproj"];

    readonly HashSet<string> _loaded;

    /// <param name="workspace">The solution or project file that <paramref name="solution"/> was loaded from.</param>
    public BuildInputs(Solution solution, string workspace)
    {
        var documents = solution.Projects.SelectMany(project => project.Documents.Concat(project.AdditionalDocuments).Concat(project.AnalyzerConfigDocuments)).Select(document => document.FilePath);
        var projects = solution.Projects.Select(project => project.FilePath);
        var references = solution.Projects.SelectMany(project => project.MetadataReferences).OfType<PortableExecutableReference>().Select(reference => reference.FilePath);
        this._loaded = documents.Concat(projects).Concat(references).Append(workspace).OfType<string>().Select(Path.GetFullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// True if the build of the loaded workspace, or that of the last commit, may read the file.
    /// A deleted source file is not loaded, but the last commit still compiles it.
    /// </summary>
    public bool MayInclude(UncommittedChange change)
    {
        if (change.IsUntracked && IsInObjDirectory(change.File))
        {
            return false;
        }

        return this._loaded.Contains(change.File)
            || HasEnding(change.File, BuildFileEndings)
            || (change.IsDeleted && HasEnding(change.File, SourceFileEndings))
            || HoldsLoadedFile(change.File);
    }

    /// <summary>Git reports a submodule, or a repository inside the repository, as one directory.</summary>
    bool HoldsLoadedFile(string path)
        => Directory.Exists(path) && this._loaded.Any(file => file.StartsWith(Path.TrimEndingDirectorySeparator(path) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    /// <summary>The build writes these files again, so without a `.gitignore` they are untracked in every working tree.</summary>
    static bool IsInObjDirectory(string file) => file.Split(Path.DirectorySeparatorChar).Contains("obj", StringComparer.OrdinalIgnoreCase);

    static bool HasEnding(string file, string[] endings) => endings.Any(ending => file.EndsWith(ending, StringComparison.OrdinalIgnoreCase));
}
