using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The library with one reason to refuse taken out, which some test case should notice.</summary>
/// <param name="File">The changed file, relative to the library.</param>
/// <param name="Rule">What was taken out: the method it is in and its first words, which stay the same when other code changes.</param>
/// <param name="Text">The file without it.</param>
public record Mutant(string File, string Rule, string Text)
{
    const int LongestRule = 110;

    static readonly HashSet<string> MethodsThatRefuse = new(StringComparer.Ordinal) { "Refuse", "Refused", "RefuseAt", "BindingChanged", "Changed", "Collision", "RefuseConditional", "Internal", "Failed" };

    static readonly HashSet<string> TypesOfReasons = new(StringComparer.Ordinal) { "RefusalReason", "Problem" };

    /// <summary>
    /// Each check in a file, taken out in turn: an <c>if</c> statement that only refuses, a refusal in a conditional expression, and a check in a chain of <c>??</c>.
    /// </summary>
    public static IEnumerable<Mutant> Of(string file, string text)
    {
        var root = CSharpSyntaxTree.ParseText(text).GetRoot();
        foreach (var node in root.DescendantNodes())
        {
            var (removed, replacement) = node switch
            {
                IfStatementSyntax { Else: null } statement when OnlyRefuses(statement) && !IsExperimentalGate(statement) => (statement, ";"),
                ConditionalExpressionSyntax conditional when IsRefusal(conditional.WhenTrue) != IsRefusal(conditional.WhenFalse) => (conditional, $"({(IsRefusal(conditional.WhenTrue) ? conditional.WhenFalse : conditional.WhenTrue)})"),
                ExpressionSyntax check when IsCheckInChain(check) => ((SyntaxNode?)check, "null"),
                _ => (null, string.Empty),
            };
            if (removed is not null)
            {
                yield return new Mutant(file, Describe(removed), text.Remove(removed.SpanStart, removed.Span.Length).Insert(removed.SpanStart, replacement));
            }
        }
    }

    /// <summary>The cases all opt in; <see cref="ExperimentalRefactoringsTests"/> has the tests of this.</summary>
    static bool IsExperimentalGate(IfStatementSyntax statement) => statement.Condition.ToString().StartsWith("ExperimentalRefactorings.", StringComparison.Ordinal);

    static bool OnlyRefuses(IfStatementSyntax statement)
        => (statement.Statement is BlockSyntax { Statements: [var only] } ? only : statement.Statement) is ReturnStatementSyntax { Expression: { } returned }
            && (IsRefusal(returned) || IsProblemInWords(returned) || returned is IdentifierNameSyntax || (returned is TupleExpressionSyntax { Arguments: [{ Expression: LiteralExpressionSyntax }, { Expression: { } reason }] } && IsRefusal(reason)));

    static bool IsProblemInWords(ExpressionSyntax returned)
        => returned is LiteralExpressionSyntax { RawKind: (int)SyntaxKind.StringLiteralExpression } or InterpolatedStringExpressionSyntax
            && returned.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText.StartsWith("Find", StringComparison.Ordinal) == true;

    static bool IsRefusal(ExpressionSyntax expression) => expression switch
    {
        ObjectCreationExpressionSyntax { Type: SimpleNameSyntax type } => TypesOfReasons.Contains(type.Identifier.ValueText),
        InvocationExpressionSyntax { Expression: SimpleNameSyntax method } => MethodsThatRefuse.Contains(method.Identifier.ValueText),
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } => MethodsThatRefuse.Contains(access.Name.Identifier.ValueText),
        TupleExpressionSyntax { Arguments: [{ Expression: MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "RefusalCodes" } } }, ..] } => true,
        WithExpressionSyntax copy => IsRefusal(copy.Expression) || copy.Expression is IdentifierNameSyntax,
        _ => false,
    };

    /// <summary>The checks of a chain are its operands; the chain is one of method calls, in a method that returns a reason.</summary>
    static bool IsCheckInChain(ExpressionSyntax check)
        => check is InvocationExpressionSyntax or AwaitExpressionSyntax or ParenthesizedExpressionSyntax
            && check.Parent is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceExpression } chain
            && (chain.Left == check || chain.Right == check)
            && chain.Ancestors().OfType<MemberDeclarationSyntax>().First().ToString().Contains("Reason", StringComparison.Ordinal);

    static string Describe(SyntaxNode removed)
    {
        var method = removed.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText ?? "(none)";
        var rule = removed is IfStatementSyntax statement ? statement.Condition.ToString() : removed is ConditionalExpressionSyntax conditional ? conditional.Condition.ToString() : removed.ToString();
        var words = string.Join(' ', rule.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return $"{method}: {(words.Length <= LongestRule ? words : words[..LongestRule] + "...")}";
    }
}
