using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The one way the command line and the MCP server run a request.</summary>
public static class RequestRunner
{
    /// <exception cref="ArgumentException">The request is a mistake.</exception>
    public static async Task<Outcome> RunAsync(
        RefactoringRequest request,
        bool apply,
        CommitRequest commit,
        CancellationToken cancellationToken)
    {
        var definition = RefactoringCatalog.Find(request.Refactoring) ?? throw new ArgumentException($"There is no refactoring `{request.Refactoring}`.");
        CheckOptions(definition, request.Options);
        CheckRequiredOptions(definition.Options.Where(option => !request.ReadsMarkers || option.Kind != OptionKind.Location), request.Options);

        // The experimental gate comes before anything looks at the workspace.
        var isAllowed = definition.IsProven || request.Options.GetValueOrDefault(RefactoringDefinition.Experimental) is true;
        if (ExperimentalRefactorings.FindRefusal(definition.Name, isAllowed, "options.experimental: true") is { } refusal)
        {
            return new Outcome(null, RefactoringCommand.WorkspaceRootOf(request.Workspace), refusal, CommitFailed: false);
        }

        return await RefactoringCommand.ExecuteAsync(
            request.Workspace,
            (solution, token) => PrepareAsync(solution, definition, request, token),
            apply,
            commit,
            cancellationToken).ConfigureAwait(false);
    }

    public static void CheckOptions(RefactoringDefinition definition, IReadOnlyDictionary<string, object> options)
    {
        if (options.Keys.FirstOrDefault(name => definition.AllOptions.All(option => option.Name != name)) is { } unknown)
        {
            throw new ArgumentException($"`{definition.Name}` has no option `{unknown}`.");
        }
    }

    public static void CheckRequiredOptions(IEnumerable<RefactoringOption> expected, IReadOnlyDictionary<string, object> options)
    {
        if (expected.FirstOrDefault(option => option.IsRequired && !options.ContainsKey(option.Name)) is { } missing)
        {
            var flags = missing.Kind == OptionKind.Location ? $" Give it with `--{missing.Name}-at`, with `--{missing.Name}-selection-pattern`, or with the marker `/*{missing.Name}:|*/`." : string.Empty;
            throw new ArgumentException($"The option `{missing.Name}` is required.{flags}");
        }
    }

    /// <summary>Checks the options of a request, and finds its locations in <paramref name="solution"/>.</summary>
    /// <exception cref="ArgumentException">The request is a mistake.</exception>
    public static async Task<Prepared> PrepareAsync(Solution solution, RefactoringDefinition definition, RefactoringRequest request, CancellationToken cancellationToken)
    {
        var file = request.Location.File is { } given ? Path.GetFullPath(given, request.FileBaseDirectory) : null;
        if (!request.ReadsMarkers || await MarkedSolution.ReadAsync(solution, file, cancellationToken).ConfigureAwait(false) is not { } marked)
        {
            CheckRequiredOptions(definition.Options, request.Options);
            return await PrepareWithoutMarkersAsync(solution, definition, request, null, cancellationToken).ConfigureAwait(false);
        }

        // The pattern of the request still checks what the marker marks.
        var options = marked.AddTo(request.Options, definition, request.FileBaseDirectory);
        CheckRequiredOptions(definition.Options, options);
        var located = request with { Location = marked.Selection with { SelectionPattern = request.Location.SelectionPattern }, Options = options };
        return await PrepareWithoutMarkersAsync(marked.Solution, definition, located, marked, cancellationToken).ConfigureAwait(false);
    }

    /// <param name="marked">What the solution is without the markers of, or null when the files have none.</param>
    static async Task<Prepared> PrepareWithoutMarkersAsync(Solution solution, RefactoringDefinition definition, RefactoringRequest request, MarkedSolution? marked, CancellationToken cancellationToken)
    {
        var file = request.Location.File ?? throw new ArgumentException("The location needs a `file` (`--file`). On the command line, a selection marker in a file gives both.");
        var document = RefactoringCommand.FindDocument(solution, Path.GetFullPath(file, request.FileBaseDirectory));
        var (location, refusal) = await LocationResolver.ResolveAsync(document, request.Location, definition.Location, marked?.MarkersOf(document.FilePath), cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return new Prepared(null, null, refusal) { Marked = marked };
        }

        var further = new Dictionary<string, IReadOnlyList<ResolvedLocation>>(StringComparer.Ordinal);
        var workspaceRoot = RefactoringCommand.WorkspaceRootOf(request.Workspace);
        var trailerOptions = new Dictionary<string, object>(request.Options, StringComparer.Ordinal);
        foreach (var option in definition.Options.Where(option => request.Options.ContainsKey(option.Name)))
        {
            if (option.Kind is not (OptionKind.Location or OptionKind.LocationList))
            {
                continue;
            }

            var value = request.Options[option.Name];
            var requested = value is RequestedLocation one ? [one] : (IReadOnlyList<RequestedLocation>)value;
            var resolved = new List<ResolvedLocation>();
            var written = new List<RequestedLocation>();
            foreach (var other in requested)
            {
                var otherDocument = other.File is null ? document : RefactoringCommand.FindDocument(solution, Path.GetFullPath(other.File, request.FileBaseDirectory));
                if (option.Kind == OptionKind.LocationList && otherDocument.Id != document.Id)
                {
                    throw new ArgumentException($"`{option.Name}` are replaced only in the file of the location.");
                }

                var (otherLocation, otherRefusal) = await LocationResolver.ResolveAsync(otherDocument, other, definition.Location, marked?.MarkersOf(otherDocument.FilePath), cancellationToken).ConfigureAwait(false);
                if (otherRefusal is not null)
                {
                    return new Prepared(null, null, otherRefusal) { Marked = marked };
                }

                resolved.Add(otherLocation!);
                written.Add(other.File is null ? other : other with { File = RelativeTo(workspaceRoot, otherDocument) });
            }

            further[option.Name] = resolved;
            trailerOptions[option.Name] = value is RequestedLocation ? written[0] : written;
        }

        var resolvedRequest = new ResolvedRequest(request.Workspace, location!, request.Options, further);
        return new Prepared(document, definition.Prepare(resolvedRequest), null) { Resolved = resolvedRequest, TrailerOptions = trailerOptions, Marked = marked };
    }

    static string RelativeTo(string workspaceRoot, Document document)
        => Path.GetRelativePath(workspaceRoot, document.FilePath!).Replace('\\', '/');
}
