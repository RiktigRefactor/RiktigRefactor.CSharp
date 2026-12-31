using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds texts anywhere in the workspace that are the name of a declaration and nothing else.
/// Whatever gets such a text can look for a declaration by it when the program runs, at once or after it was kept in a variable, a field, an array or an attribute.
/// So it does not matter what the text is given to. Left out is only a text that
/// a call shows to people, as <see cref="TextsForPeople"/> knows;
/// that is compared and goes nowhere, which gets a warning;
/// or that is given to something that <see cref="ReflectionLookups"/> or <see cref="AttributeStrings"/> knows and judges.
/// </summary>
public static class NamesAsTexts
{
    /// <summary>A warning for each text that is one of <paramref name="names"/>, or the name of an accessor of one.</summary>
    /// <param name="renamed">A declaration that is renamed, whose `nameof` gives the new name, or null.</param>
    public static async Task<IReadOnlyList<Warning>> FindAsync(Solution solution, IReadOnlyList<string> names, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var spellings = names.SelectMany(ReflectionLookups.SpellingsOf).ToList();
        var texts = (await SpelledTexts.InAsync(solution, renamed, cancellationToken).ConfigureAwait(false))
            .Where(text => !text.IsOnlyShown && spellings.Contains(text.Value, StringComparer.OrdinalIgnoreCase) && !IsOnlyCompared(text.Place))
            .ToList();
        texts = [.. await NotJudgedElsewhereAsync(solution, texts, cancellationToken).ConfigureAwait(false)];
        var ignoresCase = texts.Count > 0 && await ReflectionLookups.AnyMayIgnoreCaseAsync(solution, cancellationToken).ConfigureAwait(false);
        return [.. texts
            .Where(text => ignoresCase || spellings.Contains(text.Value, StringComparer.Ordinal))
            .Select(text => new Warning(
                WarningCodes.DynamicAccess,
                $"`{ShortText.Of(text.Place)}` is the name `{text.Value}`, and nothing shows that it is only text for people: what gets it may look for a declaration of that name when the program runs, and would find something else, or nothing, after the change.",
                Ranges.FromSpan(text.Place.SyntaxTree, text.Place.Span)))];
    }

    /// <summary>Whether the text is an operand of `==` or `!=`, or a pattern: it is used up there, and a name that it is compared with is another text.</summary>
    static bool IsOnlyCompared(SyntaxNode place)
    {
        var written = place;
        while (written.Parent is ParenthesizedExpressionSyntax)
        {
            written = written.Parent;
        }

        return written.Parent is ConstantPatternSyntax or CaseSwitchLabelSyntax
            || (written.Parent is BinaryExpressionSyntax comparison && comparison.Kind() is SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression);
    }

    /// <summary>
    /// The texts that are not in the arguments of a lookup that is given a name, which may be in a type that has nothing to do with the declaration, or of an attribute that the compiler or the runtime acts on.
    /// A `nameof` in any attribute is left out too: each refactoring has rules for the attributes that name a member of the source, and a framework's attribute is a limitation.
    /// </summary>
    static async Task<List<SpelledText>> NotJudgedElsewhereAsync(Solution solution, List<SpelledText> texts, CancellationToken cancellationToken)
    {
        var left = new List<SpelledText>();
        foreach (var text in texts)
        {
            var model = solution.GetDocument(text.Place.SyntaxTree) is { } document ? await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false) : null;
            if (model is null || !text.Place.Ancestors().Any(use => ReflectionLookups.IsLookupByName(model, use, cancellationToken) || (use is AttributeSyntax attribute && (text.Place is InvocationExpressionSyntax || AttributeStrings.IsActing(model, attribute, cancellationToken)))))
            {
                left.Add(text);
            }
        }

        return left;
    }
}
