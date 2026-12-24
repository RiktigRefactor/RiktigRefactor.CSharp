using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>
/// Refactors code that several projects compile, such as a project with several target frameworks, which is loaded as a project for each, when the change can reach other files.
/// </summary>
/// <remarks>
/// A file has a copy in each project that compiles it, and a refactoring changes the copies that belong to one meaning of the code: those of one project, and of the projects that use it.
/// So the refactoring runs once for each project that compiles the file with the cursor, each time on the result of the last, with every copy treated as a file of its own.
/// Each run checks its change in the whole solution, so each keeps the behavior of every project, and so do all together.
/// Only the text that all copies of a file share can be written, so the result is refused unless they end up the same.
/// </remarks>
public static class EveryCopy
{
    /// <param name="documentIds">The documents that the refactoring starts from. If one of them has copies, so must the others, in the same projects.</param>
    /// <param name="refactor">Refactors a solution in which no two documents have the same path, starting from the given documents.</param>
    public static async Task<RefactoringResult> RefactorAsync(Solution solution, IReadOnlyList<DocumentId> documentIds, Func<Solution, IReadOnlyList<DocumentId>, Task<RefactoringResult>> refactor, CancellationToken cancellationToken)
    {
        var paths = SharedPaths(solution);
        if (paths.Count == 0)
        {
            return await refactor(solution, documentIds).ConfigureAwait(false);
        }

        if (StartingPoints(solution, documentIds) is not { } startingPoints)
        {
            return RefactoringResult.Refuse(RefusalCodes.BindingWouldChange, "The files are shared by different projects, so what one of them means to the other can't be compared in each.");
        }

        var separated = Separate(solution, paths);
        var current = separated;
        var results = new List<RefactoringResult>();
        foreach (var start in startingPoints)
        {
            if (results.Count > 0 && await IsChangedAsync(separated, current, start, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var result = await refactor(current, start).ConfigureAwait(false);
            if (result.Status != RefactoringStatus.Success)
            {
                return WithSharedPaths(result);
            }

            results.Add(result);
            current = result.NewSolution!;
        }

        return await CombineAsync(solution, current, results, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The paths that several documents have.</summary>
    static HashSet<string> SharedPaths(Solution solution)
        => solution.Projects.SelectMany(project => project.Documents)
            .Select(document => document.FilePath)
            .OfType<string>()
            .GroupBy(path => path, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.Ordinal);

    /// <returns>For each project that compiles the first document, the copies there of all documents; null if one of the others is not there.</returns>
    static List<DocumentId[]>? StartingPoints(Solution solution, IReadOnlyList<DocumentId> documentIds)
    {
        var copies = documentIds.Select(document => CopiesOf(solution, document)).ToList();
        if (copies.TrueForAll(of => of.Length == 1))
        {
            return [[.. documentIds]];
        }

        var startingPoints = new List<DocumentId[]>();
        foreach (var project in copies[0].Select(copy => copy.ProjectId))
        {
            var inProject = copies.Select(of => of.FirstOrDefault(copy => copy.ProjectId == project)).ToList();
            if (inProject.Contains(null))
            {
                return null;
            }

            startingPoints.Add([.. inProject.Select(copy => copy!)]);
        }

        return copies.TrueForAll(of => of.Length == startingPoints.Count) ? startingPoints : null;
    }

    static DocumentId[] CopiesOf(Solution solution, DocumentId documentId)
        => solution.GetDocument(documentId) is { } document
            ? [documentId, .. document.GetLinkedDocumentIds().Where(copy => solution.GetDocument(copy)!.FilePath == document.FilePath)]
            : [documentId];

    /// <summary>Gives each copy of a file but the first a path of its own, which still leads to the file, because the checks look at its name and what is around it.</summary>
    static Solution Separate(Solution solution, HashSet<string> sharedPaths)
    {
        var copiesSeen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var document in solution.Projects.SelectMany(project => project.Documents).ToList())
        {
            if (document.FilePath is not { } path || !sharedPaths.Contains(path))
            {
                continue;
            }

            var index = copiesSeen.GetValueOrDefault(path);
            copiesSeen[path] = index + 1;
            if (index > 0)
            {
                solution = solution.WithDocumentFilePath(document.Id, PathOfCopy(path, index));
            }
        }

        return solution;
    }

    /// <summary>The path with a number of `/./` before the file name, each of which stays in the same directory.</summary>
    static string PathOfCopy(string path, int index)
    {
        var name = path.LastIndexOfAny(['/', '\\']) + 1;
        return path[..name] + string.Concat(Enumerable.Repeat("./", index)) + path[name..];
    }

    static string PathOfFile(string path)
    {
        var name = path.LastIndexOfAny(['/', '\\']) + 1;
        var directory = path[..name];
        while (directory.EndsWith("/./", StringComparison.Ordinal) || directory.EndsWith("\\./", StringComparison.Ordinal) || directory == "./")
        {
            directory = directory[..^2];
        }

        return directory + path[name..];
    }

    static async Task<bool> IsChangedAsync(Solution before, Solution after, IEnumerable<DocumentId> documents, CancellationToken cancellationToken)
    {
        foreach (var document in documents)
        {
            var oldText = await before.GetDocument(document)!.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var newText = await after.GetDocument(document)!.GetTextAsync(cancellationToken).ConfigureAwait(false);
            if (!oldText.ContentEquals(newText))
            {
                return true;
            }
        }

        return false;
    }

    static async Task<RefactoringResult> CombineAsync(Solution solution, Solution changed, List<RefactoringResult> results, CancellationToken cancellationToken)
    {
        var editsByCopy = results.SelectMany(result => result.Edits.GroupBy(edit => edit.File, StringComparer.Ordinal)).ToList();
        var isChangedTwice = editsByCopy.DistinctBy(edits => edits.Key, StringComparer.Ordinal).Count() < editsByCopy.Count;
        var created = changed.Projects.SelectMany(project => project.Documents).Where(document => solution.GetDocument(document.Id) is null).ToList();
        if (isChangedTwice || created.Exists(document => IsCompiledElsewhereToo(solution, document)))
        {
            return RefactoringResult.Refuse(RefusalCodes.BindingWouldChange, "A file is shared by several projects, and would have to be changed differently in each.");
        }

        var newSolution = await WithChangesAsync(solution, changed, created, cancellationToken).ConfigureAwait(false);
        if (await LinkedFiles.FindDivergingAsync(newSolution, cancellationToken).ConfigureAwait(false) is { } diverging)
        {
            return RefactoringResult.Refuse(diverging);
        }

        // Every copy has the same text now, so the edits of any one make it from the file.
        var edits = editsByCopy.DistinctBy(copy => PathOfFile(copy.Key), StringComparer.Ordinal).SelectMany(copy => copy);
        var combined = results[0] with
        {
            Edits = [.. edits],
            Warnings = [.. results.SelectMany(result => result.Warnings)],
            NewSolution = newSolution,
        };
        return WithSharedPaths(combined);
    }

    /// <summary>A new file belongs to every target framework of its project, and is only checked in the one it was created in.</summary>
    static bool IsCompiledElsewhereToo(Solution solution, Document created)
        => solution.Projects.Count(project => project.FilePath == created.Project.FilePath) > 1;

    /// <summary>The original solution, in which copies of a file have one path, with the changed texts and the created documents.</summary>
    static async Task<Solution> WithChangesAsync(Solution solution, Solution changed, IEnumerable<Document> created, CancellationToken cancellationToken)
    {
        var newSolution = solution;
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var oldText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var newText = await changed.GetDocument(document.Id)!.GetTextAsync(cancellationToken).ConfigureAwait(false);
            if (!oldText.ContentEquals(newText))
            {
                newSolution = newSolution.WithDocumentText(document.Id, newText);
            }
        }

        foreach (var document in created)
        {
            newSolution = newSolution.AddDocument(document.Id, document.Name, await document.GetTextAsync(cancellationToken).ConfigureAwait(false), document.Folders, PathOfFile(document.FilePath ?? document.Name));
        }

        return newSolution;
    }

    static RefactoringResult WithSharedPaths(RefactoringResult result)
    {
        static FileRange? InFile(FileRange? range) => range is null ? null : range with { File = PathOfFile(range.File) };
        return result with
        {
            Edits = [.. result.Edits.Select(edit => edit with { File = PathOfFile(edit.File) })],
            Warnings = [.. result.Warnings.Select(warning => warning with { Location = InFile(warning.Location) }).Distinct()],
            Reasons = [.. result.Reasons.Select(reason => reason with { Location = InFile(reason.Location) })],
        };
    }
}
