using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>A solution whose files give the locations of a request with <see cref="SelectionMarkers"/>, and that no longer has the markers.</summary>
public partial class MarkedSolution
{
    readonly Solution _original;

    readonly Dictionary<string, SelectionMarkers> _markers;

    MarkedSolution(Solution original, Solution solution, Dictionary<string, SelectionMarkers> markers, RequestedLocation selection)
    {
        this._original = original;
        this._markers = markers;
        Solution = solution;
        Selection = selection;
    }

    /// <summary>Gets the solution without the markers.</summary>
    public Solution Solution { get; }

    /// <summary>Gets what the marker without a label marks.</summary>
    public RequestedLocation Selection { get; }

    /// <param name="file">The file whose markers count, or null for every file.</param>
    /// <returns>Null if no file marks a selection.</returns>
    /// <exception cref="ArgumentException">The markers mark several selections, or are a mistake.</exception>
    public static async Task<MarkedSolution?> ReadAsync(Solution solution, string? file, CancellationToken cancellationToken)
    {
        var onlyPath = file is null ? null : RefactoringCommand.FindDocument(solution, file).FilePath;
        var documents = solution.Projects.SelectMany(project => project.Documents)
            .Where(document => document.FilePath is { } path && (onlyPath is null || path == onlyPath))
            .GroupBy(document => document.FilePath!, StringComparer.Ordinal);
        var markers = new Dictionary<string, SelectionMarkers>(StringComparer.Ordinal);
        var clean = solution;
        foreach (var sameFile in documents)
        {
            if (await ReadAsync(sameFile.Key, sameFile, cancellationToken).ConfigureAwait(false) is not { } found)
            {
                continue;
            }

            markers[sameFile.Key] = found;
            foreach (var document in sameFile)
            {
                var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
                clean = clean.WithDocumentText(document.Id, SourceText.From(found.Text, text.Encoding, text.ChecksumAlgorithm));
            }
        }

        var selections = markers.Values.SelectMany(found => found.Selections).Where(selection => selection.Label is null).Select(selection => selection.Location).ToList();
        return selections.Count switch
        {
            0 => null,
            1 => new MarkedSolution(solution, clean, markers, selections[0]),
            _ => throw new ArgumentException($"Mark one selection, or give its file: there are {selections.Count}, in {string.Join(", ", selections.Select(selection => $"`{selection.File}`").Distinct())}."),
        };
    }

    /// <summary>Adds what the markers with a label mark to the options of a request.</summary>
    /// <exception cref="ArgumentException">A label or a flag is a mistake.</exception>
    public IReadOnlyDictionary<string, object> AddTo(IReadOnlyDictionary<string, object> options, RefactoringDefinition definition, string fileBaseDirectory)
    {
        foreach (var location in options.Values.SelectMany(value => value as IEnumerable<RequestedLocation> ?? (value is RequestedLocation one ? [one] : [])))
        {
            var file = location.File is null ? Selection.File! : Path.GetFullPath(location.File, fileBaseDirectory);
            if (location.Start is not null && this._markers.ContainsKey(file))
            {
                throw new ArgumentException($"`{file}` has selection markers, which move what is after them, so mark the other locations in it too, or give them by patterns.");
            }
        }

        var all = new Dictionary<string, object>(options, StringComparer.Ordinal);
        foreach (var marked in this._markers.Values.SelectMany(found => found.Selections).Where(selection => selection.Label is not null).GroupBy(selection => selection.Label!, selection => InFileOfSelection(selection.Location), StringComparer.Ordinal))
        {
            var kind = definition.Options.FirstOrDefault(option => option.Name == marked.Key)?.Kind;
            all[marked.Key] = kind switch
            {
                OptionKind.LocationList => (IReadOnlyList<RequestedLocation>)[.. (IEnumerable<RequestedLocation>?)options.GetValueOrDefault(marked.Key) ?? [], .. marked],
                OptionKind.Location => marked.Count() == 1 && !options.ContainsKey(marked.Key) ? marked.Single() : throw new ArgumentException($"Give `{marked.Key}` once."),
                _ => throw new ArgumentException($"`{definition.Name}` has no further location `{marked.Key}`, which a selection marker names."),
            };
        }

        return all;
    }

    /// <summary>The markers of a file, or null if it has none.</summary>
    public SelectionMarkers? MarkersOf(string? file) => file is null ? null : this._markers.GetValueOrDefault(file);

