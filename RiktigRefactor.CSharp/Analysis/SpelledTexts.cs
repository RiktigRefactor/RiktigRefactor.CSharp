using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Collects the texts that the code of a file spells: literals, what `nameof` gives, and constants that `+` or an interpolated string joins, with each other or with values that are not known.</summary>
/// <param name="renamed">A declaration whose `nameof` follows a rename, so what it gives is not spelled, or null.</param>
public class SpelledTexts(SemanticModel model, ISymbol? renamed, CancellationToken cancellationToken) : CSharpSyntaxWalker
{
    readonly List<SpelledText> _texts = [];

    public static async Task<IReadOnlyList<SpelledText>> InAsync(Solution solution, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var texts = new List<SpelledText>();
        foreach (var project in solution.Projects)
        {
            var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var document in project.Documents.Concat(generated))
            {
                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                var collector = new SpelledTexts(model, renamed, cancellationToken);
                collector.Visit(await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false));
                texts.AddRange(collector._texts);
            }
        }

        return texts;
    }

    public override void VisitLiteralExpression(LiteralExpressionSyntax node)
    {
        if (IsString(node))
        {
            Collect(node);
        }
    }

    public override void VisitInvocationExpression(InvocationExpressionSyntax node)
    {
        var isNameOf = node.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" } && model.GetConstantValue(node, cancellationToken).Value is string;
        if (isNameOf && ConstantOrVisited(node) is { } name)
        {
            this._texts.Add(new SpelledText(name, node, TextsForPeople.Has(model, node, cancellationToken)));
            return;
        }

        if (!isNameOf)
        {
            base.VisitInvocationExpression(node);
        }
    }

    public override void VisitInterpolatedStringExpression(InterpolatedStringExpressionSyntax node) => Collect(node);

    public override void VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        if (JoinsStrings(node))
        {
            Collect(node);
            return;
        }

        base.VisitBinaryExpression(node);
    }

    static bool IsString(ExpressionSyntax expression) => expression.Kind() is SyntaxKind.StringLiteralExpression or SyntaxKind.Utf8StringLiteralExpression;

    bool JoinsStrings(BinaryExpressionSyntax node)
        => node.IsKind(SyntaxKind.AddExpression)
            && model.GetSymbolInfo(node, cancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.BuiltinOperator, ReturnType.SpecialType: SpecialType.System_String };

    void Collect(ExpressionSyntax expression)
    {
        var isOnlyShown = TextsForPeople.Has(model, expression, cancellationToken);
        var spelled = new StringBuilder();
        foreach (var part in PartsOf(expression))
        {
            if (part is not null)
            {
                spelled.Append(part);
                continue;
            }

            Add(spelled, expression, isOnlyShown);
        }

        Add(spelled, expression, isOnlyShown);
    }

    void Add(StringBuilder spelled, ExpressionSyntax place, bool isOnlyShown)
    {
        if (spelled.Length > 0)
        {
            this._texts.Add(new SpelledText(spelled.ToString(), place, isOnlyShown));
            spelled.Clear();
        }
    }

    /// <summary>What the expression joins, in order, with null for a value that is not known. The texts inside such a value are collected by themselves.</summary>
    IEnumerable<string?> PartsOf(ExpressionSyntax expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => PartsOf(parenthesized.Expression),
        LiteralExpressionSyntax literal when IsString(literal) => [literal.Token.ValueText],
        BinaryExpressionSyntax binary when JoinsStrings(binary) => PartsOfJoined(binary),
        InterpolatedStringExpressionSyntax interpolated => interpolated.Contents.SelectMany(PartsOf),
        _ => [ConstantOrVisited(expression)],
    };

    /// <summary>Goes down the left side in a loop, because code can join thousands of strings.</summary>
    IEnumerable<string?> PartsOfJoined(BinaryExpressionSyntax joined)
    {
        var rightSides = new Stack<ExpressionSyntax>();
        ExpressionSyntax first = joined;
        while (first is BinaryExpressionSyntax binary && JoinsStrings(binary))
        {
            rightSides.Push(binary.Right);
            first = binary.Left;
        }

        return PartsOf(first).Concat(rightSides.SelectMany(PartsOf));
    }

    IEnumerable<string?> PartsOf(InterpolatedStringContentSyntax content) => content switch
    {
        InterpolatedStringTextSyntax text => [text.TextToken.ValueText],
        InterpolationSyntax { AlignmentClause: null, FormatClause: null } hole => PartsOf(hole.Expression),
        InterpolationSyntax hole => [null, .. PartsOf(hole.Expression), null],
        _ => [null],
    };

    string? ConstantOrVisited(ExpressionSyntax expression)
    {
        if (renamed is not null && ReflectionLookups.IsNameOf(model, expression, renamed, cancellationToken))
        {
            return null;
        }

        if (model.GetConstantValue(expression, cancellationToken) is { HasValue: true, Value: var value })
        {
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        Visit(expression);
        return null;
    }
}
