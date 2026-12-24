using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>What every refactoring command shares: loading the workspace, finding the file, printing the result, and applying it.</summary>
public static class RefactoringCommand
{
    public const int ExitSuccess = 0;
    public const int ExitRefused = 1;
    public const int ExitError = 2;

    /// <summary>The change is applied, but <c>--commit</c> could not commit it.</summary>
    public const int ExitCommitFailed = 3;

    static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    static readonly (string WarningCode, string Name)[] AllowOptionsByWarning =
    [
        (WarningCodes.EvaluationOrderChanged, "allowEvaluationOrderChanges"),
        (WarningCodes.CallerInfoChanged, "allowCallerInfoChanges"),
        (WarningCodes.DynamicAccess, "allowDynamicAccess"),
    ];

    public static Task<int> RunAsync(
        CommonArguments arguments,
        RunnableRefactoring runnable,
        TextWriter standardOutput,
        TextWriter standardError,
        CancellationToken cancellationToken)
        => ReportingErrorsAsync(
            async () =>
            {
                var outcome = await ExecuteAsync(
                    arguments.Workspace,
                    (solution, _) => Task.FromResult(new Prepared(FindDocument(solution, arguments.File), runnable, null)),
                    arguments.Apply,
                    arguments.Commit,
                    cancellationToken).ConfigureAwait(false);
                return await WriteAsync(outcome, arguments.Json, standardOutput, standardError, cancellationToken).ConfigureAwait(false);
            },
            standardError);

    /// <summary>Runs <paramref name="run"/>, telling a mistake in the request apart from a crash.</summary>
    public static async Task<int> ReportingErrorsAsync(Func<Task<int>> run, TextWriter standardError)
    {
        try
        {
            return await run().ConfigureAwait(false);
        }
        catch (Exception exception) when (IsMistakeInRequest(exception))
        {
            await standardError.WriteLineAsync(exception.Message).ConfigureAwait(false);
            return ExitError;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Without this, System.CommandLine's default handler exits with 1, which means "refused".
            await WriteInternalErrorAsync(exception, standardError).ConfigureAwait(false);
            return ExitError;
        }
    }

    /// <summary>Whether the message of <paramref name="exception"/> says what to correct in the request or in the files.</summary>
    public static bool IsMistakeInRequest(Exception exception)
        => exception is WorkspaceLoadException or ArgumentException or IOException or UnauthorizedAccessException;

    /// <summary>Prints a crash, ending with how to report it.</summary>
    public static async Task WriteInternalErrorAsync(Exception exception, TextWriter standardError)
    {
        await standardError.WriteLineAsync($"Internal error: {exception}").ConfigureAwait(false);
        await standardError.WriteLineAsync(ReportIssueCommand.CrashNotice(ReportIssueCommand.ToolVersion())).ConfigureAwait(false);
    }

