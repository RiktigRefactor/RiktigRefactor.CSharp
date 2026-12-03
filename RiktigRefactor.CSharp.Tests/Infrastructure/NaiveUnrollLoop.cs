using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Repeats the body once per iteration with the loop variable's name replaced by the iteration's value text, and checks nothing.
/// The copies are pasted next to each other, without a block around each, and the loop's own header is not evaluated.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveUnrollLoop
{
    const int IterationLimit = 1000;

    public static async Task<Solution> UnrollAsync(Solution solution, DocumentId documentId, int position)
    {
        var document = solution.GetDocument(documentId)!;
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false);
        var text = await document.GetTextAsync().ConfigureAwait(false);
        var loop = root!.FindToken(position).Parent!.AncestorsAndSelf().First(node => node is ForStatementSyntax or ForEachStatementSyntax);

        var (variableName, values, body) = loop switch
        {
            ForEachStatementSyntax forEach => (forEach.Identifier.ValueText, ElementTexts(forEach), forEach.Statement),
            _ => ReadFor((ForStatementSyntax)loop),
        };

        var copies = values.Select(value => Substitute(body, variableName, value));
        var lineText = text.Lines.GetLineFromPosition(loop.SpanStart).ToString();
        var indentation = lineText[..(lineText.Length - lineText.TrimStart().Length)];
        var newText = string.Join("\n" + indentation, copies);
        return document.WithText(text.WithChanges(new TextChange(loop.Span, newText))).Project.Solution;
    }

    static List<string> ElementTexts(ForEachStatementSyntax forEach)
        => forEach.Expression switch
        {
            ArrayCreationExpressionSyntax { Initializer: { } initializer } => [.. initializer.Expressions.Select(element => element.ToString())],
            ImplicitArrayCreationExpressionSyntax { Initializer: { } initializer } => [.. initializer.Expressions.Select(element => element.ToString())],
            _ => throw new InvalidOperationException("The naive implementation only reads array creation expressions."),
        };

    static (string VariableName, List<string> Values, StatementSyntax Body) ReadFor(ForStatementSyntax forStatement)
    {
        var declarator = forStatement.Declaration!.Variables.Single();
        var current = int.Parse(declarator.Initializer!.Value.ToString(), CultureInfo.InvariantCulture);
        var condition = (BinaryExpressionSyntax)forStatement.Condition!;
        var bound = int.Parse(condition.Right.ToString(), CultureInfo.InvariantCulture);
        var step = ReadStep(forStatement.Incrementors.Single().ToString());
        var values = new List<string>();
        while (Holds(condition.Kind(), current, bound) && values.Count < IterationLimit)
        {
            values.Add(current.ToString(CultureInfo.InvariantCulture));
            current += step;
        }

        return (declarator.Identifier.ValueText, values, forStatement.Statement);
    }

    static int ReadStep(string incrementor)
    {
        if (incrementor.Contains("++", StringComparison.Ordinal))
        {
            return 1;
        }

        if (incrementor.Contains("--", StringComparison.Ordinal))
        {
            return -1;
        }

        var amount = int.Parse(incrementor[(incrementor.IndexOf('=', StringComparison.Ordinal) + 1)..].Trim(), CultureInfo.InvariantCulture);
        return incrementor.Contains("-=", StringComparison.Ordinal) ? -amount : amount;
    }

    static bool Holds(SyntaxKind comparison, int value, int bound)
        => comparison switch
        {
            SyntaxKind.LessThanExpression => value < bound,
            SyntaxKind.LessThanOrEqualExpression => value <= bound,
            SyntaxKind.GreaterThanExpression => value > bound,
            SyntaxKind.GreaterThanOrEqualExpression => value >= bound,
            _ => throw new InvalidOperationException("The naive implementation only reads comparisons."),
        };

    static string Substitute(StatementSyntax body, string variableName, string value)
    {
        var tokens = body.DescendantTokens().Where(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == variableName && token.Parent is IdentifierNameSyntax);
        var replaced = body.ReplaceTokens(tokens, (token, _) => SyntaxFactory.Identifier(token.LeadingTrivia, value, token.TrailingTrivia));
        if (replaced is BlockSyntax block)
        {
            return string.Concat(block.Statements.Select(statement => statement.ToFullString())).Trim();
        }

        return replaced.ToString();
    }
}
