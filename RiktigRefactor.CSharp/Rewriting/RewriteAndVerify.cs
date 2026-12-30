using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.CompiledCode;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>The last steps every rewriting refactoring shares: refuse if another configuration compiles other files, apply the edits, then refuse if they add a compile error or change what any name binds to.</summary>
public static class RewriteAndVerify
{
    public static FurtherChecks NoFurtherChecks { get; } = new((_, _) => Task.FromResult<RefusalReason?>(null), (_, _) => Task.FromResult<IReadOnlyList<CallerInfoChange>>([]));

    /// <summary>For a change of a member's signature: refuses if another member would then fill an interface slot, or override another member (<see cref="DispatchVerifier"/>).</summary>
    public static FurtherChecks DispatchChecks { get; } = NoFurtherChecks with
    {
        FindProblemAsync = (rewrite, cancellationToken) => DispatchVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, cancellationToken),
    };

    /// <param name="mayDisappear">True for an original name that the refactoring deletes on purpose.</param>
    /// <param name="refusalCodesForErrors">Refusal codes for compiler errors that have a more specific meaning than <c>would-introduce-errors</c>, by error ID.</param>
    /// <param name="allowCallerInfoChanges">True to warn, instead of refusing, when a call would receive different caller information.</param>
    public static Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, [], mayDisappear, refusalCodesForErrors, allowCallerInfoChanges, [], cancellationToken);

    /// <summary>
    /// For a change that only moves declarations and requalifies names:
    /// also refuses if the compiler would choose anything else differently anywhere (<see cref="OperationVerifier"/>), or a virtual call could run another member (<see cref="DispatchVerifier"/>).
    /// </summary>
    public static Task<RefactoringResult> RunStrictlyAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        IReadOnlyList<CreatedDocument> createdDocuments,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, createdDocuments, mayDisappear, [], refusalCodesForErrors, allowCallerInfoChanges, [], NoFurtherChecks with { FindProblemAsync = FindUnnamedChangeAsync }, cancellationToken);

    /// <summary>For a change with checks of its own, which run after the shared ones.</summary>
    public static Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        bool allowCallerInfoChanges,
        FurtherChecks furtherChecks,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, mayDisappear, new Dictionary<string, string>(), allowCallerInfoChanges, furtherChecks, cancellationToken);

    /// <summary>For a change with checks of its own, which run after the shared ones, and with more specific codes for some compiler errors.</summary>
    public static Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        FurtherChecks furtherChecks,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, [], mayDisappear, [], refusalCodesForErrors, allowCallerInfoChanges, [], furtherChecks, cancellationToken);

    static async Task<RefusalReason?> FindUnnamedChangeAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
        => await DispatchVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, cancellationToken).ConfigureAwait(false)
            ?? await OperationVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, compareStrings: true, cancellationToken).ConfigureAwait(false)
            ?? await CompiledCodeVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, cancellationToken).ConfigureAwait(false)
            ?? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);

    /// <param name="createdDocuments">Documents the change adds; every name in them is checked like a name an edit wrote.</param>
    /// <param name="allowCallerInfoChanges">True to warn, instead of refusing, when a call would receive different caller information.</param>
    /// <param name="callerInfoChangesTheEditsHide">Caller information changes that comparing the edited code can't find, such as in a deleted body whose callers run another body instead.</param>
    public static Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        IReadOnlyList<CreatedDocument> createdDocuments,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        IReadOnlyList<CallerInfoChange> callerInfoChangesTheEditsHide,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, createdDocuments, mayDisappear, [], refusalCodesForErrors, allowCallerInfoChanges, callerInfoChangesTheEditsHide, cancellationToken);

    /// <param name="reboundSymbols">Original symbols whose references must bind to the new declaration with the anchor, such as a parameter that becomes a local.</param>
    public static Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        IReadOnlyList<CreatedDocument> createdDocuments,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyList<(ISymbol Old, string Anchor)> reboundSymbols,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        IReadOnlyList<CallerInfoChange> callerInfoChangesTheEditsHide,
        CancellationToken cancellationToken)
        => RunAsync(solution, edits, createdDocuments, mayDisappear, reboundSymbols, refusalCodesForErrors, allowCallerInfoChanges, callerInfoChangesTheEditsHide, NoFurtherChecks, cancellationToken);

    /// <summary>For a change that replaces declarations with others, and has checks of its own, which run after the shared ones.</summary>
    public static async Task<RefactoringResult> RunAsync(
        Solution solution,
        IReadOnlyList<SourceEdit> edits,
        IReadOnlyList<CreatedDocument> createdDocuments,
        Func<SimpleNameSyntax, SemanticModel, bool> mayDisappear,
        IReadOnlyList<(ISymbol Old, string Anchor)> reboundSymbols,
        IReadOnlyDictionary<string, string> refusalCodesForErrors,
        bool allowCallerInfoChanges,
        IReadOnlyList<CallerInfoChange> callerInfoChangesTheEditsHide,
        FurtherChecks furtherChecks,
        CancellationToken cancellationToken)
    {
        if (ConditionalSourceFiles.FindProblem(solution) is { } unloaded)
        {
            return RefactoringResult.Refuse(unloaded);
        }

        RewrittenSolution rewrite;
        try
        {
            rewrite = await RewrittenSolution.ApplyAsync(solution, edits, createdDocuments, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException exception)
        {
            return RefactoringResult.Refuse(RefusalCodes.InternalVerificationFailed, exception.Message, null, "Please report this as a bug.");
        }

        // Each project linked to a file has its own copy of the text, so the copies must change alike; a created file is added to one project only, so copies of the files that use it differ too.
        if (await LinkedFiles.FindDivergingAsync(rewrite.NewSolution, cancellationToken).ConfigureAwait(false) is { } diverging)
        {
            return RefactoringResult.Refuse(diverging);
        }

        var newErrors = await CompileErrors.FindNewAsync(solution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);
        if (newErrors.Count > 0)
        {
            return RefuseNewErrors(newErrors, refusalCodesForErrors);
        }
        var problem = await GeneratedSources.FindChangeAsync(solution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false)
            ?? await RewriteVerifier.FindProblemAsync(rewrite, (name, model) => mayDisappear(name, model) || LostComments.Contain(rewrite, name), reboundSymbols, cancellationToken).ConfigureAwait(false)
            ?? await furtherChecks.FindProblemAsync(rewrite, cancellationToken).ConfigureAwait(false);
        if (problem is not null)
        {
            return RefactoringResult.Refuse(problem);
        }

        var callerInfoChanges = await CallerInfoChanges.FindAsync(solution, rewrite.OriginalDocuments, rewrite.NewSolution, rewrite.ChangedDocuments, rewrite.MapOld, cancellationToken).ConfigureAwait(false);
        var changesInCopies = await furtherChecks.FindCallerInfoChangesInCopiesAsync(rewrite, cancellationToken).ConfigureAwait(false);
        var callsAlreadyFound = callerInfoChanges.Select(change => change.Location).ToHashSet();
        callerInfoChanges =
        [
            .. callerInfoChanges
                .Concat(changesInCopies.Where(change => callsAlreadyFound.Add(change.Location)))
                .OrderBy(change => change.Location?.File, StringComparer.Ordinal)
                .ThenBy(change => change.Location?.Start.Line)
                .ThenBy(change => change.Location?.Start.Column),
        ];
        var result = new RefactoringResult(RefactoringStatus.Success, rewrite.FileEdits, await LostComments.FindAsync(rewrite, cancellationToken).ConfigureAwait(false), []) { NewSolution = rewrite.NewSolution };
        return CallerInfoChanges.Apply(result, [.. callerInfoChangesTheEditsHide, .. callerInfoChanges], allowCallerInfoChanges);
    }

    private static RefactoringResult RefuseNewErrors(List<Diagnostic> newErrors, IReadOnlyDictionary<string, string> refusalCodesForErrors)
    {
        var code = newErrors.Select(error => refusalCodesForErrors.GetValueOrDefault(error.Id)).FirstOrDefault(found => found is not null);
        return RefactoringResult.Refuse(
            code ?? RefusalCodes.WouldIntroduceErrors,
            $"The change would not compile: {string.Join("; ", newErrors.Select(error => $"{error.Id}: {error.GetMessage(System.Globalization.CultureInfo.InvariantCulture)}"))}",
            Ranges.FromLocation(newErrors[0].Location));
    }
}
