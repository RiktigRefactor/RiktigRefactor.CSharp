using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>
/// Runs several actions together, whose locations all refer to the original files.
/// Each runs alone first, on the original solution. Then each runs again on the result of the ones before it, with all its checks, at the place where its location is by then, so the combination keeps behavior because every step does.
/// The renames come first, so that the others use the new names. An action that succeeds alone, but not after others, conflicts with them.
/// </summary>
public class BatchRun(Solution original, IReadOnlyList<BatchAction> actions, CancellationToken cancellationToken)
{
    readonly Dictionary<int, Alone> _alone = [];
    readonly Dictionary<int, (RefactoringResult Refusal, IReadOnlyList<int> ConflictsWith)> _refused = [];
    readonly Dictionary<(int First, int Second), bool> _fits = [];

    /// <summary>Gets the solution with every applied action.</summary>
    public Solution? Solution { get; private set; }

    /// <summary>Gets the edits of all applied actions, relative to the original files.</summary>
    public IReadOnlyList<FileEdit> Edits { get; private set; } = [];

    /// <summary>Gets the indexes of the applied actions.</summary>
    public IReadOnlyList<int> AppliedActions { get; private set; } = [];

    public async Task<IReadOnlyList<ActionResult>> RunAsync()
    {
        await RunEachAloneAsync().ConfigureAwait(false);
        Applied applied;
        do
        {
            applied = await CombineAsync([.. Enumerable.Range(0, actions.Count).Where(index => !this._refused.ContainsKey(index))]).ConfigureAwait(false);
        }
        while (!applied.IsComplete);

        Solution = applied.Solution;
        Edits = applied.EditsOf();
        AppliedActions = [.. applied.Results.Keys.Order()];
        return [.. actions.Select((action, index) => ResultOf(applied, action, index))];
    }

    public Prepared PreparedAlone(int index) => this._alone[index].Prepared;

    ActionResult ResultOf(Applied applied, BatchAction action, int index)
        => this._refused.TryGetValue(index, out var refused)
            ? new ActionResult(action, OptionSpelling.AsInRequests(refused.Refusal, action.Definition), refused.ConflictsWith)
            : new ActionResult(action, applied.Results[index] with { Edits = applied.EditsOf(index), NewSolution = null }, []);

    async Task RunEachAloneAsync()
    {
        for (var index = 0; index < actions.Count; index++)
        {
            var action = actions[index];
            var isAllowed = action.Definition.IsProven || action.Request.Options.GetValueOrDefault(RefactoringDefinition.Experimental) is true;
            if (ExperimentalRefactorings.FindRefusal(action.Definition.Name, isAllowed, "options.experimental: true") is { } experimental)
            {
                this._refused[index] = (experimental, []);
                continue;
            }

            var prepared = await RequestRunner.PrepareAsync(original, action.Definition, action.Request, cancellationToken).ConfigureAwait(false);
            if (prepared.Refusal is { } refusal)
            {
                this._refused[index] = (refusal, []);
                continue;
            }

            var result = await RunAsync(prepared.Runnable!, prepared.Document!).ConfigureAwait(false);
            var oldName = action.IsRename ? await NameAtAsync(prepared).ConfigureAwait(false) : null;
            this._alone[index] = new Alone(prepared, result, oldName);
        }

        // A name that is taken can be free once another action has renamed what has it.
        for (var index = 0; index < actions.Count; index++)
        {
            if (this._alone.TryGetValue(index, out var alone) && alone.Result.Status == RefactoringStatus.Refused && !MayFitWithOthers(index))
            {
                this._refused[index] = (alone.Result, []);
            }
        }
    }

    bool MayFitWithOthers(int index)
        => actions[index].IsRename
            && this._alone.Any(other => other.Key != index && actions[other.Key].IsRename && other.Value.OldName is { } name && (name == NewNameOf(index) || NewNameOf(other.Key) == this._alone[index].OldName));

    string NewNameOf(int index) => (string)actions[index].Request.Options["newName"];

    async Task<string?> NameAtAsync(Prepared prepared)
    {
        var text = await prepared.Document!.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var root = await prepared.Document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        return root!.FindToken(Ranges.ToOffset(text, prepared.Resolved!.Location.Start)).ValueText;
    }

