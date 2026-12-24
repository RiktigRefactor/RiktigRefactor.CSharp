using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.SplitAndCondition;

/// <summary>Split And-Condition: turns <c>if (a &amp;&amp; b) { ... }</c> into <c>if (a) { if (b) { ... } }</c>, splitting at the first <c>&amp;&amp;</c>.</summary>
public static class SplitAndConditionRefactoring
{
    public static Task<RefactoringResult> SplitAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Split And-Condition", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => SplitInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> SplitInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindIf() is not { } ifStatement)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on an `if`."));
        }

        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false) ?? FindProblem(context, ifStatement, cancellationToken);
        return problem is null
            ? await Plan(context, ifStatement).ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(problem);
    }

    static RefusalReason? FindProblem(CursorContext context, IfStatementSyntax ifStatement, CancellationToken cancellationToken)
    {
        var condition = AndOperands.WithoutParentheses(ifStatement.Condition);
        var operands = AndOperands.Of(condition);
        if (operands.Count < 2)
        {
            return CursorContext.RefuseAt(ifStatement.Condition, RefusalCodes.UnsupportedCondition, "The condition is not an `&&` of two or more operands.");
        }

        if (ifStatement.Else is { } otherwise)
        {
            return CursorContext.RefuseAt(otherwise.ElseKeyword.GetLocation(), RefusalCodes.UnsupportedIf, "The `if` has an `else`, which would have to run when either condition is false.");
        }

        return TriviaInside.FindDirective(context.Root, ifStatement.Span)
            ?? OtherConfigurations.FindDifference(context.Root, [ifStatement], cancellationToken)
            ?? AndOperands.FindProblem(context.Model, condition, cancellationToken)
            ?? ConditionVariables.FindProblem(context.Model, operands.Skip(1), ifStatement, ifStatement, cancellationToken);
    }

    static Restructuring Plan(CursorContext context, IfStatementSyntax ifStatement)
    {
        var operands = AndOperands.Of(AndOperands.WithoutParentheses(ifStatement.Condition));
        var rest = operands.Skip(1).ToList();
        var inner = ifStatement.WithCondition(AndOperands.Join(rest));
        var outer = ifStatement.WithCondition(operands[0]).WithStatement(SyntaxFactory.Block(inner));
        return new Restructuring(
            [.. Edits(context, ifStatement, operands[0].Span, TextSpan.FromBounds(rest[0].SpanStart, rest[^1].Span.End))],
            context.Root.ReplaceNode(ifStatement, outer),
            ifStatement.SpanStart);
    }

    static IEnumerable<SourceEdit> Edits(CursorContext context, IfStatementSyntax ifStatement, TextSpan first, TextSpan rest)
    {
        var layout = new Reindentation(context);
        var document = context.Document.Id;
        var indentation = layout.IndentationAt(ifStatement.SpanStart);
        var innerIndentation = indentation + layout.LevelIn(ifStatement);
        var lineBreak = layout.LineBreakAt(ifStatement.SpanStart);
        var beforeBrace = HasBraceOnHeaderLine(context.Text, ifStatement) ? " " : lineBreak + indentation;
        var end = EndOfLastLine(context.Text, ifStatement);
        return
        [
            SourceEdit.Delete(document, TextSpan.FromBounds(ifStatement.OpenParenToken.Span.End, first.Start)),
            SourceEdit.Replace(document, TextSpan.FromBounds(first.End, rest.Start), new LiteralPiece($"){beforeBrace}{{{lineBreak}{innerIndentation}if (")),
            SourceEdit.Delete(document, TextSpan.FromBounds(rest.End, ifStatement.CloseParenToken.SpanStart)),
            .. layout.ReindentInPlace(TextSpan.FromBounds(ifStatement.CloseParenToken.Span.End, ifStatement.Span.End), indentation, innerIndentation),
            SourceEdit.Insert(document, end, new LiteralPiece($"{lineBreak}{indentation}}}")),
        ];
    }

    static bool HasBraceOnHeaderLine(SourceText text, IfStatementSyntax ifStatement)
        => ifStatement.Statement is BlockSyntax block
            && text.Lines.GetLineFromPosition(block.OpenBraceToken.SpanStart).LineNumber == text.Lines.GetLineFromPosition(ifStatement.CloseParenToken.SpanStart).LineNumber;

    /// <summary>The end of the statement, or of the comment after it on its last line.</summary>
    static int EndOfLastLine(SourceText text, IfStatementSyntax ifStatement)
    {
        var line = text.Lines.GetLineFromPosition(ifStatement.Span.End);
        var comment = ifStatement.GetTrailingTrivia().LastOrDefault(trivia => Comments.IsComment(trivia) && trivia.Span.End <= line.End);
        var nextToken = ifStatement.GetLastToken().GetNextToken(includeZeroWidth: true);
        return comment == default || nextToken.SpanStart < line.End ? ifStatement.Span.End : comment.Span.End;
    }
}
