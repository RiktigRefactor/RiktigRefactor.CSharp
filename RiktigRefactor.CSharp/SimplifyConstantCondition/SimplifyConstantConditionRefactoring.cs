using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.SimplifyConstantCondition;

/// <summary>Simplify Constant Condition: replaces an <c>if</c> whose condition is decided by literals alone, such as <c>1 == 2</c>, with the branch that runs.</summary>
public static class SimplifyConstantConditionRefactoring
{
    public static Task<RefactoringResult> SimplifyAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Simplify Constant Condition", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => SimplifyInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> SimplifyInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindIf() is not { } ifStatement)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on an `if`."));
        }

        if (ConstantCondition.Evaluate(context.Model, ifStatement.Condition, cancellationToken) is not { } value)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(ifStatement.Condition, RefusalCodes.UnsupportedCondition, "The condition is not decided by literals alone, such as `true`, `1 == 2` or `!(\"a\" == \"b\")`."));
        }

        var dropped = value ? ifStatement.Else?.Statement : ifStatement.Statement;
        var replacement = new BranchInPlaceOfIf(context, ifStatement, value ? ifStatement.Statement : ifStatement.Else?.Statement);
        if (replacement.LeavesNoTopLevelStatement)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(ifStatement.IfKeyword.GetLocation(), RefusalCodes.UnsupportedIf, "The `if` is the only top-level statement, so without it the program would begin somewhere else, or not at all."));
        }

        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false)
            ?? TriviaInside.FindDirective(context.Root, replacement.Replaced)
            ?? OtherConfigurations.FindDifference(context.Root, [ifStatement], cancellationToken)
            ?? (dropped is null ? null : DroppedCode.FindProblem(context.Model, ifStatement, dropped, cancellationToken));
        if (problem is not null)
        {
            return RefactoringResult.Refuse(problem);
        }

        var restructuring = new Restructuring(replacement.Edits(), replacement.ExpectedRoot(), replacement.PositionThatStays)
        {
            DeletedCode = [ifStatement.Condition, .. dropped is null ? Array.Empty<SyntaxNode>() : [dropped]],
        };
        return await restructuring.ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }
}