    /// <summary>Loads the workspace, runs the refactoring that <paramref name="prepare"/> gives, and applies or commits it if asked.</summary>
    public static async Task<Outcome> ExecuteAsync(
        string workspace,
        Func<Solution, CancellationToken, Task<Prepared>> prepare,
        bool apply,
        CommitRequest commit,
        CancellationToken cancellationToken)
    {
        var solution = await WorkspaceLoader.LoadAsync(Path.GetFullPath(workspace), cancellationToken).ConfigureAwait(false);
        var workspaceRoot = WorkspaceRootOf(workspace);
        var (document, runnable, refusal) = await prepare(solution, cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return new Outcome(solution, workspaceRoot, refusal, CommitFailed: false);
        }

        var text = await document!.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var result = await runnable!.Refactor(document, text, cancellationToken).ConfigureAwait(false);
        if (result.Status == RefactoringStatus.Success)
        {
            var files = EditedFiles(solution, result.NewSolution!);
            ThrowIfLinkLeadsOutside(workspaceRoot, files);
            result = RefuseEditsOutside(workspaceRoot, files) ?? RefuseHardLinked(files) ?? result;
        }

        var filesToWrite = result.Status == RefactoringStatus.Success ? await PrepareFilesAsync(solution, result.NewSolution!, cancellationToken).ConfigureAwait(false) : new FilesToWrite([], []);
        GitRepository? repository = null;
        IReadOnlyList<string> editedFiles = [];
        if (result.Status == RefactoringStatus.Success && commit != CommitRequest.None)
        {
            editedFiles = EditedFiles(solution, result.NewSolution!);
            var description = await runnable.Describe(document, text, cancellationToken).ConfigureAwait(false);
            var relativeFile = Path.GetRelativePath(workspaceRoot, document.FilePath!).Replace('\\', '/');
            result = result with { Commit = CommitMessages.Build(description, relativeFile, editedFiles.Count, AllowOptionsReliedOn(result)) };
        }

        if (result.Status == RefactoringStatus.Success && commit == CommitRequest.Commit)
        {
            (repository, result) = await CheckCanCommitAsync(result, workspaceRoot, editedFiles, new BuildInputs(solution, workspace)).ConfigureAwait(false);
        }

        var commitFailed = false;
        if (result.Status == RefactoringStatus.Success && (apply || commit == CommitRequest.Commit))
        {
            await ApplyAsync(filesToWrite).ConfigureAwait(false);
            if (repository is not null)
            {
                var failure = await repository.CommitAsync(editedFiles, result.Commit!.ToString()).ConfigureAwait(false);
                commitFailed = failure is not null;
                result = failure is null ? result : result with { Warnings = [.. result.Warnings, new Warning(WarningCodes.CommitFailed, $"The change is applied, but git did not commit it: {failure}", null)] };
            }
        }

        return new Outcome(solution, workspaceRoot, result, commitFailed);
    }

    /// <summary>The result as JSON, with paths relative to the workspace's directory.</summary>
    public static string ToJson(RefactoringResult result) => JsonSerializer.Serialize(result, JsonOptions);

