using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>
/// What Change Comment and Remove Comment share.
/// The code of the file stays the same in every project (<see cref="CommentEdit"/>), so no name can bind to something else, and only what else reads the text of the file is checked here.
/// </summary>
static class CommentChange
{
    /// <param name="newText">The new comment, or null to delete the old one.</param>
    public static async Task<RefactoringResult> RunAsync(Solution solution, DocumentId documentId, TextSpan selection, string? newText, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var file = new CommentedFile(document.FilePath ?? document.Name, await document.GetTextAsync(cancellationToken).ConfigureAwait(false));
        IReadOnlyList<DocumentId> copies = [documentId, .. document.GetLinkedDocumentIds()];
        var roots = new List<SyntaxNode>();
        foreach (var copy in copies)
        {
            roots.Add((await solution.GetDocument(copy)!.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!);
        }

        var (edit, refusal) = CommentEdit.Plan(file, roots, selection, newText);
        if (edit is null)
        {
            return RefactoringResult.Refuse(refusal!);
        }

        var changed = SourceText.From(edit.FileText, file.Text.Encoding, file.Text.ChecksumAlgorithm);
        var newSolution = copies.Aggregate(solution, (current, copy) => current.WithDocumentText(copy, changed));
        var (unloaded, unloadedCall) = UnloadedCode.FindProblems(solution, file, roots, edit, cancellationToken);
        var refused = unloaded ?? (allowCallerInfoChanges ? null : unloadedCall);
        if ((refused ?? await FindProblemAsync(solution, newSolution, cancellationToken).ConfigureAwait(false)) is { } problem)
        {
            return RefactoringResult.Refuse(problem);
        }

        // A line break in a comment can be an error, as in a string interpolation before C# 11.
        if (await CompileErrors.FindNewAsync(solution, newSolution, cancellationToken).ConfigureAwait(false) is [var error, ..])
        {
            return RefactoringResult.Refuse(RefusalCodes.WouldIntroduceErrors, $"The change would not compile: {error.Id}: {error.GetMessage(CultureInfo.InvariantCulture)}", Ranges.FromLocation(error.Location));
        }

        var callerInfoChanges = await CallerInfoChanges.FindAsync(solution, copies, newSolution, copies, (copy, start) => Map(edit, copy, start), cancellationToken).ConfigureAwait(false);
        var fileEdit = new FileEdit(file.Path, Ranges.ToPosition(file.Text, edit.Span.Start), Ranges.ToPosition(file.Text, edit.Span.End), edit.NewText);
        IEnumerable<Warning> warnings = unloadedCall is null ? edit.Warnings : [.. edit.Warnings, new Warning(WarningCodes.CallerInfoChanged, unloadedCall.Message, unloadedCall.Location)];
        var result = new RefactoringResult(RefactoringStatus.Success, [fileEdit], [.. warnings], []) { NewSolution = newSolution };
        return CallerInfoChanges.Apply(result, [.. callerInfoChanges.Distinct()], allowCallerInfoChanges);
    }

    static async Task<RefusalReason?> FindProblemAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
        => await GeneratedFiles.FindEditedAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await InterceptorLocations.FindAsync(oldSolution, cancellationToken).ConfigureAwait(false)
            ?? await FindReadingGeneratorAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false);

    static async Task<RefusalReason?> FindReadingGeneratorAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        if (await GeneratedSources.FindChangeAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false) is { } change)
        {
            return new RefusalReason(RefusalCodes.CodeWouldChange, $"A source generator reads the file, with its comments or as a whole, such as to name a place in it. {change.Message}", null, "Change the comment by hand, and compare what the generator writes.");
        }

        return null;
    }

    static (DocumentId Document, int Start)? Map(CommentEdit edit, DocumentId document, int start)
        => start < edit.Span.Start ? (document, start)
            : start >= edit.Span.End ? (document, start + edit.NewText.Length - edit.Span.Length)
            : null;
}
