using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>Reorder Parameters: changes the order of a function's parameters, and updates every call so that each argument still reaches the same parameter.</summary>
public static class ReorderParametersRefactoring
{
    const string EvaluationOrderSuggestion = "Extract the arguments into variables first (`extract-variable`), or allow the order of evaluation to change (`--allow-evaluation-order-changes`).";

    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal) { ["CS0111"] = RefusalCodes.ConflictingDeclaration };

    /// <param name="parameterNames">All the parameters in the new order, without the receiver of an extension method.</param>
    /// <param name="allowEvaluationOrderChanges">True to change the order in which a call evaluates its arguments, with a warning at the call, when the refactoring would be refused otherwise.</param>
    /// <param name="allowCallerInfoChanges">True to make the change, with a warning at each call, when a call would receive different caller information.</param>
    public static async Task<RefactoringResult> ReorderAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        IReadOnlyList<string> parameterNames,
        bool allowEvaluationOrderChanges = false,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Reorder Parameters", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => ReorderInOneCopyAsync(separated, copies[0], position, parameterNames, allowEvaluationOrderChanges, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> ReorderInOneCopyAsync(Solution solution, DocumentId documentId, int position, IReadOnlyList<string> parameterNames, bool allowEvaluationOrderChanges, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var cursor = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        if (await FindFunctionAtAsync(document, position, cancellationToken).ConfigureAwait(false) is not { } function)
        {
            return RefactoringResult.Refuse(RefusalCodes.NoSymbol, "The cursor is not on a method, a constructor, a local function or a call of one.", cursor);
        }

        if (await new FunctionPreconditions(solution, function, cancellationToken).FindProblemAsync().ConfigureAwait(false) is { } problem)
        {
            return RefactoringResult.Refuse(problem);
        }

        var (order, orderProblem) = ParameterOrder.Create(function, parameterNames);
        if (order is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidOrder, orderProblem!, cursor);
        }

        var (references, refusal) = await FunctionReferences.FindAsync(ReorderedFunction.Create(solution, function), cancellationToken).ConfigureAwait(false);
        if (refusal is not null)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var plans = references!.Calls.Select(call => (Call: call, Plan: ArgumentPlan.Create(call, order.NewIndexes, cancellationToken))).ToList();
        var blocking = plans.Where(planned => planned.Plan is null || (planned.Plan.ChangesEvaluationOrder && !allowEvaluationOrderChanges)).Select(planned => planned.Call).ToList();
        if (blocking.Count > 0)
        {
            return new RefactoringResult(RefactoringStatus.Refused, [], [], [.. blocking.Select(RefuseCall)]);
        }

        var edits = await WriteEditsAsync(solution, function, order, references, plans!, cancellationToken).ConfigureAwait(false);
        var checks = new FurtherChecks(
            (rewrite, token) => ArgumentCheck.FindProblemAsync(rewrite, function, order, references.Calls, token),
            (_, _) => Task.FromResult<IReadOnlyList<CallerInfoChange>>([]));
        var result = await RewriteAndVerify.RunAsync(solution, edits, (_, _) => false, RefusalCodesForErrors, allowCallerInfoChanges, checks, cancellationToken).ConfigureAwait(false);
        return result.Status == RefactoringStatus.Success
            ? result with { Warnings = [.. result.Warnings, .. plans.Where(planned => planned.Plan!.ChangesEvaluationOrder).Select(planned => WarnAboutOrder(planned.Call)), .. FrameworkUse.FindWarnings(function), .. OutsideVisibility.FindWarnings([function], "where its calls are not updated. Where parameters have the same type, such a call still compiles, and passes the wrong values")] }
            : result;
    }

    /// <summary>The function that is declared or used at the position; a constructor can be used without its name, in <c>new(...)</c>, <c>this(...)</c> and <c>base(...)</c>.</summary>
    public static async Task<IMethodSymbol?> FindFunctionAtAsync(Document document, int position, CancellationToken cancellationToken)
    {
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var touching = root.FindToken(position);
        var token = touching.SpanStart == position || touching.Span.Contains(position) || position == 0 ? touching : root.FindToken(position - 1);
        if (!token.Span.Contains(position) && token.Span.End != position)
        {
            return null;
        }

        var creation = token.Parent switch
        {
            ConstructorInitializerSyntax initializer when token == initializer.ThisOrBaseKeyword => initializer,
            ImplicitObjectCreationExpressionSyntax implicitCreation when token == implicitCreation.NewKeyword => implicitCreation,
            SimpleNameSyntax name => CreationNamedBy(name),
            _ => null,
        };
        var symbol = creation is null
            ? await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false)
            : model.GetSymbolInfo(creation, cancellationToken).Symbol;
        return symbol is IMethodSymbol function ? (IMethodSymbol)SymbolIdentity.Normalize(function) : null;
    }

    static SyntaxNode? CreationNamedBy(SimpleNameSyntax name)
    {
        TypeSyntax type = name;
        while (type.Parent is QualifiedNameSyntax qualified && qualified.Right == type)
        {
            type = qualified;
        }

        return type.Parent is AliasQualifiedNameSyntax alias ? alias.Parent as ObjectCreationExpressionSyntax : type.Parent as ObjectCreationExpressionSyntax ?? (SyntaxNode?)(type.Parent as PrimaryConstructorBaseTypeSyntax);
    }

    static async Task<List<SourceEdit>> WriteEditsAsync(Solution solution, IMethodSymbol function, ParameterOrder order, FunctionReferences references, IEnumerable<(FunctionCall Call, ArgumentPlan Plan)> plans, CancellationToken cancellationToken)
    {
        var parameters = FunctionPreconditions.ParameterListOf(function, cancellationToken)!;
        var edits = new List<SourceEdit>
        {
            ListReordering.Write(solution.GetDocumentId(parameters.SyntaxTree)!, await parameters.SyntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false), parameters.Parameters, order.OldIndexes),
        };
        foreach (var (document, documented) in references.Documentation)
        {
            edits.Add(ListReordering.Write(document, await documented.SyntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false), documented.Parameters, order.OldIndexes));
        }

        foreach (var (call, plan) in plans)
        {
            if (plan.Reorders)
            {
                edits.Add(ListReordering.Write(call.Document, await call.Node.SyntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false), call.Arguments, plan.NewOrder));
            }

            edits.AddRange(call.Arguments.Skip(plan.FirstNamed).Where(argument => argument.NameColon is null).Select(argument => WriteName(call, argument)));
        }

        return edits;
    }

    static SourceEdit WriteName(FunctionCall call, ArgumentSyntax argument)
    {
        var parameter = call.OperationOf(argument)!.Parameter!;
        var isKeyword = SyntaxFacts.GetKeywordKind(parameter.Name) != SyntaxKind.None || parameter.Name == "await";
        var name = isKeyword ? "@" + parameter.Name : parameter.Name;
        return SourceEdit.Insert(call.Document, argument.SpanStart, new NamePiece(name, new BindsToOriginal(parameter)), new LiteralPiece(": "));
    }

    static RefusalReason RefuseCall(FunctionCall call)
        => new(
            RefusalCodes.EvaluationOrder,
            "The arguments of this call would be evaluated in another order, which may matter, and they can't be named to keep the order.",
            Ranges.FromLocation(call.Node.GetLocation()),
            EvaluationOrderSuggestion);

    static Warning WarnAboutOrder(FunctionCall call)
        => new(WarningCodes.EvaluationOrderChanged, "The arguments of this call are evaluated in another order, which may change behavior.", Ranges.FromLocation(call.Node.GetLocation()));
}
