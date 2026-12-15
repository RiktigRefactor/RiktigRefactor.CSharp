using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// What the user selected: one expression, or a contiguous run of whole statements in one block.
/// </summary>
/// <param name="Span">The selection without surrounding whitespace and comments: from the first selected token to the last.</param>
/// <param name="Expression">The selected expression, or null when statements are selected.</param>
/// <param name="Statements">The selected statements, or empty when an expression is selected.</param>
public record SelectedCode(TextSpan Span, ExpressionSyntax? Expression, IReadOnlyList<StatementSyntax> Statements)
{
    public bool IsExpression => Expression is not null;

    public IEnumerable<SyntaxNode> TopLevelNodes => Expression is { } expression ? [expression] : Statements;

    /// <summary>Finds the expression or statements that <paramref name="span"/> covers exactly, ignoring whitespace and comments at its ends.</summary>
    /// <param name="outsideBlocks">
    /// True to also find statements of a `switch` section, and a statement that is the body of an `if`, `else`, loop, `using` or `lock` without braces, which a single statement can replace.
    /// </param>
    /// <returns>Null when the span cuts through a token, or does not cover exactly one expression or whole statements of one statement list.</returns>
    public static SelectedCode? Find(SyntaxNode root, TextSpan span, bool outsideBlocks = false)
    {
        if (TrimToTokens(root, span) is not var (first, last))
        {
            return null;
        }

        var trimmed = TextSpan.FromBounds(first.SpanStart, last.Span.End);
        var sameSpan = first.Parent!.AncestorsAndSelf().Where(node => node.Span == trimmed).ToList();
        var statement = sameSpan.OfType<StatementSyntax>().FirstOrDefault(candidate => IsInStatementList(candidate, outsideBlocks));
        if (statement is not null)
        {
            return new SelectedCode(trimmed, null, [statement]);
        }

        var expression = sameSpan.OfType<ExpressionSyntax>().LastOrDefault();
        if (expression is not null)
        {
            return expression.Parent is ExpressionStatementSyntax expressionStatement && IsInStatementList(expressionStatement, outsideBlocks)
                ? new SelectedCode(expressionStatement.Span, null, [expressionStatement])
                : new SelectedCode(trimmed, expression, []);
        }

        return FindStatementRun(first, last, trimmed, outsideBlocks);
    }

    /// <summary>
    /// True when a call statement can replace <paramref name="statement"/> and the statements next to it.
    /// A block of its own as the body of an `if` or a loop is not one, because the braces are not part of the statements it holds.
    /// </summary>
    static bool IsInStatementList(StatementSyntax statement, bool outsideBlocks) => statement.Parent switch
    {
        BlockSyntax => true,
        SwitchSectionSyntax => outsideBlocks,
        IfStatementSyntax or ElseClauseSyntax or WhileStatementSyntax or DoStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or UsingStatementSyntax or LockStatementSyntax
            => outsideBlocks && statement is not BlockSyntax,
        _ => false,
    };

    static SyntaxList<StatementSyntax> StatementsAround(StatementSyntax statement) => statement.Parent switch
    {
        BlockSyntax block => block.Statements,
        SwitchSectionSyntax section => section.Statements,
        _ => SyntaxFactory.SingletonList(statement),
    };

    static SelectedCode? FindStatementRun(SyntaxToken first, SyntaxToken last, TextSpan trimmed, bool outsideBlocks)
    {
        var firstStatement = first.Parent!.AncestorsAndSelf().OfType<StatementSyntax>()
            .FirstOrDefault(candidate => candidate.SpanStart == trimmed.Start && IsInStatementList(candidate, outsideBlocks));
        var lastStatement = last.Parent!.AncestorsAndSelf().OfType<StatementSyntax>()
            .FirstOrDefault(candidate => candidate.Span.End == trimmed.End && IsInStatementList(candidate, outsideBlocks));
        if (firstStatement is null || lastStatement is null || firstStatement.Parent != lastStatement.Parent || firstStatement.Parent is not (BlockSyntax or SwitchSectionSyntax))
        {
            return null;
        }

        var statements = StatementsAround(firstStatement);
        var firstIndex = statements.IndexOf(firstStatement);
        var lastIndex = statements.IndexOf(lastStatement);
        if (firstIndex > lastIndex)
        {
            return null;
        }

        return new SelectedCode(trimmed, null, [.. statements.Skip(firstIndex).Take(lastIndex - firstIndex + 1)]);
    }

    static (SyntaxToken First, SyntaxToken Last)? TrimToTokens(SyntaxNode root, TextSpan span)
    {
        if (span.IsEmpty)
        {
            return null;
        }

        var first = root.FindToken(span.Start);
        if (first.Span.End <= span.Start)
        {
            first = first.GetNextToken();
        }

        var last = root.FindToken(span.End - 1);
        if (last.SpanStart >= span.End)
        {
            last = last.GetPreviousToken();
        }

        var cutsThroughToken = first.SpanStart < span.Start || last.Span.End > span.End;
        if (first.IsKind(SyntaxKind.None) || last.IsKind(SyntaxKind.None) || cutsThroughToken || first.SpanStart > last.SpanStart)
        {
            return null;
        }

        return (first, last);
    }
}
