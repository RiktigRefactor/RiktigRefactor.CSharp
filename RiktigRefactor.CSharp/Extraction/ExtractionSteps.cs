using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>The steps every extraction of a selection into a function shares, whatever form the function has.</summary>
public static class ExtractionSteps
{
    /// <summary>
    /// Extracts in the document and in every other project's copy of its file, and refuses unless all succeed with the same edits.
    /// A file that several projects compile means something in each of them, so the change must be safe, and the same, in all.
    /// </summary>
    /// <param name="extractInDocument">Extracts in one document of <paramref name="solution"/>, changing no other.</param>
    public static async Task<RefactoringResult> ExtractInEveryProjectAsync(Solution solution, DocumentId documentId, Func<DocumentId, Task<RefactoringResult>> extractInDocument, CancellationToken cancellationToken)
    {
        var unsupportedWorkspace = ConditionalSourceFiles.FindProblem(solution) ?? await InterceptorLocations.FindAsync(solution, cancellationToken).ConfigureAwait(false);
        if (unsupportedWorkspace is not null)
        {
            return RefactoringResult.Refuse(unsupportedWorkspace);
        }

        var result = await extractInDocument(documentId).ConfigureAwait(false);
        foreach (var linkedId in solution.GetDocument(documentId)!.GetLinkedDocumentIds())
        {
            var linked = await extractInDocument(linkedId).ConfigureAwait(false);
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

    /// <summary>Finds what is selected and how its variables flow, and checks the preconditions every form of function shares.</summary>
    /// <param name="findPlaceProblem">A check of where the selection is that only this form of function needs; it runs first, because it explains a refusal better than what follows from it.</param>
    public static async Task<(ExtractionPlan? Plan, RefusalReason? Problem)> AnalyzeAsync(
        Document document,
        TextSpan selectedSpan,
        ExtractionForm form,
        Func<SemanticModel, ExtractionPlan, RefusalReason?>? findPlaceProblem,
        DelegateIdentityChanges delegateIdentityChanges,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var selectionLocation = Ranges.FromSpan(document.FilePath ?? document.Name, text, selectedSpan);

        var selection = SelectedCode.Find(root!, selectedSpan, form.ExtractsStatementsOutsideBlocks);
        if (selection is null)
        {
            return (null, new RefusalReason(
                RefusalCodes.InvalidSelection,
                "The selection is not exactly one expression, or whole statements in one block.",
                selectionLocation,
                "Select a complete expression, or complete statements."));
        }

        var plan = ExtractionPlanner.Plan(model!, selection, cancellationToken);
        if (plan is null)
        {
            return (null, new RefusalReason(RefusalCodes.InvalidSelection, "Roslyn could not analyze the data flow of the selection.", selectionLocation, null));
        }

        var problem = findPlaceProblem?.Invoke(model!, plan)
            ?? ExtractionPreconditions.FindProblem(model!, plan, form, delegateIdentityChanges, cancellationToken)
            ?? await ConfigurationDependentCode.FindRefusalAsync(document.Project, $"the {form.Noun} might convert or lose a value there", cancellationToken).ConfigureAwait(false);
        return problem is null ? (plan, null) : (null, problem);
    }

    /// <summary>
    /// The plan, with the types the function returns for nullable references that are not null where it returns them, as written in <paramref name="extracted"/>, made not nullable.
    /// Returned with their declared types, they would make the code after the call warn that they may be null.
    /// </summary>
    public static async Task<ExtractionPlan> KeepingNotNullReturnsAsync(Document document, ExtractionPlan plan, ExtractedText extracted, CancellationToken cancellationToken)
    {
        if (!plan.VariablesReturned.Any(variable => ExtractionPlan.TypeOf(variable) is { IsReferenceType: true, NullableAnnotation: NullableAnnotation.Annotated }))
        {
            return plan;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var newDocument = document.WithText(text.WithChanges(extracted.Changes));
        var root = await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var model = await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var functionBody = root!.FindToken(extracted.BodyStart).Parent!.AncestorsAndSelf()
            .OfType<BlockSyntax>()
            .FirstOrDefault(block => block.Parent is BaseMethodDeclarationSyntax or AnonymousFunctionExpressionSyntax);
        var returnedNames = (functionBody?.Statements.LastOrDefault() as ReturnStatementSyntax)?.Expression switch
        {
            IdentifierNameSyntax name => [name],
            TupleExpressionSyntax tuple => tuple.Arguments.Select(argument => argument.Expression).OfType<IdentifierNameSyntax>().ToList(),
            _ => [],
        };
        if (returnedNames.Count != plan.VariablesReturned.Count)
        {
            return plan;
        }

        var returnedTypes = new Dictionary<ISymbol, ITypeSymbol>(SymbolEqualityComparer.Default);
        foreach (var (variable, name) in plan.VariablesReturned.Zip(returnedNames))
        {
            var declaredType = ExtractionPlan.TypeOf(variable);
            var returnedType = ExtractionPlan.KeepingNotNull(declaredType, model!.GetTypeInfo(name, cancellationToken).Nullability.FlowState);
            if (!SymbolEqualityComparer.IncludeNullability.Equals(returnedType, declaredType))
            {
                returnedTypes[variable] = returnedType;
            }
        }

        return returnedTypes.Count == 0 ? plan : plan with { ReturnedTypes = returnedTypes };
    }

    /// <summary>Applies <paramref name="extracted"/> to the document, and refuses unless the result compiles and everything in it means what it did.</summary>
    /// <param name="findFurtherProblem">A check of the changed document that only this form of function needs, run once the result compiles.</param>
    public static async Task<RefactoringResult> ApplyAndVerifyAsync(
        Document document,
        ExtractionPlan plan,
        ExtractionForm form,
        ExtractedText extracted,
        bool allowCallerInfoChanges,
        DelegateIdentityChanges delegateIdentityChanges,
        Func<Document, CancellationToken, Task<RefusalReason?>>? findFurtherProblem,
        CancellationToken cancellationToken)
    {
        var solution = document.Project.Solution;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var selectionLocation = Ranges.FromSpan(document.FilePath ?? document.Name, text, plan.Selection.Span);
        var newDocument = document.WithText(text.WithChanges(extracted.Changes));
        var newSolution = newDocument.Project.Solution;

        var newErrors = await CompileErrors.FindNewAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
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

        var verificationProblem = await ExtractedNameVerifier.FindProblemAsync(document, newDocument, plan, extracted, cancellationToken).ConfigureAwait(false)
            ?? await ExtractedOperationVerifier.FindProblemAsync(document, newDocument, plan, form, extracted, cancellationToken).ConfigureAwait(false);
        if (verificationProblem is not null)
        {
            return RefactoringResult.Refuse(RefusalCodes.InternalVerificationFailed, verificationProblem, selectionLocation, "Please report this as a bug.");
        }

        var furtherProblem = findFurtherProblem is null ? null : await findFurtherProblem(newDocument, cancellationToken).ConfigureAwait(false);
        var fileProblem = furtherProblem
            ?? await GeneratedFiles.FindEditedAsync(solution, newSolution, RefusalCodes.InvalidSelection, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (fileProblem is not null)
        {
            return RefactoringResult.Refuse(fileProblem);
        }

        var file = document.FilePath ?? document.Name;
        var edits = extracted.Changes.Select(change => new FileEdit(file, Ranges.ToPosition(text, change.Span.Start), Ranges.ToPosition(text, change.Span.End), change.NewText!)).ToList();
        var callerInfoChanges = await CallerInfoChanges.FindAsync(solution, [document.Id], newSolution, [document.Id], (changed, start) => (changed, extracted.MapOffset(start)), cancellationToken).ConfigureAwait(false);
        var result = CallerInfoChanges.Apply(new RefactoringResult(RefactoringStatus.Success, edits, [], []) { NewSolution = newSolution }, callerInfoChanges, allowCallerInfoChanges);
        return delegateIdentityChanges.Warn(result, selectionLocation);
    }
}
