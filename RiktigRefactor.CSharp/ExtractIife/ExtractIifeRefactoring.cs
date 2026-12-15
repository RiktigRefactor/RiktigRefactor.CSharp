using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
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
    /// <param name="allowDelegateIdentityChanges">True to extract, with a warning at the selection, when only the reference identity of a delegate or its <c>Target</c> could change, while they compare equal as before.</param>
    public static Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        bool allowCallerInfoChanges = false,
        bool allowDelegateIdentityChanges = false,
        CancellationToken cancellationToken = default)
        => ExtractionSteps.ExtractInEveryProjectAsync(
            solution,
            documentId,
            sharingDocument => ExtractInDocumentAsync(solution, sharingDocument, selectedSpan, allowCallerInfoChanges, allowDelegateIdentityChanges, cancellationToken),
            cancellationToken);

    static async Task<RefactoringResult> ExtractInDocumentAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, bool allowCallerInfoChanges, bool allowDelegateIdentityChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var delegateIdentityChanges = new DelegateIdentityChanges(allowDelegateIdentityChanges);
        var (plan, problem) = await ExtractionSteps.AnalyzeAsync(document, selectedSpan, ExtractionForm.StaticLambda, findPlaceProblem: null, delegateIdentityChanges, cancellationToken).ConfigureAwait(false);
        if (plan is null)
        {
            return RefactoringResult.Refuse(problem!);
        }

        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var iife = IifeWriter.Write(model!, text, plan);
        if (iife is null)
        {
            var selectionLocation = Ranges.FromSpan(document.FilePath ?? document.Name, text, selectedSpan);
            return RefactoringResult.Refuse(RefusalCodes.TooManyVariables, "The lambda would need more parameters than `Func` and `Action` allow.", selectionLocation);
        }

        var keepingNotNull = await ExtractionSteps.KeepingNotNullReturnsAsync(document, plan, iife, cancellationToken).ConfigureAwait(false);
        if (keepingNotNull != plan)
        {
            plan = keepingNotNull;
            iife = IifeWriter.Write(model!, text, plan)!;
        }

        return await ExtractionSteps.ApplyAndVerifyAsync(document, plan, ExtractionForm.StaticLambda, iife, allowCallerInfoChanges, delegateIdentityChanges, findFurtherProblem: null, cancellationToken).ConfigureAwait(false);
    }
}