    /// <summary>Prints what <see cref="ExecuteAsync"/> did, and gives the exit code for it.</summary>
    public static async Task<int> WriteAsync(Outcome outcome, bool json, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
    {
        var (solution, workspaceRoot, result, commitFailed) = outcome;
        if (json)
        {
            await standardOutput.WriteLineAsync(ToJson(result.WithWorkspaceRelativePaths(workspaceRoot))).ConfigureAwait(false);
        }
        else
        {
            await WriteTextAsync(result, solution!, standardOutput, standardError, cancellationToken).ConfigureAwait(false);
        }

        if (result.Status == RefactoringStatus.Refused)
        {
            return ExitRefused;
        }

        return commitFailed ? ExitCommitFailed : ExitSuccess;
    }

    /// <summary>The <c>allow…</c> options without which <paramref name="result"/> would be a refusal: each is reported as a warning where it was needed.</summary>
    static IReadOnlyList<string> AllowOptionsReliedOn(RefactoringResult result)
        => [.. AllowOptionsByWarning.Where(option => result.Warnings.Any(warning => warning.Code == option.WarningCode)).Select(option => option.Name)];

    /// <summary>Decides, before anything is applied, whether the edited files can be committed alone, and whether the commit would then compile what was checked.</summary>
    static async Task<(GitRepository? Repository, RefactoringResult Result)> CheckCanCommitAsync(RefactoringResult result, string workspaceRoot, IReadOnlyList<string> editedFiles, BuildInputs buildInputs)
    {
        var repository = await GitRepository.FindAsync(workspaceRoot).ConfigureAwait(false);
        if (repository is null)
        {
            return (null, RefactoringResult.Refuse(RefusalCodes.NotAGitRepository, "`--commit` needs the workspace to be in a git repository."));
        }

        IReadOnlyList<string> changed;
        IReadOnlyList<string> otherChanged;
        try
        {
            changed = await repository.FilesWithUncommittedChangesAsync(editedFiles).ConfigureAwait(false);
            otherChanged = [.. (await repository.UncommittedChangesAsync().ConfigureAwait(false)).Where(buildInputs.MayInclude).Select(change => change.RelativePath)];
        }
        catch (IOException exception)
        {
            return (null, RefactoringResult.Refuse(RefusalCodes.NotAGitRepository, $"Git can't tell whether the files of the workspace are committed: {exception.Message}"));
        }

        if (changed.Count > 0)
        {
            return (null, RefuseUncommitted("The refactoring would edit files that have uncommitted changes or are not tracked by git, which a commit would mix with it", changed));
        }

        return otherChanged.Count == 0
            ? (repository, result)
            : (null, RefuseUncommitted("The refactoring was checked with uncommitted changes in other source or build files, which the commit would not have, so the commit could change behavior", otherChanged));
    }

    static RefactoringResult RefuseUncommitted(string why, IReadOnlyList<string> files)
    {
        const int MostFilesToName = 5;
        var more = files.Count > MostFilesToName ? $" and {files.Count - MostFilesToName} more" : string.Empty;
        return RefactoringResult.Refuse(
            RefusalCodes.UncommittedChanges,
            $"{why}: {string.Join(", ", files.Take(MostFilesToName))}{more}.",
            suggestion: "Commit or stash those changes first, or use `--apply` and commit yourself.");
    }

    /// <summary>
    /// A file outside the workspace's directory may be compiled by projects that are not loaded, such as a file that another project links,
    /// so the change could not be checked against them.
    /// </summary>
    static RefactoringResult? RefuseEditsOutside(string workspaceRoot, IReadOnlyList<string> editedFiles)
    {
        var outside = editedFiles.FirstOrDefault(file => !RealPath.IsInside(workspaceRoot, file));
        return outside is null
            ? null
            : RefactoringResult.Refuse(
                RefusalCodes.FileOutsideWorkspace,
                $"The refactoring would edit `{outside}`, which is outside the directory of the workspace, `{workspaceRoot}`, so projects that are not loaded may compile it too.",
                suggestion: "Use a workspace in a directory that holds the file and every project that compiles it, such as a solution.");
    }

    /// <summary>
    /// The path of a file can be in the workspace and still lead out of it, through a link.
    /// That is a mistake in the request, and a preview reports it too, because its change could not be applied.
    /// </summary>
    static void ThrowIfLinkLeadsOutside(string workspaceRoot, IReadOnlyList<string> editedFiles)
    {
        var realRoot = RealPath.Of(workspaceRoot);
        foreach (var file in editedFiles.Where(file => RealPath.IsInside(workspaceRoot, file)))
        {
            var realPath = RealPath.Of(file);
            if (!RealPath.IsInside(realRoot, realPath))
            {
                throw new IOException($"The refactoring would edit `{file}`, which leads through a link to `{realPath}`, outside the directory of the workspace, `{workspaceRoot}`. Nothing was changed.");
            }
        }
    }

    /// <summary>Writing a file with several names changes it under each of them, and nothing tells what the others are.</summary>
    static RefactoringResult? RefuseHardLinked(IReadOnlyList<string> editedFiles)
    {
        var linked = editedFiles.FirstOrDefault(file => File.Exists(file) && HardLinks.CountNamesOf(file) > 1);
        return linked is null
            ? null
            : RefactoringResult.Refuse(
                RefusalCodes.FileOutsideWorkspace,
                $"The refactoring would edit `{linked}`, which has more than one name on disk (hard links), so another project may compile it under a name that the tool does not know.",
                suggestion: "Give the file one name, and add it to the other projects with `<Compile Include=\"...\" Link=\"...\" />`.");
    }

    /// <summary>The files that applying <paramref name="newSolution"/> would change or create.</summary>
    static IReadOnlyList<string> EditedFiles(Solution oldSolution, Solution newSolution)
    {
        var changed = ChangedDocuments(oldSolution, newSolution).Select(documents => documents.Old);
        var paths = changed.Concat(AddedDocuments(oldSolution, newSolution)).Select(edited => edited.FilePath ?? throw new ArgumentException($"{edited.Name} has no file path."));
        return [.. paths.Distinct()];
    }

    /// <summary>Prints a refusal that was decided without loading the workspace.</summary>
    public static Task WriteRefusalAsync(RefactoringResult refusal, bool json, TextWriter standardOutput, TextWriter standardError)
        => json
            ? standardOutput.WriteLineAsync(JsonSerializer.Serialize(refusal, JsonOptions))
            : WriteReasonsAsync(refusal, standardError);

    /// <summary>The document at <paramref name="file"/>; throws <see cref="ArgumentException"/> if the workspace has none.</summary>
    public static Document FindDocument(Solution solution, string file)
    {
        var documents = solution.Projects.SelectMany(project => project.Documents).Where(candidate => candidate.FilePath is not null).ToList();
        var fullPath = Path.GetFullPath(file);
        return documents.FirstOrDefault(candidate => Path.GetFullPath(candidate.FilePath!) == fullPath)
            ?? FindBehindLinks(documents, RealPath.Of(fullPath))
            ?? throw new ArgumentException($"`{file}` is not part of the workspace.");
    }

    /// <summary>A file that is reached through a link is loaded with the path that the link leads to.</summary>
    static Document? FindBehindLinks(List<Document> documents, string realPath)
        => documents.Where(candidate => Path.GetFileName(candidate.FilePath!) == Path.GetFileName(realPath)).FirstOrDefault(candidate => RealPath.Of(candidate.FilePath!) == realPath);

    public static string WorkspaceRootOf(string workspace) => Path.GetDirectoryName(Path.GetFullPath(workspace))!;

    public static Position ParsePosition(string at)
    {
        var parts = at.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var line) || !int.TryParse(parts[1], out var column) || line < 1 || column < 1)
        {
            throw new ArgumentException($"`{at}` is not a position. Use line:column, both starting at 1.");
        }

