using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Restructures `if` statements by moving their text, with no preconditions and no verification.
/// Edge-case tests must fail under these implementations, which proves they can detect a behavior change.
/// </summary>
public static class NaiveIfStatements
{
    /// <summary>Splits at the first `&amp;&amp;` in the text of the condition, and indents every line of the body.</summary>
    public static async Task<Solution> SplitAsync(Solution solution, DocumentId documentId, int position)
    {
        var (ifStatement, text) = await FindAsync<IfStatementSyntax>(solution, documentId, position);
        var operands = ifStatement.Condition.ToString().Split("&&", 2);
        var body = ifStatement.Statement.ToString().Replace("\n", "\n    ", StringComparison.Ordinal);
        return Replace(solution, documentId, text, ifStatement.Span, $"if ({operands[0].Trim()})\n{{\n    if ({operands[1].Trim()})\n    {body}\n}}\n{ifStatement.Else}");
    }

    /// <summary>Writes `&amp;&amp;` between the conditions without parentheses, un-indents every line of the inner body, and drops everything else in the outer body.</summary>
    public static async Task<Solution> JoinAsync(Solution solution, DocumentId documentId, int position)
    {
        var (outer, text) = await FindAsync<IfStatementSyntax>(solution, documentId, position);
        var inner = outer.Statement.DescendantNodesAndSelf().OfType<IfStatementSyntax>().First();
        var body = inner.Statement.ToString().Replace("\n    ", "\n", StringComparison.Ordinal);
        return Replace(solution, documentId, text, outer.Span, $"if ({outer.Condition} && {inner.Condition})\n{body}\n{inner.Else ?? outer.Else}");
    }

    /// <summary>Writes `else` before the next `if`.</summary>
    public static async Task<Solution> ChainAsync(Solution solution, DocumentId documentId, int position)
    {
        var (first, text) = await FindAsync<IfStatementSyntax>(solution, documentId, position);
        var second = first.Parent!.ChildNodes().OfType<IfStatementSyntax>().First(candidate => candidate.SpanStart > first.SpanStart);
        return Replace(solution, documentId, text, new TextSpan(second.SpanStart, 0), "else ");
    }

    /// <summary>Deletes the last statement of every branch, and writes that of the last branch after the `if`.</summary>
    public static async Task<Solution> ConsolidateAsync(Solution solution, DocumentId documentId, int position)
    {
        var (ifStatement, text) = await FindAsync<IfStatementSyntax>(solution, documentId, position);
        var copies = Branches(ifStatement).Select(LastStatement).ToList();
        var kept = copies[^1].ToString().Replace("\n    ", "\n", StringComparison.Ordinal);
        var changes = copies.Select(copy => new TextChange(copy.Span, copy.Parent is BlockSyntax ? string.Empty : "{ }"))
            .Append(new TextChange(new TextSpan(ifStatement.Span.End, 0), "\n" + kept));
        return solution.WithDocumentText(documentId, text.WithChanges(changes));
    }

    /// <summary>Writes the statement at the end of every branch, and deletes it after the `if`.</summary>
    public static async Task<Solution> MoveAsync(Solution solution, DocumentId documentId, int position)
    {
        var (statement, text) = await FindAsync<StatementSyntax>(solution, documentId, position);
        var ifStatement = statement.Parent!.ChildNodes().OfType<IfStatementSyntax>().Last(candidate => candidate.SpanStart < statement.SpanStart);
        var copy = statement.ToString().Replace("\n", "\n    ", StringComparison.Ordinal);
        var changes = Branches(ifStatement)
            .Select(branch => new TextChange(new TextSpan(branch is BlockSyntax block ? block.CloseBraceToken.SpanStart : branch.Span.End, 0), copy + "\n"))
            .Append(new TextChange(statement.Span, string.Empty));
        return solution.WithDocumentText(documentId, text.WithChanges(changes));
    }

    /// <summary>Writes the text of the first branch, or of the second if the condition has `2`, `false` or `!`, without its braces, un-indented on every line.</summary>
    public static async Task<Solution> SimplifyAsync(Solution solution, DocumentId documentId, int position)
    {
        var (ifStatement, text) = await FindAsync<IfStatementSyntax>(solution, documentId, position);
        var isFalse = ifStatement.Condition.ToString().IndexOfAny(['2', 'f', '!']) >= 0;
        var branch = isFalse ? ifStatement.Else?.Statement : ifStatement.Statement;
        var code = branch is BlockSyntax block ? string.Concat(block.Statements.Select(statement => statement.ToFullString())) : branch?.ToString() ?? string.Empty;
        return Replace(solution, documentId, text, ifStatement.Span, code.Replace("\n    ", "\n", StringComparison.Ordinal));
    }

    static async Task<(T Node, SourceText Text)> FindAsync<T>(Solution solution, DocumentId documentId, int position)
        where T : SyntaxNode
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync();
        return (root!.FindToken(position).Parent!.AncestorsAndSelf().OfType<T>().First(), await document.GetTextAsync());
    }

    static Solution Replace(Solution solution, DocumentId documentId, SourceText text, TextSpan span, string replacement)
        => solution.WithDocumentText(documentId, text.WithChanges(new TextChange(span, replacement)));

    static IEnumerable<StatementSyntax> Branches(IfStatementSyntax ifStatement) => ifStatement.Else?.Statement switch
    {
        null => [ifStatement.Statement],
        IfStatementSyntax elseIf => [ifStatement.Statement, .. Branches(elseIf)],
        var otherwise => [ifStatement.Statement, otherwise],
    };

    static StatementSyntax LastStatement(StatementSyntax branch) => branch is BlockSyntax block ? block.Statements.Last() : branch;
}
