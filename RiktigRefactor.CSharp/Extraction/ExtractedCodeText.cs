using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>The text every form of extracted function shares: how variables are named, returned and assigned at the call, and how the selection's own text is edited.</summary>
public static class ExtractedCodeText
{
    public static readonly SymbolDisplayFormat TypeFormat = SymbolDisplayFormat.MinimallyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static string Escape(string name) => SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : "@" + name;

    /// <summary>The type the function returns for statements: what the function around them returns when their own <c>return</c> returns from it, or else nothing, the one returned variable's type, or a tuple of them.</summary>
    public static ITypeSymbol? ReturnedType(Compilation compilation, ExtractionPlan plan) => plan.VariablesReturned switch
    {
        [] when plan.ReturnOfFunction is { } returnOfFunction => returnOfFunction.ValueType,
        [] => null,
        [var single] => plan.ReturnedTypeOf(single),
        var several => compilation.CreateTupleTypeSymbol(
            [.. several.Select(plan.ReturnedTypeOf)],
            elementNullableAnnotations: [.. several.Select(variable => plan.ReturnedTypeOf(variable).NullableAnnotation)]),
    };

    /// <summary>
    /// What is written before the call of the function: <c>return</c> when the call returns the value of the function around the selection,
    /// or what the call's result is assigned to, ending with <c>=</c>: the returned variables, declared there when the selection declared them.
    /// </summary>
    public static string BeforeCall(ExtractionPlan plan, Func<ITypeSymbol, string> display)
    {
        string Target(ISymbol variable) => plan.VariablesDeclaredInSelectionAndReturned.Contains(variable)
            ? $"{display(ExtractionPlan.TypeOf(variable))} {Escape(variable.Name)}"
            : Escape(variable.Name);

        return plan.VariablesReturned switch
        {
            [] when plan.ReturnOfFunction is { ValueType: not null } => "return ",
            [] => string.Empty,
            [var single] => $"{Target(single)} = ",
            var several => $"({string.Join(", ", several.Select(Target))}) = ",
        };
    }

    /// <summary>The type that the function is declared with: when it is async, a task that holds what it returns.</summary>
    public static ITypeSymbol? DeclaredReturnType(Compilation compilation, ExtractionPlan plan, ITypeSymbol? returnedType)
    {
        if (plan.Awaits is null)
        {
            return returnedType;
        }

        return returnedType is null
            ? compilation.GetTypeByMetadataName("System.Threading.Tasks.Task")!
            : compilation.GetTypeByMetadataName("System.Threading.Tasks.Task`1")!.Construct([returnedType], [returnedType.NullableAnnotation]);
    }

    /// <summary>What is written right before and after a call of the function, to await it when it is async.</summary>
    public static (string Before, string After) AroundCall(ExtractionPlan plan)
    {
        if (plan.Awaits is not { } awaits)
        {
            return (string.Empty, string.Empty);
        }

        var isOperand = plan.Selection.Expression?.Parent is ExpressionSyntax and not (ParenthesizedExpressionSyntax or AssignmentExpressionSyntax or BinaryExpressionSyntax { RawKind: not ((int)SyntaxKind.AsExpression or (int)SyntaxKind.IsExpression) } or AnonymousFunctionExpressionSyntax);
        var after = awaits.GoesOnAnywhere ? ".ConfigureAwait(false)" : string.Empty;
        return isOperand ? ("(await ", after + ")") : ("await ", after);
    }

    /// <summary>What is written after the call and its semicolon: a <c>return;</c> where the function around the selection would go on otherwise.</summary>
    public static string AfterCall(SourceText text, ExtractionPlan plan)
    {
        if (plan.ReturnOfFunction is not { NeedsReturnAfterCall: true })
        {
            return string.Empty;
        }

        var position = plan.Selection.Span.Start;
        var line = text.Lines.GetLineFromPosition(position);
        var startsItsLine = string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(line.Start, position)));
        return startsItsLine ? $"{NewLineAt(text, position)}{IndentationAt(text, position)}return;" : " return;";
    }

    public static string? ReturnStatement(ExtractionPlan plan) => plan.VariablesReturned switch
    {
        [] => null,
        [var single] => $"return {Escape(single.Name)};",
        var several => $"return ({string.Join(", ", several.Select(variable => Escape(variable.Name)))});",
    };

    /// <param name="edits">Edits with offsets relative to the start of <paramref name="selectedText"/>.</param>
    public static string ApplyRelative(string selectedText, IReadOnlyList<SelectionEdit> edits)
    {
        var result = selectedText;
        foreach (var edit in edits.OrderByDescending(edit => edit.Start))
        {
            result = result.Remove(edit.Start, edit.RemovedLength).Insert(edit.Start, edit.Replacement);
        }

        return result;
    }

    /// <summary>Offsets of the starts of every non-blank line after the first.</summary>
    public static IEnumerable<int> LineStartsAfterTheFirst(string selectedText)
    {
        for (var index = 0; index < selectedText.Length; index++)
        {
            var isLineStart = selectedText[index] == '\n';
            var next = index + 1;
            if (isLineStart && next < selectedText.Length && selectedText[next] is not ('\r' or '\n'))
            {
                yield return next;
            }
        }
    }

    /// <summary>Indenting a line inside a multi-line string would change the string, so such selections keep their indentation.</summary>
    public static bool HasMultiLineLiteral(ExtractionPlan plan)
        => plan.Selection.TopLevelNodes
            .SelectMany(node => node.DescendantTokens())
            .Any(token => token.Text.Contains('\n', StringComparison.Ordinal) && !token.IsKind(SyntaxKind.XmlTextLiteralNewLineToken));

    /// <summary>Whether <paramref name="offset"/>, relative to the start of the selection, is inside a string, whose text is not the tool's to change.</summary>
    public static bool IsInLiteral(ExtractionPlan plan, int offset)
    {
        var position = plan.Selection.Span.Start + offset;
        var strings = plan.Selection.TopLevelNodes.SelectMany(node => node.DescendantNodesAndSelf()).OfType<InterpolatedStringExpressionSyntax>().Select(text => text.Span);
        return plan.Selection.TopLevelNodes.SelectMany(node => node.DescendantTokens()).Select(token => token.Span).Concat(strings)
            .Any(span => span.Start < position && position < span.End);
    }

    public static string NewLineAt(SourceText text, int position)
    {
        var line = text.Lines.GetLineFromPosition(position);
        var lineBreak = text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        return lineBreak.Length > 0 ? lineBreak : Environment.NewLine;
    }

    public static string IndentationAt(SourceText text, int position)
    {
        var line = text.Lines.GetLineFromPosition(position);
        var lineText = text.ToString(line.Span);
        return lineText[..(lineText.Length - lineText.TrimStart().Length)];
    }
}
