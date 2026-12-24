using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.MoveStatementIntoBranches;

/// <summary>Move Statement into Branches: copies the statement right after an <c>if</c>/<c>else if</c>/<c>else</c> chain to the end of each branch that can reach it, and removes it after the chain.</summary>
public static class MoveStatementIntoBranchesRefactoring
{
    public static Task<RefactoringResult> MoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Move Statement into Branches", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => MoveInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> MoveInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindInnermostStatement() is not { } statement || StatementList.Around(statement) is not { } list || list.Previous(statement) is not IfStatementSyntax first)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on a statement that comes right after an `if` in the same block."));
        }

        var chain = IfChain.StartingAt(first);
        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false)
            ?? FindProblem(context, chain, list, statement, cancellationToken);
        if (problem is not null)
        {
            return RefactoringResult.Refuse(problem);
        }

        return Plan(context, chain, list, statement, cancellationToken) is { } plan
            ? await plan.ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedConstruct, "The statement has a construct that can't be copied and checked, such as a member of an anonymous type or a documentation comment."));
    }

    static RefusalReason? FindProblem(CursorContext context, IfChain chain, StatementList list, StatementSyntax statement, CancellationToken cancellationToken)
    {
        if (!chain.HasElse)
        {
            return CursorContext.RefuseAt(chain.Last, RefusalCodes.UnsupportedIf, "The `if` has no `else`, so the statement would not run when no branch does.");
        }

        var receivers = Receivers(context.Model, chain);
        if (receivers.Count == 0)
        {
            return CursorContext.RefuseAt(chain.First, RefusalCodes.UnsupportedIf, "No branch can reach the statement.");
        }

        return TriviaInside.FindDirective(context.Root, TextSpan.FromBounds(chain.First.SpanStart, statement.Span.End))
            ?? OtherConfigurations.FindDifference(context.Root, [chain.First, statement], cancellationToken)
            ?? receivers.Select(branch => FindBranchProblem(context, branch)).FirstOrDefault(problem => problem is not null)
            ?? MovableStatement.FindProblem(context, list, statement, cancellationToken)
            ?? (receivers.Count > 1 ? MovableStatement.FindFunction(statement) : null);
    }

    static RefusalReason? FindBranchProblem(CursorContext context, StatementSyntax branch)
    {
        if (branch is not BlockSyntax block)
        {
            return CursorContext.RefuseAt(branch, RefusalCodes.UnsupportedIf, "This branch has no braces.");
        }

        var brace = block.CloseBraceToken.SpanStart;
        return !new Reindentation(context).StartsItsLine(brace) || context.Text.Lines.GetLineFromPosition(brace).Start <= block.OpenBraceToken.SpanStart
            ? CursorContext.RefuseAt(block.CloseBraceToken.GetLocation(), RefusalCodes.UnsupportedLayout, "The closing brace of this branch is not at the start of a line of its own.")
            : MovableStatement.FindDisposal(block);
    }

    /// <summary>The branches whose end the compiler finds reachable; in the others a copy would never run.</summary>
    static List<StatementSyntax> Receivers(SemanticModel model, IfChain chain)
        => [.. chain.Branches.Where(branch => model.AnalyzeControlFlow(branch) is not { Succeeded: true, EndPointIsReachable: false })];

    static Restructuring? Plan(CursorContext context, IfChain chain, StatementList list, StatementSyntax statement, CancellationToken cancellationToken)
    {
        var layout = new Reindentation(context);
        var receivers = Receivers(context.Model, chain).Cast<BlockSyntax>().ToList();
        var lines = MovableStatement.LinesWithComments(context, statement);
        var edits = new List<SourceEdit> { SourceEdit.Delete(context.Document.Id, statement.FullSpan) };
        foreach (var receiver in receivers)
        {
            var moved = layout.MovedTo(lines, layout.IndentationAt(statement.SpanStart), IndentationInside(layout, chain, receiver));
            var copy = receiver == receivers[^1]
                ? [.. moved]
                : RepeatedCode.FromCopies(moved, context.Text, statement, context.Model, symbol => $"copy-{receiver.SpanStart}-{symbol.Locations[0].SourceSpan.Start}", cancellationToken);
            if (copy is null)
            {
                return null;
            }

            edits.Add(SourceEdit.Insert(context.Document.Id, context.Text.Lines.GetLineFromPosition(receiver.CloseBraceToken.SpanStart).Start, [.. copy]));
        }

        var filled = chain.First.ReplaceNodes(receivers, (_, receiver) => receiver.AddStatements(statement));
        var receiverIndexes = receivers.Select(receiver => chain.Branches.ToList().IndexOf(receiver)).ToList();
        return new Restructuring(
            edits,
            context.Root.ReplaceNode(list.Container, list.With(list.Statements.Where(other => other != statement).Select(other => other == chain.First ? filled : other))),
            chain.First.SpanStart)
        {
            CopiedStatement = statement,
            FindNewCopies = newIf => LastStatements([.. IfChain.StartingAt(newIf).Branches], receiverIndexes),
        };
    }

    static IEnumerable<StatementSyntax> LastStatements(IReadOnlyList<StatementSyntax> branches, IEnumerable<int> indexes)
        => indexes.Select(index => ((BlockSyntax)branches[index]).Statements.Last());

    static string IndentationInside(Reindentation layout, IfChain chain, BlockSyntax branch)
        => branch.Statements.FirstOrDefault(statement => layout.StartsItsLine(statement.SpanStart)) is { } statement
            ? layout.IndentationAt(statement.SpanStart)
            : layout.IndentationAt(branch.CloseBraceToken.SpanStart) + layout.LevelIn(chain.First);
}
