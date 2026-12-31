using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Checks a name that a refactoring gives to a new declaration: whether it is one, and whether code looks for it when it runs.</summary>
public static class NewNameLookups
{
    /// <summary>Words that mean something to the compiler where a name can stand, and that Roslyn does not list as contextual keywords.</summary>
    static readonly HashSet<string> WordsWithMeaning = [with(StringComparer.Ordinal), "dynamic", "nint", "nuint", "notnull", "unmanaged", "field", "extension", "allows", "var", "nameof", "_"];

    /// <summary>
    /// Contextual keywords that mean something only between the bracket and the colon of `[method: Obsolete]`, where no name of a declaration can stand.
    /// `field` is one too, but it also means the field of a property.
    /// </summary>
    static readonly HashSet<string> AttributeTargets = [with(StringComparer.Ordinal), "assembly", "method", "module", "param", "property", "type", "typevar"];

    /// <summary>True for an identifier that means nothing to the compiler where a name can stand, and that is written as the compiler reads it.</summary>
    public static bool IsPlainIdentifier(string name)
        => SyntaxFacts.IsValidIdentifier(name)
            && SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None
            && (SyntaxFacts.GetContextualKeywordKind(name) == SyntaxKind.None || AttributeTargets.Contains(name))
            && !WordsWithMeaning.Contains(name)
            && name.All(character => char.GetUnicodeCategory(character) != UnicodeCategory.Format)
            && name.IsNormalized();

    /// <summary>Refuses when an `[UnsafeAccessor]`, a `dynamic` operation or reflection could find a new declaration with the name, or code that this configuration leaves out mentions it.</summary>
    public static async Task<RefusalReason?> FindAsync(Solution solution, string name, CancellationToken cancellationToken)
    {
        if (await UnsafeAccessors.FindAsync(solution, name, name, cancellationToken).ConfigureAwait(false) is { } accessor)
        {
            return accessor with
            {
                Message = $"An `[UnsafeAccessor]` makes the runtime look for a member named `{name}`, and it could find the new declaration.",
                Suggestion = $"Choose another name than `{name}`.",
            };
        }

        if (await FindDynamicMemberNamedAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } dynamicMember)
        {
            return new RefusalReason(
                RefusalCodes.DynamicAccessPossible,
                $"A `dynamic` operation looks up a member named `{name}` when it runs, and it could find the new declaration, or fail with another message.",
                Ranges.FromLocation(dynamicMember),
                $"Choose another name than `{name}`.");
        }

        if (await FindStringEqualToAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } literal)
        {
            return new RefusalReason(
                RefusalCodes.StringNamesSymbol,
                $"A string equals `{name}`, and reflection that looks for it would find the new declaration.",
                Ranges.FromLocation(literal),
                $"Choose another name than `{name}`.");
        }

        if (await NamesWithoutMeaning.FindAsync(solution, [name], cancellationToken).ConfigureAwait(false) is { } unknown)
        {
            return unknown with { Suggestion = $"Choose another name than `{name}`." };
        }

        if (await ReflectionLookups.FindNewAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } lookup)
        {
            return lookup with { Suggestion = $"Choose another name than `{name}`." };
        }

        return await MethodTargets.FindDisabledTextMentioningAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } disabled
            ? new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                $"Code that is conditionally compiled out mentions `{name}`, and can't be checked.",
                Ranges.FromLocation(disabled),
                "Choose another name.")
            : null;
    }

    /// <summary>
    /// Finds a string constant equal to <paramref name="name"/>: a literal, a `nameof` of something with the name, or constant strings joined with `+` or interpolation.
    /// A joined constant is only evaluated when one of its literals is part of the name.
    /// </summary>
    static async Task<Location?> FindStringEqualToAsync(Solution solution, string name, CancellationToken cancellationToken)
    {
        foreach (var document in await DocumentsWithGeneratedOnesAsync(solution, cancellationToken).ConfigureAwait(false))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var literal = root?.DescendantTokens().FirstOrDefault(token => IsStringLiteral(token) && token.ValueText == name) ?? default;
            if (literal != default)
            {
                return literal.GetLocation();
            }

            var nameofArgument = root?.DescendantNodes().OfType<InvocationExpressionSyntax>().FirstOrDefault(invocation => IsNameofOf(invocation, name));
            if (nameofArgument is not null)
            {
                return nameofArgument.GetLocation();
            }

            var joined = root?.DescendantNodes().OfType<ExpressionSyntax>().Where(expression => MayJoinInto(expression, name)).ToList() ?? [];
            if (joined.Count > 0 && await FindConstantEqualToAsync(document, joined, name, cancellationToken).ConfigureAwait(false) is { } constant)
            {
                return constant.GetLocation();
            }
        }

        return null;
    }

    /// <summary>A member named &lt;paramref name="name"/&gt; that nothing binds to when the code compiles, which a `dynamic` operation looks up when it runs.</summary>
    static async Task<Location?> FindDynamicMemberNamedAsync(Solution solution, string name, CancellationToken cancellationToken)
    {
        foreach (var document in await DocumentsWithGeneratedOnesAsync(solution, cancellationToken).ConfigureAwait(false))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var candidates = root?.DescendantNodes().OfType<SimpleNameSyntax>().Where(simpleName => simpleName.Identifier.ValueText == name).ToList() ?? [];
            if (candidates.Count == 0)
            {
                continue;
            }

            var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            var unbound = candidates.FirstOrDefault(simpleName => model?.GetSymbolInfo(simpleName, cancellationToken) is { Symbol: null, CandidateSymbols.Length: 0 });
            if (unbound is not null)
            {
                return unbound.GetLocation();
            }
        }

        return null;
    }

    static async Task<List<Document>> DocumentsWithGeneratedOnesAsync(Solution solution, CancellationToken cancellationToken)
    {
        var documents = new List<Document>();
        foreach (var project in solution.Projects)
        {
            documents.AddRange(project.Documents);
            documents.AddRange(await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false));
        }

        return documents;
    }

    static bool IsNameofOf(InvocationExpressionSyntax invocation, string name)
        => invocation is { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" }, ArgumentList.Arguments: [{ Expression: var argument }] }
            && argument.DescendantTokens().LastOrDefault(token => token.IsKind(SyntaxKind.IdentifierToken)).ValueText == name;

    static bool MayJoinInto(ExpressionSyntax expression, string name)
        => expression.Kind() is SyntaxKind.AddExpression or SyntaxKind.InterpolatedStringExpression
            && expression.DescendantTokens().Any(token => token.Kind() is SyntaxKind.StringLiteralToken or SyntaxKind.InterpolatedStringTextToken && token.ValueText.Length > 0 && name.Contains(token.ValueText, StringComparison.Ordinal));

    static async Task<ExpressionSyntax?> FindConstantEqualToAsync(Document document, List<ExpressionSyntax> expressions, string name, CancellationToken cancellationToken)
    {
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        return expressions.FirstOrDefault(expression => model?.GetConstantValue(expression, cancellationToken) is { HasValue: true, Value: string value } && value == name);
    }

    static bool IsStringLiteral(SyntaxToken token) => token.Kind() is SyntaxKind.StringLiteralToken or SyntaxKind.SingleLineRawStringLiteralToken or SyntaxKind.MultiLineRawStringLiteralToken
        or SyntaxKind.Utf8StringLiteralToken or SyntaxKind.Utf8SingleLineRawStringLiteralToken or SyntaxKind.Utf8MultiLineRawStringLiteralToken;
}
