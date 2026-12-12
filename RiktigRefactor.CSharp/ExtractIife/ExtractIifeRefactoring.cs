using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractIife;

/// <summary>
/// Extract Non-capturing Lambda / IIFE (also called extract static lambda): wraps a selected expression or statements in an immediately-invoked static lambda.
/// Variables from outside are passed in as parameters, and those the selection assigns and the code after it reads are returned.
/// </summary>
public static class ExtractIifeRefactoring
{
    /// <param name="allowCallerInfoChanges">True to extract, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        var unsupportedWorkspace = ConditionalSourceFiles.FindProblem(solution) ?? await InterceptorLocations.FindAsync(solution, cancellationToken).ConfigureAwait(false);
        if (unsupportedWorkspace is not null)
        {
            return RefactoringResult.Refuse(unsupportedWorkspace);
        }

        var result = await ExtractInDocumentAsync(solution, documentId, selectedSpan, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);

        // A file that several projects compile means something in each of them, so the change must be safe, and the same, in all.
        foreach (var linkedId in solution.GetDocument(documentId)!.GetLinkedDocumentIds())
        {
            var linked = await ExtractInDocumentAsync(solution, linkedId, selectedSpan, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
            if (result.Status != RefactoringStatus.Success || linked.Status != RefactoringStatus.Success)
            {
                return result.Status != RefactoringStatus.Success ? result : linked;
            }

            if (!result.Edits.SequenceEqual(linked.Edits))
            {
                return RefactoringResult.Refuse(RefusalCodes.BindingWouldChange, "The file is shared by several projects, and the selection would have to be extracted differently in each.");
            }

            var text = await linked.NewSolution!.GetDocument(linkedId)!.GetTextAsync(cancellationToken).ConfigureAwait(false);
            result = result with { NewSolution = result.NewSolution!.WithDocumentText(linkedId, text) };
        }

        return result;
    }

    static async Task<RefactoringResult> ExtractInDocumentAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var selectionLocation = Ranges.FromSpan(document.FilePath ?? document.Name, text, selectedSpan);

        var selection = SelectedCode.Find(root!, selectedSpan);
        if (selection is null)
        {
            return RefactoringResult.Refuse(
                RefusalCodes.InvalidSelection,
                "The selection is not exactly one expression, or whole statements in one block.",
                selectionLocation,
                "Select a complete expression, or complete statements.");
        }

        var plan = ExtractionPlanner.Plan(model!, selection, cancellationToken);
        if (plan is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "Roslyn could not analyze the data flow of the selection.", selectionLocation);
        }

        if (ExtractionPreconditions.FindProblem(model!, plan, cancellationToken) is { } problem)
        {
            return RefactoringResult.Refuse(problem);
        }

        var iife = IifeWriter.Write(model!, text, plan);
        if (iife is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.TooManyVariables, "The lambda would need more parameters than `Func` and `Action` allow.", selectionLocation);
        }

        var newDocument = document.WithText(text.WithChanges(new TextChange(iife.ReplacedSpan, iife.NewText)));
        var newSolution = newDocument.Project.Solution;

        var newErrors = await NewErrorsAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (newErrors.Count > 0)
        {
            return RefactoringResult.Refuse(
                RefusalCodes.WouldIntroduceErrors,
                $"The extracted code would not compile: {string.Join("; ", newErrors)}",
                selectionLocation);
        }

        if (await GeneratedSources.FindChangeAsync(solution, newSolution, cancellationToken).ConfigureAwait(false) is { } generatedChange)
        {
            return RefactoringResult.Refuse(generatedChange);
        }

        var verificationProblem = await ExtractedNameVerifier.FindProblemAsync(document, newDocument, plan, iife, cancellationToken).ConfigureAwait(false)
            ?? await ExtractedOperationVerifier.FindProblemAsync(document, newDocument, plan, iife, cancellationToken).ConfigureAwait(false);
        if (verificationProblem is not null)
        {
            return RefactoringResult.Refuse(RefusalCodes.InternalVerificationFailed, verificationProblem, selectionLocation, "Please report this as a bug.");
        }

        var fileProblem = await GeneratedFiles.FindEditedAsync(solution, newSolution, RefusalCodes.InvalidSelection, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (fileProblem is not null)
        {
            return RefactoringResult.Refuse(fileProblem);
        }

        var edit = new FileEdit(
            document.FilePath ?? document.Name,
            Ranges.ToPosition(text, iife.ReplacedSpan.Start),
            Ranges.ToPosition(text, iife.ReplacedSpan.End),
            iife.NewText);
        var callerInfoChanges = await CallerInfoChanges.FindAsync(solution, [documentId], newSolution, [documentId], (document, start) => (document, iife.MapOffset(start)), cancellationToken).ConfigureAwait(false);
        return CallerInfoChanges.Apply(new RefactoringResult(RefactoringStatus.Success, [edit], [], []) { NewSolution = newSolution }, callerInfoChanges, allowCallerInfoChanges);
    }

    static async Task<List<string>> NewErrorsAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        var before = await ErrorCountsAsync(oldSolution, cancellationToken).ConfigureAwait(false);
        var after = await ErrorCountsAsync(newSolution, cancellationToken).ConfigureAwait(false);
        return [.. after.Where(pair => pair.Value.Count > (before.TryGetValue(pair.Key, out var old) ? old.Count : 0)).Select(pair => pair.Value.First)];
    }

    static async Task<Dictionary<(string File, string Id), (int Count, string First)>> ErrorCountsAsync(Solution solution, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<(string File, string Id), (int Count, string First)>();
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var error in compilation?.GetDiagnostics(cancellationToken).Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ?? [])
            {
                var key = (error.Location.SourceTree?.FilePath ?? project.Name, error.Id);
                var existing = counts.TryGetValue(key, out var found) ? found : (Count: 0, First: error.ToString());
                counts[key] = (existing.Count + 1, existing.First);
            }
        }

        return counts;
    }
}
