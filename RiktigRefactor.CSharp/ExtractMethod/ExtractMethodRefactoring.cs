using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// Extract Method: moves a selected expression or statements into a new private method declared after the enclosing member, and calls it where the selection was.
/// It is Extract IIFE with a name and a new home: variables from outside are passed in as parameters, and those the selection assigns and the code after it reads are returned.
/// </summary>
public static class ExtractMethodRefactoring
{
    /// <param name="allowCallerInfoChanges">True to extract, with a warning at each call, when a call would receive different caller information.</param>
    /// <param name="allowDelegateIdentityChanges">True to extract, with a warning at the selection, when only the reference identity of a delegate or its <c>Target</c> could change, while they compare equal as before.</param>
    public static Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        string newName,
        bool allowCallerInfoChanges = false,
        bool allowDelegateIdentityChanges = false,
        CancellationToken cancellationToken = default)
        => MethodName.FindProblem(newName) is { } nameProblem
            ? Task.FromResult(RefactoringResult.Refuse(nameProblem))
            : ExtractionSteps.ExtractInEveryProjectAsync(
                solution,
                documentId,
                sharingDocument => ExtractInDocumentAsync(solution, sharingDocument, selectedSpan, newName, allowCallerInfoChanges, allowDelegateIdentityChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ExtractInDocumentAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string newName, bool allowCallerInfoChanges, bool allowDelegateIdentityChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var delegateIdentityChanges = new DelegateIdentityChanges(allowDelegateIdentityChanges);
        var (plan, problem) = await ExtractionSteps.AnalyzeAsync(
            document,
            selectedSpan,
            ExtractionForm.Method,
            (planModel, planned) => MethodPreconditions.FindPlaceProblem(planned, MethodHome.Find(planModel, planned, cancellationToken)),
            delegateIdentityChanges,
            cancellationToken).ConfigureAwait(false);
        if (plan is null)
        {
            return RefactoringResult.Refuse(problem!);
        }

        if (await FindInputErrorAsync(document, cancellationToken).ConfigureAwait(false) is { } inputError)
        {
            return RefactoringResult.Refuse(inputError);
        }

        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var home = MethodHome.Find(model, plan, cancellationToken)!;
        var unsafeToExtract = MethodPreconditions.FindProblem(model, plan, home, delegateIdentityChanges, cancellationToken)
            ?? await MethodName.FindCollisionAsync(solution, model, plan, home, newName, cancellationToken).ConfigureAwait(false);
        if (unsafeToExtract is not null)
        {
            return RefactoringResult.Refuse(unsafeToExtract);
        }

        var extracted = MethodWriter.Write(model, text, plan, home, newName);
        var keepingNotNull = await ExtractionSteps.KeepingNotNullReturnsAsync(document, plan, extracted, cancellationToken).ConfigureAwait(false);
        if (keepingNotNull != plan)
        {
            plan = keepingNotNull;
            extracted = MethodWriter.Write(model, text, plan, home, newName);
        }

        return await ExtractionSteps.ApplyAndVerifyAsync(
            document,
            plan,
            ExtractionForm.Method,
            extracted,
            allowCallerInfoChanges,
            delegateIdentityChanges,
            (newDocument, token) => MethodVerifier.FindProblemAsync(document, newDocument, plan, home, extracted, token),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Code that does not compile has no certain meaning, and its errors hide those the change would add,
    /// since the check after extracting can only compare errors before and after.
    /// </summary>
    static async Task<RefusalReason?> FindInputErrorAsync(Document document, CancellationToken cancellationToken)
    {
        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var error = compilation?.GetDiagnostics(cancellationToken).FirstOrDefault(CompileErrors.IsError);
        return error is null
            ? null
            : new RefusalReason(
                RefusalCodes.InputHasErrors,
                $"The project does not compile, so the meaning of its code can't be known: {error.Id}: {error.GetMessage(CultureInfo.InvariantCulture)}",
                error.Location.IsInSource ? Ranges.FromLocation(error.Location) : null,
                "Fix the compile errors first.");
    }
}