    /// <summary>The result for the files as they are, with the markers, so that applying its edits removes them.</summary>
    public async Task<RefactoringResult> ForFilesWithMarkersAsync(RefactoringResult result, CancellationToken cancellationToken)
    {
        var edits = result.Edits;
        if (result.NewSolution is { } newSolution)
        {
            var withMarkers = await Edits.ComputeAsync(this._original, newSolution, cancellationToken).ConfigureAwait(false);
            edits = [.. edits.Where(edit => !this._markers.ContainsKey(edit.File)), .. withMarkers.Where(edit => this._markers.ContainsKey(edit.File))];
        }

        return result with
        {
            Edits = edits,
            Warnings = [.. result.Warnings.Select(warning => warning with { Location = InFile(warning.Location) })],
            Reasons = [.. result.Reasons.Select(reason => reason with { Location = InFile(reason.Location), Suggestion = InFile(reason.Suggestion, reason.Location?.File) })],
        };
    }

    /// <summary>A location in the file of the main one needs no file.</summary>
    RequestedLocation InFileOfSelection(RequestedLocation location)
        => location.File == Selection.File ? location with { File = null } : location;

    /// <summary>The description with its location in the file as it is, with the markers.</summary>
    public CommitDescription InFile(CommitDescription description, string file)
    {
        if (MarkersOf(file) is not { } markers)
        {
            return description;
        }

        var places = description.Location.Split('-').Select(RefactoringCommand.ParsePosition).ToList();
        var range = markers.InFile(new FileRange(file, places[0], places[^1]));
        var start = $"{range.Start.Line}:{range.Start.Column}";
        return description with { Location = places.Count == 1 ? start : $"{start}-{range.End.Line}:{range.End.Column}" };
    }

    /// <summary>The options with their locations in the files as they are, with the markers.</summary>
    public IReadOnlyDictionary<string, object> InFile(IReadOnlyDictionary<string, object> options, string mainFile, string workspaceRoot)
        => options.ToDictionary(option => option.Key, option => option.Value switch
        {
            RequestedLocation location => InFile(location, mainFile, workspaceRoot),
            IEnumerable<RequestedLocation> locations => locations.Select(location => InFile(location, mainFile, workspaceRoot)).ToList(),
            var other => other,
        });

    RequestedLocation InFile(RequestedLocation location, string mainFile, string workspaceRoot)
    {
        var file = location.File is null ? mainFile : Path.GetFullPath(location.File, workspaceRoot);
        if (location.Start is not { } start || MarkersOf(file) is not { } markers)
        {
            return location;
        }

        var range = markers.InFile(new FileRange(file, start, location.End ?? start));
        return location with { Start = range.Start, End = location.End is null ? null : range.End };
    }

    /// <summary>A suggestion can give ranges, such as `--from 3:5 --to 3:9` and `--also 4:5-4:9`.</summary>
    string? InFile(string? suggestion, string? file)
        => suggestion is null || file is null || MarkersOf(file) is not { } markers
            ? suggestion
            : RangeInText().Replace(suggestion, match =>
            {
                var range = markers.InFile(new FileRange(file, RefactoringCommand.ParsePosition(match.Groups["start"].Value), RefactoringCommand.ParsePosition(match.Groups["end"].Value)));
                return $"{range.Start.Line}:{range.Start.Column}{match.Groups["between"].Value}{range.End.Line}:{range.End.Column}";
            });

    [GeneratedRegex(@"(?<start>\d+:\d+)(?<between>-| --to )(?<end>\d+:\d+)")]
    private static partial Regex RangeInText();

    FileRange? InFile(FileRange? range)
        => range is not null && this._markers.TryGetValue(range.File, out var markers) ? markers.InFile(range) : range;

    /// <summary>Projects that share the file can leave out different parts of it, and then the one that sees most of the markers counts.</summary>
    static async Task<SelectionMarkers?> ReadAsync(string path, IEnumerable<Document> sameFile, CancellationToken cancellationToken)
    {
        SelectionMarkers? most = null;
        foreach (var document in sameFile)
        {
            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            if (!MayHaveMarkers(text.ToString()) || await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is not { } root)
            {
                return null;
            }

            var found = SelectionMarkers.Read(path, text, root);
            most = (found?.Removed.Count ?? 0) > (most?.Removed.Count ?? 0) ? found : most;
        }

        return most;
    }

    static bool MayHaveMarkers(string text)
        => text.Contains("|*/", StringComparison.Ordinal) || text.Contains("[*/", StringComparison.Ordinal) || text.Contains("]*/", StringComparison.Ordinal);
}