    async Task<RefactoringResult> RunAsync(RunnableRefactoring runnable, Document document)
        => await runnable.Refactor(document, await document.GetTextAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Applies the actions one after another, and stops at a conflict that an action applied before has to give way in.</summary>
    async Task<Applied> CombineAsync(IReadOnlyList<int> indexes)
    {
        var applied = new Applied(original, actions);
        List<int> collidingAlone = [];
        foreach (var index in indexes.OrderBy(index => !actions[index].IsRename).ThenBy(index => index))
        {
            if (!actions[index].IsRename && collidingAlone.Count > 0)
            {
                await ApplyCollidingAsync(applied, collidingAlone).ConfigureAwait(false);
                collidingAlone = [];
            }

            if (this._alone[index].Result.Status == RefactoringStatus.Refused)
            {
                collidingAlone.Add(index);
                continue;
            }

            if (await TryApplyAsync(applied, index).ConfigureAwait(false) is not { } failure)
            {
                continue;
            }

            var partners = await FindPartnersAsync(applied, index, failure).ConfigureAwait(false);
            var last = partners.Append(index).Max();
            var others = partners.Append(index).Where(other => other != last).Order().ToList();
            var lines = string.Join(", ", others.Select(other => actions[other].Line));
            var message = failure.IsOverlap ? $"The action edits text that line {lines} also edits."
                : last == index ? $"Together with line {lines}, the action is refused: {failure.Message}"
                : $"After the action, line {actions[index].Line} is refused: {failure.Message}";
            var place = this._alone[last].Prepared.Resolved!.Location;
            var location = new FileRange(place.File, place.Start, place.End);
            this._refused[last] = (RefactoringResult.Refuse(failure.IsOverlap ? RefusalCodes.BatchEditsOverlap : RefusalCodes.BatchSemanticConflict, message, location), [.. others.Select(other => actions[other].Line)]);
            if (last != index)
            {
                return applied with { IsComplete = false };
            }
        }

        await ApplyCollidingAsync(applied, collidingAlone).ConfigureAwait(false);
        return applied;
    }

    /// <summary>The applied actions that the failing one does not fit with; all of them if it fits with each alone.</summary>
    async Task<IReadOnlyList<int>> FindPartnersAsync(Applied applied, int index, Failure failure)
    {
        if (failure.Owners.Count > 0)
        {
            return [.. failure.Owners];
        }

        var partners = new List<int>();
        foreach (var other in applied.Results.Keys)
        {
            if (!this._fits.TryGetValue((other, index), out var fits))
            {
                var pair = new Applied(original, actions);
                fits = this._alone[other].Result.Status == RefactoringStatus.Success && await TryApplyAsync(pair, other).ConfigureAwait(false) is null && await TryApplyAsync(pair, index).ConfigureAwait(false) is null;
                this._fits[(other, index)] = fits;
            }

            if (!fits)
            {
                partners.Add(other);
            }
        }

        return partners.Count > 0 ? partners : [.. applied.Results.Keys];
    }

    /// <summary>
    /// Applies renames that are refused alone: to a name that another rename frees, or in a ring, such as a swap, by way of names that nothing has.
    /// </summary>
    async Task ApplyCollidingAsync(Applied applied, List<int> indexes)
    {
        var left = indexes.ToList();
        while (true)
        {
            var count = left.Count;
            foreach (var index in left.ToList())
            {
                if (await TryApplyAsync(applied, index).ConfigureAwait(false) is null)
                {
                    left.Remove(index);
                }
            }

            if (left.Count == count)
            {
                break;
            }
        }

        string? whyNotInTwoSteps = null;
        if (left.Count > 1)
        {
            var ring = applied.Copy();
            whyNotInTwoSteps = await TryApplyInTwoStepsAsync(ring, left).ConfigureAwait(false);
            if (whyNotInTwoSteps is null)
            {
                applied.TakeOver(ring);
                left = [];
            }
        }

        foreach (var index in left)
        {
            this._refused[index] = (WithReason(this._alone[index].Result, whyNotInTwoSteps), []);
        }
    }

    static RefactoringResult WithReason(RefactoringResult refusal, string? whyNotInTwoSteps)
        => whyNotInTwoSteps is null
            ? refusal
            : refusal with { Reasons = [refusal.Reasons[0] with { Message = $"{refusal.Reasons[0].Message} {whyNotInTwoSteps}" }, .. refusal.Reasons.Skip(1)] };

    /// <returns>Why they can't be applied, or null when they are.</returns>
    async Task<string?> TryApplyInTwoStepsAsync(Applied applied, IReadOnlyList<int> indexes)
    {
        foreach (var index in indexes)
        {
            if (await TryApplyAsync(applied, index, Temporary(index)).ConfigureAwait(false) is { } failure)
            {
                return WhyNotInTwoSteps(index, Temporary(index), failure);
            }
        }

        foreach (var index in indexes)
        {
            var first = applied.Results[index];
            if (await TryApplyAsync(applied, index).ConfigureAwait(false) is { } failure)
            {
                return WhyNotInTwoSteps(index, NewNameOf(index), failure);
            }

            var warnings = first.Warnings.Select(warning => warning with { Message = warning.Message.Replace(Temporary(index), NewNameOf(index), StringComparison.Ordinal) })
                .Concat(applied.Results[index].Warnings.Select(warning => warning with { Message = warning.Message.Replace(Temporary(index), this._alone[index].OldName, StringComparison.Ordinal) }));
            applied.Results[index] = applied.Results[index] with { Warnings = [.. warnings.Distinct()] };
        }

        return null;
    }

    string WhyNotInTwoSteps(int index, string newName, Failure failure)
    {
        var why = failure.IsOverlap ? $"it edits text that line {string.Join(", ", failure.Owners.Order().Select(owner => actions[owner].Line))} also edits." : failure.Message;
        return $"By way of temporary names, renaming line {actions[index].Line} to `{newName}` fails: {why}";
    }

    static string Temporary(int index) => $"riktigTemporary{index}";

    /// <summary>Applies an action at the place where its location is now.</summary>
    /// <param name="newName">A name to give instead of the one that the action has.</param>
    /// <returns>Why it can't be applied, or null when it is.</returns>
    async Task<Failure?> TryApplyAsync(Applied applied, int index, string? newName = null)
    {
        var alone = this._alone[index];
        var isFirst = applied.Results.Count == 0 && newName is null;
        var result = alone.Result;
        if (!isFirst)
        {
            if (FindChangedName(applied, index) is { } changed)
            {
                return changed;
            }

            var resolved = alone.Prepared.Resolved!;
            if (await applied.FindAsync(resolved, cancellationToken).ConfigureAwait(false) is not { } mapped)
            {
                return new Failure("its location is in text that has been replaced.", [], false);
            }

            if (newName is not null)
            {
                mapped = mapped with { Options = new Dictionary<string, object>(mapped.Options, StringComparer.Ordinal) { ["newName"] = newName } };
            }

            result = await RunAsync(actions[index].Definition.Prepare(mapped), RefactoringCommand.FindDocument(applied.Solution, mapped.File)).ConfigureAwait(false);
        }

        if (result.Status == RefactoringStatus.Refused)
        {
            return new Failure(result.Reasons[0].Message, [], false);
        }

        if (result.ReplacedOccurrences != alone.Result.ReplacedOccurrences && alone.Result.Status == RefactoringStatus.Success)
        {
            return new Failure("there is another number of occurrences to replace.", [], false);
        }

        return await applied.ApplyAsync(index, result, cancellationToken).ConfigureAwait(false) is { Count: > 0 } owners ? new Failure(string.Empty, owners, true) : null;
    }

    /// <summary>
    /// Finds an applied action that changes what a name in the options means, which is the thing with that name in the original files.
    /// It goes by the spelling alone, so the name of something else counts too.
    /// </summary>
    Failure? FindChangedName(Applied applied, int index)
    {
        var action = actions[index];
        var names = action.Definition.Options.Where(option => option.NamesWhatExists)
            .SelectMany(option => action.Request.Options.GetValueOrDefault(option.Name) switch
            {
                string text => text.Split('.'),
                IReadOnlyDictionary<string, string> named => named.Keys,
                IEnumerable<string> list => list,
                _ => [],
            })
            .Select(name => name.Trim().TrimStart('@'))
            .ToHashSet(StringComparer.Ordinal);
        if (names.Count == 0)
        {
            return null;
        }

        var changes = applied.Results.Keys.Order()
            .Select(other => (Index: other, Name: NamesChangedBy(other).FirstOrDefault(names.Contains)))
            .Where(change => change.Name is not null)
            .ToList();
        return changes.Count == 0 ? null
            : new Failure($"its options name `{changes[0].Name}`, which another action changes or adds.", [.. changes.Select(change => change.Index)], false);
    }

    /// <summary>The names that have another meaning after an action. An attribute's name counts with and without its suffix.</summary>
    IEnumerable<string> NamesChangedBy(int index)
    {
        string?[] names = actions[index].IsRename
            ? [this._alone[index].OldName, NewNameOf(index)]
            : [actions[index].Request.Options.GetValueOrDefault("typeName") as string];
        return names.OfType<string>().Select(name => name.TrimStart('@')).SelectMany(name => new[] { name, name + "Attribute" });
    }

    /// <param name="Prepared">The action on the original solution.</param>
    /// <param name="OldName">What a rename renames.</param>
    record Alone(Prepared Prepared, RefactoringResult Result, string? OldName);

    record Failure(string Message, IReadOnlySet<int> Owners, bool IsOverlap)
    {
        public Failure(string message, int[] owners, bool isOverlap)
            : this(message, owners.ToHashSet(), isOverlap)
        {
        }
    }
}
