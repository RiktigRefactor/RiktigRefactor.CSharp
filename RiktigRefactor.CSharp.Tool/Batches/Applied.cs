using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>The solution after some actions of a batch, and where its text comes from.</summary>
public record Applied(Solution Solution, IReadOnlyList<BatchAction> Actions)
{
    readonly Dictionary<string, EditedText> _files = [with(StringComparer.Ordinal)];

    /// <summary>Gets the solution after the actions.</summary>
    public Solution Solution { get; private set; } = Solution;

    /// <summary>Gets the result of each applied action, by its index, with the places of its warnings in the original files.</summary>
    public Dictionary<int, RefactoringResult> Results { get; init; } = [];

    /// <summary>Gets a value indicating whether no conflict made it stop.</summary>
    public bool IsComplete { get; init; } = true;

    public Applied Copy()
    {
        var copy = new Applied(Solution, Actions) { Results = [with(Results)] };
        foreach (var (path, file) in this._files)
        {
            copy._files[path] = file.Copy();
        }

        return copy;
    }

    public void TakeOver(Applied other)
    {
        Solution = other.Solution;
        Results.Clear();
        foreach (var (index, result) in other.Results)
        {
            Results[index] = result;
        }

        this._files.Clear();
        foreach (var (path, file) in other._files)
        {
            this._files[path] = file;
        }
    }

    /// <summary>The request with its locations where they are now, or null if one is in text that an action replaced.</summary>
    public async Task<ResolvedRequest?> FindAsync(ResolvedRequest request, CancellationToken cancellationToken)
    {
        if (await FindAsync(request.Location, cancellationToken).ConfigureAwait(false) is not { } location)
        {
            return null;
        }

        var further = new Dictionary<string, IReadOnlyList<ResolvedLocation>>(StringComparer.Ordinal);
        foreach (var (name, locations) in request.FurtherLocations)
        {
            var found = new List<ResolvedLocation>();
            foreach (var other in locations)
            {
                if (await FindAsync(other, cancellationToken).ConfigureAwait(false) is not { } place)
                {
                    return null;
                }

                found.Add(place);
            }

            further[name] = found;
        }

        return request with { Location = location, FurtherLocations = further };
    }

    Task<ResolvedLocation?> FindAsync(ResolvedLocation location, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!this._files.TryGetValue(location.File, out var file))
        {
            return Task.FromResult<ResolvedLocation?>(location);
        }

        var text = SourceText.From(file.Original);
        var span = TextSpan.FromBounds(Ranges.ToOffset(text, location.Start), Ranges.ToOffset(text, location.End));
        if (file.Find(span, owner => Actions[owner].IsRename) is not { } found)
        {
            return Task.FromResult<ResolvedLocation?>(null);
        }

        var current = SourceText.From(file.Current);
        return Task.FromResult<ResolvedLocation?>(location with { Start = Ranges.ToPosition(current, found.Start), End = Ranges.ToPosition(current, found.End) });
    }

    /// <summary>Adds what an action did, unless it edits text that another one wrote or deleted. Where that one is a rename, the action has the new name in its text.</summary>
    /// <returns>The actions whose text it edits, which makes them conflict; none if it is added.</returns>
    public async Task<IReadOnlySet<int>> ApplyAsync(int index, RefactoringResult result, CancellationToken cancellationToken)
    {
        var newSolution = result.NewSolution!;
        var changes = new Dictionary<string, List<TextChange>>(StringComparer.Ordinal);
        var owners = new HashSet<int>();
        foreach (var edits in result.Edits.GroupBy(edit => edit.File, StringComparer.Ordinal))
        {
            var file = await FileAsync(edits.Key, cancellationToken).ConfigureAwait(false);
            var current = SourceText.From(file.Current);
            changes[edits.Key] = [.. edits.Select(edit => new TextChange(TextSpan.FromBounds(Ranges.ToOffset(current, edit.Start), Ranges.ToOffset(current, edit.End)), edit.NewText))];
            owners.UnionWith(changes[edits.Key].SelectMany(change => file.OwnersTouchedBy(change.Span)).Where(owner => owner != index && !(Actions[owner].IsRename && !Actions[index].IsRename)));
        }

        if (owners.Count > 0)
        {
            return owners;
        }

        var warnings = result.Warnings.Select(warning => warning with { Location = InOriginal(warning.Location) }).ToList();
        foreach (var (path, edits) in changes)
        {
            this._files[path].Apply(edits, index);
        }

        foreach (var (path, file) in this._files)
        {
            var text = await RefactoringCommand.FindDocument(newSolution, path).GetTextAsync(cancellationToken).ConfigureAwait(false);
            if (text.ToString() != file.Current)
            {
                throw new InvalidOperationException($"The edits of `{Actions[index].Definition.Name}` in `{path}` do not make the text that it was checked with.");
            }
        }

        Solution = newSolution;
        Results[index] = result with { Warnings = warnings };
        return owners;
    }

    async Task<EditedText> FileAsync(string path, CancellationToken cancellationToken)
    {
        if (!this._files.TryGetValue(path, out var file))
        {
            var document = Solution.Projects.SelectMany(project => project.Documents).FirstOrDefault(candidate => candidate.FilePath == path);
            file = new EditedText(document is null ? string.Empty : (await document.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString());
            this._files[path] = file;
        }

        return file;
    }

    FileRange? InOriginal(FileRange? range)
    {
        if (range is null || !this._files.TryGetValue(range.File, out var file))
        {
            return range;
        }

        var (current, original) = (SourceText.From(file.Current), SourceText.From(file.Original));
        Position Convert(Position position) => Ranges.ToPosition(original, file.ToOriginal(Ranges.ToOffset(current, position)));
        return range with { Start = Convert(range.Start), End = Convert(range.End) };
    }

    /// <summary>An action's share of the edits, or all edits, relative to the original files.</summary>
    public IReadOnlyList<FileEdit> EditsOf(int? index = null)
        => [.. this._files.OrderBy(file => file.Key, StringComparer.Ordinal).SelectMany(file =>
        {
            var original = SourceText.From(file.Value.Original);
            return file.Value.Edits(index).Select(edit => new FileEdit(file.Key, Ranges.ToPosition(original, edit.Span.Start), Ranges.ToPosition(original, edit.Span.End), edit.NewText!));
        })];
}
