using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// Checks that a new private method can take a name without changing what any existing name means.
/// It refuses a name that is declared or written anywhere the method would be visible, so the method can't hide, overload or be chosen instead of anything.
/// </summary>
public static class MethodName
{
    /// <summary>Names that the compiler, the runtime or a common framework looks up without the code naming them, beyond <see cref="MethodTargets.PatternNames"/>.</summary>
    static readonly HashSet<string> ConventionNames = new(StringComparer.Ordinal)
    {
        "Main", "Configure", "ConfigureServices", "ConfigureContainer", "InvokeAsync", "Clone", "CompareTo", "InitializeComponent",
        "SetResult", "SetException", "SetStateMachine", "Start", "AwaitOnCompleted", "AwaitUnsafeOnCompleted", "Task",
    };

    /// <summary>Words that mean something to the compiler where a name can stand, and that Roslyn does not list as contextual keywords.</summary>
    static readonly HashSet<string> WordsWithMeaning = new(StringComparer.Ordinal) { "dynamic", "nint", "nuint", "notnull", "unmanaged", "field", "value", "extension", "allows", "var", "nameof", "_" };

    static readonly string[] ConventionPrefixes = ["get_", "set_", "add_", "remove_", "op_", "ShouldSerialize", "Reset"];

    /// <summary>Game engines call methods of the types that derive from theirs by name, private ones too: `Awake`, `Update`, `OnEnable`, `_Ready` and many more.</summary>
    static readonly string[] NamespacesOfEnginesThatCallByName = ["UnityEngine", "UnityEditor", "Godot"];

    /// <summary>Checks the name alone, before anything is known about where the method goes.</summary>
    public static RefusalReason? FindProblem(string name)
    {
        var isWrittenAsItIsRead = name.All(character => char.GetUnicodeCategory(character) != UnicodeCategory.Format) && name.IsNormalized();
        var isIdentifier = SyntaxFacts.IsValidIdentifier(name)
            && SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None
            && SyntaxFacts.GetContextualKeywordKind(name) == SyntaxKind.None
            && !WordsWithMeaning.Contains(name);
        if (!isIdentifier || !isWrittenAsItIsRead)
        {
            return new RefusalReason(RefusalCodes.InvalidIdentifier, $"`{name}` is not a valid name for a method: it is not an identifier, or it is a keyword.", null, "Choose another name.");
        }

        var hasConventionPrefix = ConventionPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal) && name.Length > prefix.Length && !char.IsLower(name[prefix.Length]));
        return MethodTargets.PatternNames.Contains(name) || ConventionNames.Contains(name) || hasConventionPrefix
            ? new RefusalReason(
                RefusalCodes.ImplicitReference,
                $"The compiler, the runtime or a framework may look for a method named `{name}` without the code naming it.",
                null,
                "Choose another name.")
            : null;
    }

    public static async Task<RefusalReason?> FindCollisionAsync(Solution solution, SemanticModel model, ExtractionPlan plan, MethodHome home, string name, CancellationToken cancellationToken)
    {
        var engineType = BaseTypesAndInterfaces(home.Type).FirstOrDefault(type => NamespacesOfEnginesThatCallByName.Contains(RootNamespace(type), StringComparer.Ordinal));
        if (engineType is not null)
        {
            return new RefusalReason(
                RefusalCodes.ImplicitReference,
                $"`{home.Type.Name}` derives from `{engineType.Name}`, whose engine calls methods it finds by name, and the tool does not know which names.",
                null,
                null);
        }

        foreach (var part in home.Type.DeclaringSyntaxReferences)
        {
            var declaration = await part.GetSyntaxAsync(cancellationToken).ConfigureAwait(false);
            var written = declaration.DescendantTokens(descendIntoTrivia: true).FirstOrDefault(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == name);
            if (written != default)
            {
                return Collision(name, $"`{home.Type.Name}` already uses the name `{name}`.", written.GetLocation());
            }
        }

        var visible = model.LookupSymbols(plan.Selection.Span.Start, name: name).FirstOrDefault()
            ?? model.LookupNamespacesAndTypes(plan.Selection.Span.Start, name: name).FirstOrDefault()
            ?? BaseTypesAndInterfaces(home.Type).SelectMany(type => type.GetMembers(name)).FirstOrDefault()
            ?? ContainingTypes(home.Type).SelectMany(type => type.GetMembers(name)).FirstOrDefault();
        if (visible is not null)
        {
            return Collision(name, $"The name `{name}` already means `{visible.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}` where the new method would be.", visible.Locations.FirstOrDefault(location => location.IsInSource));
        }

        if (await UnsafeAccessors.FindAsync(solution, name, name, cancellationToken).ConfigureAwait(false) is { } accessor)
        {
            return accessor with
            {
                Message = $"An `[UnsafeAccessor]` makes the runtime look for a member named `{name}`, and it could find the new method.",
                Suggestion = $"Choose another name than `{name}`.",
            };
        }

        if (await FindDynamicMemberNamedAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } dynamicMember)
        {
            return new RefusalReason(
                RefusalCodes.DynamicAccessPossible,
                $"A `dynamic` operation looks up a member named `{name}` when it runs, and it could find the new method, or fail with another message.",
                Ranges.FromLocation(dynamicMember),
                $"Choose another name than `{name}`.");
        }

        if (await FindStringEqualToAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } literal)
        {
            return new RefusalReason(
                RefusalCodes.StringNamesSymbol,
                $"A string equals `{name}`, and reflection that looks a method up by it would find the new method.",
                Ranges.FromLocation(literal),
                $"Choose another name than `{name}`.");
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

    static string RootNamespace(INamedTypeSymbol type)
    {
        var current = type.ContainingNamespace;
        while (current is { IsGlobalNamespace: false, ContainingNamespace.IsGlobalNamespace: false })
        {
            current = current.ContainingNamespace;
        }

        return current?.Name ?? string.Empty;
    }

    static RefusalReason Collision(string name, string message, Location? location)
        => new(RefusalCodes.NameCollision, message, location is null ? null : Ranges.FromLocation(location), $"Choose another name than `{name}`.");

    static IEnumerable<INamedTypeSymbol> BaseTypesAndInterfaces(INamedTypeSymbol type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            yield return current;
        }

        foreach (var implemented in type.AllInterfaces)
        {
            yield return implemented;
        }
    }

    static IEnumerable<INamedTypeSymbol> ContainingTypes(INamedTypeSymbol type)
    {
        for (var current = type.ContainingType; current is not null; current = current.ContainingType)
        {
            yield return current;
            foreach (var inherited in BaseTypesAndInterfaces(current))
            {
                yield return inherited;
            }
        }
    }
}
