using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Inverts the `if` under the cursor and un-nests its body textually, with no preconditions and no verification.
/// It leaves with `continue` inside a loop and with `return` anywhere else, flips comparison operators, puts a `!` in front of any other condition without parentheses, and dedents every line of the body.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveIntroduceGuardClause
{
    public static async Task<Solution> IntroduceAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync();
        var text = await document.GetTextAsync();
        var ifStatement = root!.FindToken(position).Parent!.AncestorsAndSelf().OfType<IfStatementSyntax>().First();
        var body = (BlockSyntax)ifStatement.Statement;
        var exit = ifStatement.Parent!.Parent is ForStatementSyntax or ForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax ? "continue" : "return";

        var line = text.Lines.GetLineFromPosition(ifStatement.SpanStart);
        var indentation = text.ToString(TextSpan.FromBounds(line.Start, ifStatement.SpanStart));
        var bodyLines = new List<string>();
        for (var number = text.Lines.GetLineFromPosition(body.OpenBraceToken.SpanStart).LineNumber + 1; number < text.Lines.GetLineFromPosition(body.CloseBraceToken.SpanStart).LineNumber; number++)
        {
            var bodyLine = text.ToString(text.Lines[number].Span);
            bodyLines.Add(bodyLine.StartsWith("    ", StringComparison.Ordinal) ? bodyLine[4..] : bodyLine);
        }

        var replacement = "if (" + Negated(ifStatement.Condition) + ")\n" + indentation + "    " + exit + ";\n" + string.Join("\n", bodyLines);
        return solution.WithDocumentText(documentId, text.WithChanges(new TextChange(ifStatement.Span, replacement)));
    }

    static string Negated(ExpressionSyntax condition)
        => condition switch
        {
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation => negation.Operand.ToString(),
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LessThanExpression } comparison => comparison.Left + " >= " + comparison.Right,
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.GreaterThanExpression } comparison => comparison.Left + " <= " + comparison.Right,
            _ => "!" + condition,
        };
}