        return new Position(line, column);
    }

    static async Task WriteTextAsync(
        RefactoringResult result,
        Solution oldSolution,
        TextWriter standardOutput,
        TextWriter standardError,
        CancellationToken cancellationToken)
    {
        await WriteReasonsAsync(result, standardError).ConfigureAwait(false);
        foreach (var warning in result.Warnings)
        {
            await standardError.WriteLineAsync($"Warning ({warning.Code}): {warning.Message}{Describe(warning.Location)}").ConfigureAwait(false);
        }

        if (result.NewSolution is null)
        {
            return;
        }

        foreach (var (oldDocument, newDocument) in ChangedDocuments(oldSolution, result.NewSolution).DistinctBy(changed => DisplayPath(changed.Old), StringComparer.Ordinal))
        {
            var oldText = (await oldDocument.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString();
            var newText = (await newDocument.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString();
            await standardOutput.WriteAsync(UnifiedDiff.Format(DisplayPath(oldDocument), oldText, newText)).ConfigureAwait(false);
        }

        foreach (var newDocument in AddedDocuments(oldSolution, result.NewSolution))
        {
            var newText = (await newDocument.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString();
            await standardOutput.WriteAsync(UnifiedDiff.FormatNewFile(DisplayPath(newDocument), newText)).ConfigureAwait(false);
        }

        if (result.Commit is not null)
        {
            await standardOutput.WriteLineAsync().ConfigureAwait(false);
            await standardOutput.WriteAsync(result.Commit.ToString()).ConfigureAwait(false);
        }
    }

    static async Task WriteReasonsAsync(RefactoringResult result, TextWriter standardError)
    {
        foreach (var reason in result.Reasons)
        {
            await standardError.WriteLineAsync($"Refused ({reason.Code}): {reason.Message}{Describe(reason.Location)}").ConfigureAwait(false);
            if (reason.Suggestion is not null)
            {
                await standardError.WriteLineAsync($"  {reason.Suggestion}").ConfigureAwait(false);
            }
        }
    }

    static string Describe(FileRange? location)
        => location is null ? string.Empty : $" ({DisplayPath(location.File)}:{location.Start.Line}:{location.Start.Column})";

    static string DisplayPath(Document document) => DisplayPath(document.FilePath ?? document.Name);

    static string DisplayPath(string path)
    {
        var relative = Path.GetRelativePath(Directory.GetCurrentDirectory(), path);
        return (relative.StartsWith("..", StringComparison.Ordinal) ? path : relative).Replace('\\', '/');
    }

    static IEnumerable<(Document Old, Document New)> ChangedDocuments(Solution oldSolution, Solution newSolution)
        => newSolution.GetChanges(oldSolution).GetProjectChanges()
            .SelectMany(changes => changes.GetChangedDocuments(onlyGetDocumentsWithTextChanges: true))
            .Select(id => (oldSolution.GetDocument(id)!, newSolution.GetDocument(id)!));

    static IEnumerable<Document> AddedDocuments(Solution oldSolution, Solution newSolution)
        => newSolution.GetChanges(oldSolution).GetProjectChanges()
            .SelectMany(changes => changes.GetAddedDocuments())
            .Select(id => newSolution.GetDocument(id)!);

    /// <summary>Prepares every file before writing any, also for a preview, so that a file that can't be rewritten leaves the workspace untouched and is not reported as a success.</summary>
    static async Task<FilesToWrite> PrepareFilesAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        var creates = new Dictionary<string, (string Text, Encoding Encoding)>(StringComparer.Ordinal);
        foreach (var newDocument in AddedDocuments(oldSolution, newSolution))
        {
            var path = newDocument.FilePath ?? throw new ArgumentException($"{newDocument.Name} has no file path.");
            if (File.Exists(path) || Directory.Exists(path))
            {
                throw new IOException($"`{path}` already exists, so it can't be created.");
            }

            var text = await newDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
            creates[path] = (text.ToString(), text.Encoding ?? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        var writes = new Dictionary<string, (string Text, Encoding Encoding)>(StringComparer.Ordinal);
        foreach (var (oldDocument, newDocument) in ChangedDocuments(oldSolution, newSolution))
        {
            var path = oldDocument.FilePath ?? throw new ArgumentException($"{oldDocument.Name} has no file path.");
            var text = await newDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var oldText = await oldDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
            writes[path] = (text.ToString(), DetectEncoding(path, oldText.ToString()));
        }

        return new FilesToWrite(creates, writes);
    }

    static async Task ApplyAsync(FilesToWrite files)
    {
        // Opening each file for writing finds one that is read-only or locked before anything is written.
        foreach (var path in files.Changed.Keys)
        {
            await using var writable = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
        }

        foreach (var (path, (text, encoding)) in files.Created)
        {
            await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            await using var writer = new StreamWriter(stream, encoding);
            await writer.WriteAsync(text).ConfigureAwait(false);
        }

        foreach (var (path, (text, encoding)) in files.Changed)
        {
            await File.WriteAllTextAsync(path, text, encoding, CancellationToken.None).ConfigureAwait(false);
        }
    }

    /// <summary>Finds the encoding to write back with, so that a file keeps its byte order mark (or lack of one). Only Unicode encodings are supported.</summary>
    static Encoding DetectEncoding(string path, string loadedText)
    {
        var bytes = File.ReadAllBytes(path);
        Encoding encoding = bytes switch
        {
            [0xEF, 0xBB, 0xBF, ..] => new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
            [0xFF, 0xFE, ..] => new UnicodeEncoding(bigEndian: false, byteOrderMark: true),
            [0xFE, 0xFF, ..] => new UnicodeEncoding(bigEndian: true, byteOrderMark: true),
            _ => IsValidUtf8(bytes)
                ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
                : throw new ArgumentException($"`{path}` is not UTF-8 or UTF-16, so it can't be rewritten safely."),
        };

        // The compiler reads a file with the project's `CodePage`, which need not be the encoding that the bytes look like.
        var preamble = encoding.GetPreamble().Length;
        return encoding.GetString(bytes, preamble, bytes.Length - preamble) == loadedText
            ? encoding
            : throw new ArgumentException($"`{path}` is read by the compiler in another encoding than the one it seems to have, or changed while the tool ran, so it can't be rewritten safely.");
    }

    static bool IsValidUtf8(byte[] bytes)
    {
        try
        {
            _ = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }

    /// <summary>The text and encoding of every file that a change creates or changes, by path.</summary>
    record FilesToWrite(Dictionary<string, (string Text, Encoding Encoding)> Created, Dictionary<string, (string Text, Encoding Encoding)> Changed);
}
