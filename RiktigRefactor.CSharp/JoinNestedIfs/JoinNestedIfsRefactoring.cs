using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.JoinNestedIfs;

/// <summary>Join Nested Ifs: turns <c>if (a) { if (b) { ... } }</c> into <c>if (a &amp;&amp; b) { ... }</c>.</summary>
public static class JoinNestedIfsRefactoring
{
    public static Task<RefactoringResult> JoinAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => EveryProject.RefactorAsync(
            solution,
            documentId,
            (oneProject, copy) => JoinInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
            cancellationToken);

    static async Task<RefactoringResult> JoinInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindIf() is not { } outer)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on an `if`."));
        }

        if (FindInnerIf(outer) is not { } inner)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(outer.Statement, RefusalCodes.UnsupportedIf, "The body of the `if` is not just another `if`."));
        }

        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false) ?? FindProblem(context, outer, inner, cancellationToken);
        return problem is null
            ? await Plan(context, outer, inner).ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(problem);
    }

    static IfStatementSyntax? FindInnerIf(IfStatementSyntax outer)
        => outer.Statement is BlockSyntax { Statements: [IfStatementSyntax inBlock] } ? inBlock : outer.Statement as IfStatementSyntax;

    static RefusalReason? FindProblem(CursorContext context, IfStatementSyntax outer, IfStatementSyntax inner, CancellationToken cancellationToken)
    {
        if ((outer.Else ?? inner.Else) is { } otherwise)
        {
            return CursorContext.RefuseAt(otherwise.ElseKeyword.GetLocation(), RefusalCodes.UnsupportedIf, "One of the `if` statements has an `else`, which would run in other cases in the joined `if`.");
        }

        return TriviaInside.FindDirective(context.Root, outer.Span)
            ?? OtherConfigurations.FindDifference(context.Root, [outer], cancellationToken)
            ?? TriviaInside.FindComment(context.Root, TextSpan.FromBounds(outer.SpanStart, inner.CloseParenToken.SpanStart))
            ?? TriviaInside.FindComment(context.Root, TextSpan.FromBounds(inner.Span.End, outer.Span.End))
            ?? AndOperands.FindProblem(context.Model, outer.Condition, cancellationToken)
            ?? AndOperands.FindProblem(context.Model, inner.Condition, cancellationToken)
            ?? ConditionVariables.FindProblem(context.Model, [inner.Condition], inner, outer, cancellationToken);
    }

    static Restructuring Plan(CursorContext context, IfStatementSyntax outer, IfStatementSyntax inner)
    {
        var layout = new Reindentation(context);
        var document = context.Document.Id;
        var (beforeOuter, afterOuter) = ParenthesesAround(outer.Condition);
        var (beforeInner, afterInner) = ParenthesesAround(inner.Condition);
        var joined = outer
            .WithCondition(AndOperands.Join([.. OperandsToJoin(outer.Condition), .. OperandsToJoin(inner.Condition)]))
            .WithStatement(inner.Statement);
        return new Restructuring(
            [
                SourceEdit.Insert(document, outer.Condition.SpanStart, new LiteralPiece(beforeOuter)),
                SourceEdit.Replace(document, TextSpan.FromBounds(outer.Condition.Span.End, inner.Condition.SpanStart), new LiteralPiece($"{afterOuter} && {beforeInner}")),
                SourceEdit.Insert(document, inner.Condition.Span.End, new LiteralPiece(afterInner)),
                .. layout.ReindentInPlace(TextSpan.FromBounds(inner.CloseParenToken.Span.End, inner.Span.End), layout.IndentationAt(inner.SpanStart), layout.IndentationAt(outer.SpanStart)),
                SourceEdit.Delete(document, TextSpan.FromBounds(inner.Span.End, outer.Span.End)),
            ],
            context.Root.ReplaceNode(outer, joined),
            outer.SpanStart);
    }

    static IEnumerable<ExpressionSyntax> OperandsToJoin(ExpressionSyntax condition)
        => NeedsParentheses(condition) ? [SyntaxFactory.ParenthesizedExpression(condition)] : AndOperands.Of(condition);

    static (string Before, string After) ParenthesesAround(ExpressionSyntax condition) => NeedsParentheses(condition) ? ("(", ")") : (string.Empty, string.Empty);

    /// <summary>True for an operator that binds less tightly than <c>&amp;&amp;</c>, and for a query, which takes in what follows it.</summary>
    static bool NeedsParentheses(ExpressionSyntax condition)
        => condition is AssignmentExpressionSyntax or ConditionalExpressionSyntax or QueryExpressionSyntax
            or BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalOrExpression or (int)SyntaxKind.CoalesceExpression };
}
