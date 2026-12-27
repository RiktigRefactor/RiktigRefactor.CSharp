using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>
/// Remove Unused Returned Value: takes a value that no caller reads out of the tuple that a function returns, and out of every place that takes the tuple apart.
/// A value that is left alone is returned by itself.
/// </summary>
public static class RemoveUnusedReturnedValueRefactoring
{
    public static async Task<RefactoringResult> RemoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Remove Unused Returned Value", experimental) is { } notAllowed)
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
            (separated, copies) => RemoveInOneCopyAsync(separated, copies[0], position, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> RemoveInOneCopyAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var cursor = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (ReturnedValue.Find(cursor.Model, position, cancellationToken) is not { } value)
        {
            return RefactoringResult.Refuse(cursor.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on a value in `return (a, b);`, or on the variable that receives it in `var (a, b) = F();`."));
        }

        if (await new FunctionPreconditions(solution, value.Function, cancellationToken).FindProblemAsync().ConfigureAwait(false) is { } functionProblem)
        {
            return RefactoringResult.Refuse(functionProblem);
        }

        var model = (await solution.GetDocument(value.Function.DeclaringSyntaxReferences[0].SyntaxTree)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var (function, returnProblem) = ReturningFunction.Read(solution, value.Function, model, cancellationToken);
        if ((returnProblem ?? function!.FindProblem(value.Index, cancellationToken)) is { } problem)
        {
            return RefactoringResult.Refuse(problem);
        }

        var (references, referenceProblem) = await FunctionReferences.FindAsync(ReorderedFunction.Create(solution, value.Function), cancellationToken).ConfigureAwait(false);
        if (referenceProblem is not null)
        {
            return RefactoringResult.Refuse(referenceProblem);
        }

        var received = new List<ReceivedValues>();
        foreach (var call in references!.Calls)
        {
            if (ReceivedValues.Of(call) is not { } values)
            {
                return RefactoringResult.Refuse(CursorContext.RefuseAt(call.Node, RefusalCodes.VariableIsRead, "The call uses the tuple as a whole, and does not take it apart in a statement of its own, such as `var (a, b) = F();`."));
            }

            received.Add(values);
        }

        if (received.Select(values => values.FindProblem(value.Index, cancellationToken)).FirstOrDefault(found => found is not null) is { } callProblem)
        {
            return RefactoringResult.Refuse(callProblem);
        }

        if (function!.Returned.Concat(received.Select(values => values.Assignment).OfType<ExpressionSyntax>()).Select(changed => ConfigurationDependentCode.FindInMember(changed, solution)).FirstOrDefault(found => found is not null) is { } configurationProblem)
        {
            return RefactoringResult.Refuse(configurationProblem);
        }

        var deleted = DeletedCode(function!, received, value.Index).ToList();
        var result = await RewriteAndVerify.RunAsync(
            solution,
            [.. function!.Edits(value.Index), .. received.SelectMany(values => values.Edits(value.Index, cancellationToken))],
            (name, _) => deleted.Any(node => node.SyntaxTree == name.SyntaxTree && node.Span.Contains(name.Span)),
            allowCallerInfoChanges,
            RewriteAndVerify.NoFurtherChecks with { FindProblemAsync = new RemovedValueCheck(function, received, value.Index).FindProblemAsync },
            cancellationToken).ConfigureAwait(false);
        return result
            .WithWarnings(FrameworkUse.FindWarnings(value.Function))
            .WithWarnings(OutsideVisibility.FindWarnings([value.Function], "where its calls are not updated, and would take apart a value that is no longer there"));
    }

    /// <summary>The code that goes away on purpose: the value, its type and its targets, and the names of what is left alone.</summary>
    static IEnumerable<SyntaxNode> DeletedCode(ReturningFunction function, IReadOnlyList<ReceivedValues> received, int index)
    {
        var leavesOne = function.Type.Elements.Count == 2;
        yield return function.Type.Elements[index];
        foreach (var tuple in function.Returned)
        {
            yield return tuple.Arguments[index];
            if (leavesOne && tuple.Arguments[1 - index].NameColon is { } name)
            {
                yield return name;
            }
        }

        foreach (var left in received.Select(values => values.Assignment?.Left).OfType<ExpressionSyntax>())
        {
            var targets = ReceivedValues.TargetsOf(left);
            yield return targets[index].Parent as ArgumentSyntax ?? targets[index];
            if (left is DeclarationExpressionSyntax declaration)
            {
                yield return declaration.Type;
            }

            if (leavesOne && targets[1 - index] is IdentifierNameSyntax { Identifier.ValueText: "_" } or DeclarationExpressionSyntax { Designation: DiscardDesignationSyntax })
            {
                yield return targets[1 - index];
            }
        }
    }
}
