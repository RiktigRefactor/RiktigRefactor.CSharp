using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Turns the last assignment of every branch into a <c>return</c> and deletes the <c>return</c> after the chain, the same way the real refactoring does, but with no preconditions and no verification.
/// A branch that does not end with an assignment is skipped, and a compound assignment is treated as a plain one.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveReturnFromEachBranch
{
    public static async Task<Solution> ReturnAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync();
        var text = await document.GetTextAsync();
        var name = root!.FindToken(position).Parent as IdentifierNameSyntax ?? throw new InvalidOperationException("The cursor is not on a name.");

        var (ifChain, returned) = FindChainAndReturn(name);
        var edits = new List<TextChange> { new(returned.Span, string.Empty) };
        foreach (var assignment in LastAssignmentsOf(ifChain))
        {
            edits.Add(new TextChange(TextSpan.FromBounds(assignment.SpanStart, assignment.Right.SpanStart), "return "));
            edits.Add(new TextChange(TextSpan.FromBounds(assignment.Right.Span.End, assignment.Parent!.Span.End), string.Empty));
        }

        var rewritten = text.WithChanges(edits.Where(edit => edit.Span.Length > 0 || edit.NewText!.Length > 0));
        return solution.WithDocumentText(documentId, rewritten);
    }

    static (IfStatementSyntax IfChain, ReturnStatementSyntax Returned) FindChainAndReturn(IdentifierNameSyntax name)
    {
        if (name.Parent is ReturnStatementSyntax { Parent: BlockSyntax block } returnStatement)
        {
            return ((IfStatementSyntax)block.Statements[block.Statements.IndexOf(returnStatement) - 1], returnStatement);
        }

        var statement = name.Ancestors().OfType<ExpressionStatementSyntax>().First();
        var topIf = statement.Ancestors().TakeWhile(ancestor => ancestor is BlockSyntax or IfStatementSyntax or ElseClauseSyntax).OfType<IfStatementSyntax>().Last();
        var enclosing = (BlockSyntax)topIf.Parent!;
        return (topIf, (ReturnStatementSyntax)enclosing.Statements[enclosing.Statements.IndexOf(topIf) + 1]);
    }

    static IEnumerable<AssignmentExpressionSyntax> LastAssignmentsOf(IfStatementSyntax ifChain)
    {
        foreach (var assignment in LastAssignmentIn(ifChain.Statement))
        {
            yield return assignment;
        }

        if (ifChain.Else?.Statement is IfStatementSyntax elseIf)
        {
            foreach (var assignment in LastAssignmentsOf(elseIf))
            {
                yield return assignment;
            }
        }
        else if (ifChain.Else is { } elseClause)
        {
            foreach (var assignment in LastAssignmentIn(elseClause.Statement))
            {
                yield return assignment;
            }
        }
    }

    static IEnumerable<AssignmentExpressionSyntax> LastAssignmentIn(StatementSyntax branch)
    {
        var last = branch is BlockSyntax block ? block.Statements.LastOrDefault() : branch;
        if (last is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment })
        {
            yield return assignment;
        }
    }
}
