using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>Checks that can refuse a rename before any edit is computed, because Roslyn would rename it incorrectly or incompletely.</summary>
public static class RenamePreconditions
{
    static readonly SyntaxKind[] ForEachKinds = [SyntaxKind.ForEachStatement, SyntaxKind.ForEachVariableStatement, SyntaxKind.SpreadElement];
    static readonly SyntaxKind[] DisposeKinds = [SyntaxKind.UsingStatement, SyntaxKind.LocalDeclarationStatement, .. ForEachKinds];
    static readonly SyntaxKind[] AwaitKinds = [SyntaxKind.AwaitExpression, .. DisposeKinds];
    static readonly SyntaxKind[] RecordKinds = [SyntaxKind.RecordDeclaration, SyntaxKind.RecordStructDeclaration];
    static readonly SyntaxKind[] QueryKinds = [SyntaxKind.QueryExpression];
    static readonly SyntaxKind[] IndexingKinds = [SyntaxKind.SpreadElement, SyntaxKind.ListPattern, SyntaxKind.IndexExpression, SyntaxKind.RangeExpression, SyntaxKind.ElementAccessExpression, SyntaxKind.SlicePattern];
    static readonly SyntaxKind[] DeconstructKinds = [SyntaxKind.ForEachVariableStatement, SyntaxKind.RecursivePattern, SyntaxKind.SimpleAssignmentExpression, SyntaxKind.ParenthesizedVariableDesignation];
    static readonly SyntaxKind[] InterpolationKinds = [SyntaxKind.InterpolatedStringExpression];

    static readonly Dictionary<string, SyntaxKind[]> PatternNames = new(StringComparer.Ordinal)
    {
        ["Add"] = [SyntaxKind.CollectionInitializerExpression, SyntaxKind.CollectionExpression],
        ["GetEnumerator"] = ForEachKinds,
        ["GetAsyncEnumerator"] = ForEachKinds,
        ["MoveNext"] = ForEachKinds,
        ["MoveNextAsync"] = ForEachKinds,
        ["Current"] = ForEachKinds,
        ["Dispose"] = DisposeKinds,
        ["DisposeAsync"] = DisposeKinds,
        ["GetAwaiter"] = AwaitKinds,
        ["GetResult"] = AwaitKinds,
        ["IsCompleted"] = AwaitKinds,
        ["OnCompleted"] = AwaitKinds,
        ["UnsafeOnCompleted"] = AwaitKinds,
        ["Deconstruct"] = [.. DeconstructKinds, .. RecordKinds],
        ["Equals"] = RecordKinds,
        ["GetHashCode"] = RecordKinds,
        ["ToString"] = RecordKinds,
        ["PrintMembers"] = RecordKinds,
        ["EqualityContract"] = RecordKinds,
        ["Select"] = QueryKinds,
        ["SelectMany"] = QueryKinds,
        ["Where"] = QueryKinds,
        ["Join"] = QueryKinds,
        ["GroupJoin"] = QueryKinds,
        ["OrderBy"] = QueryKinds,
        ["OrderByDescending"] = QueryKinds,
        ["ThenBy"] = QueryKinds,
        ["ThenByDescending"] = QueryKinds,
        ["GroupBy"] = QueryKinds,
        ["Cast"] = QueryKinds,
        ["Length"] = IndexingKinds,
        ["Count"] = IndexingKinds,
        ["Slice"] = IndexingKinds,
        ["Substring"] = IndexingKinds,
        ["GetPinnableReference"] = [SyntaxKind.FixedStatement],
        ["AppendLiteral"] = InterpolationKinds,
        ["AppendFormatted"] = InterpolationKinds,
    };

    /// <summary>
    /// Refuses a query variable that the compiler makes a property of an anonymous object, as `let` does, when the object goes to methods that may look at it.
    /// The methods of LINQ only pass it on.
    /// </summary>
    public static RefusalReason? FindQueryVariableInObject(Compilation compilation, ISymbol symbol, CancellationToken cancellationToken)
    {
        if (symbol is not IRangeVariableSymbol || symbol.DeclaringSyntaxReferences is not [var reference])
        {
            return null;
        }

        var declaration = reference.GetSyntax(cancellationToken);
        var body = declaration.Ancestors().OfType<QueryExpressionSyntax>().First().DescendantNodes().OfType<QueryBodySyntax>().ToList();
        var clauses = body.SelectMany(part => part.Clauses).ToList();
        if (!clauses.Any(clause => clause is FromClauseSyntax or LetClauseSyntax or JoinClauseSyntax))
        {
            return null;
        }

        var model = compilation.GetSemanticModel(declaration.SyntaxTree);
        var methods = clauses.Select(clause => model.GetQueryClauseInfo(clause, cancellationToken).OperationInfo.Symbol)
            .Concat(body.Select(part => model.GetSymbolInfo(part.SelectOrGroup, cancellationToken).Symbol))
            .Concat(clauses.OfType<OrderByClauseSyntax>().SelectMany(clause => clause.Orderings).Select(ordering => model.GetSymbolInfo(ordering, cancellationToken).Symbol));
        var other = methods.FirstOrDefault(method => method is not null && method.ContainingType.ToDisplayString() is not ("System.Linq.Enumerable" or "System.Linq.Queryable" or "System.Linq.ParallelEnumerable"));
        return other is null
            ? null
            : new RefusalReason(
                RefusalCodes.NotRenameable,
                $"The compiler makes `{symbol.Name}` a property of the objects it passes to `{other.ToDisplayString()}`, which may look at them.",
                Ranges.FromSpan(declaration.SyntaxTree, declaration.Span),
                null);
    }

    /// <summary>Refuses when the declaration would gain or lose a meaning that its full name has for the compiler or the runtime.</summary>
    public static RefusalReason? FindRecognizedName(ISymbol symbol, string newName)
        => RecognizedNames.MayBeRecognized(symbol, newName)
            ? new RefusalReason(
                RefusalCodes.NotRenameable,
                $"The compiler or the runtime may recognize `{symbol.ToDisplayString()}` by its name, or would when it is named `{newName}`.",
                null,
                null)
            : null;

    /// <summary>
    /// Refuses the name that the compiler gives an accessor of the type, such as `get_Item`.
    /// Roslyn fails when it tries to explain the conflict with an accessor that has no declaration of its own.
    /// </summary>
    public static RefusalReason? FindAccessorNamed(ISymbol symbol, string newName)
        => symbol.ContainingType?.GetMembers(newName).OfType<IMethodSymbol>().FirstOrDefault(method => method.AssociatedSymbol is not null) is { } accessor
            ? new RefusalReason(
                RefusalCodes.ConflictingDeclaration,
                $"The compiler gives an accessor of `{accessor.AssociatedSymbol!.ToDisplayString()}` the name `{newName}`.",
                Ranges.FromLocation(accessor.AssociatedSymbol.Locations[0]),
                null)
            : null;

    /// <summary>
    /// Refuses when the member overrides or implements a member declared outside the workspace.
    /// Renaming it would silently stop it from overriding or implementing that member.
    /// </summary>
    public static RefusalReason? FindExternalHierarchy(Solution solution, ISymbol symbol)
    {
        var external = RelatedMembers(symbol).FirstOrDefault(related => !IsDeclaredInWorkspace(solution, related));
        return external is null
            ? null
            : new RefusalReason(
                RefusalCodes.NotRenameable,
                $"`{symbol.ToDisplayString()}` overrides or implements `{external.ToDisplayString()}`, which is declared outside the workspace.",
                null,
                null);
    }

    /// <summary>
    /// Refuses when a member of a record is renamed from or to a name that the compiler looks for in a record:
    /// a user-declared Equals, GetHashCode, ToString, PrintMembers, or Deconstruct replaces the one the compiler would synthesize.
    /// A synthesized member is new code, which comparing the code of the methods that were there does not find.
    /// Also refuses when the construct that looks the name up has a <c>dynamic</c> value, and may look it up when it runs.
    /// </summary>
    public static Task<RefusalReason?> FindUseThatComparingCodeMissesAsync(Solution solution, ISymbol symbol, string oldName, string newName, CancellationToken cancellationToken)
        => FindImplicitUseAsync(solution, symbol, oldName, newName, (node, model) => RecordKinds.Contains(node.Kind()) || HasDynamicValue(node, model, cancellationToken), cancellationToken);

    /// <summary>
    /// Finds a construct that may look up the old or the new name implicitly, such as a collection initializer, foreach, await, deconstruction or a query expression.
    /// Those lookups have no name in the source, so a rename does not update them. That is no reason to refuse by itself:
    /// the result does not compile if the construct needed the member, and otherwise <see cref="CompiledCode.CompiledCodeVerifier"/> finds each method in which the construct uses another one.
    /// It explains such a refusal better than what these find.
    /// A construct whose lookup can't reach the renamed member (by the type it looks the name up on) is ignored; see <see cref="PatternLookupScope"/>.
    /// </summary>
    public static Task<RefusalReason?> FindPatternBasedUseAsync(Solution solution, ISymbol symbol, string oldName, string newName, CancellationToken cancellationToken)
        => FindImplicitUseAsync(solution, symbol, oldName, newName, (_, _) => true, cancellationToken);

    /// <summary>
    /// Refuses when another configuration compiles a construct, in a region that is disabled here, that may look up the old or the new name implicitly.
    /// Which type it would look the name up on can't be known, because nothing binds the region.
    /// </summary>
    public static async Task<RefusalReason?> FindImplicitUseInDisabledCodeAsync(Solution solution, ISymbol symbol, string oldName, string newName, CancellationToken cancellationToken)
    {
        if (symbol.Kind is not (SymbolKind.Method or SymbolKind.Property or SymbolKind.Field or SymbolKind.Event) || !(IsPatternName(oldName) || IsPatternName(newName)))
        {
            return null;
        }

        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var disabled = root?.DescendantTrivia().Where(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia)).Select(trivia => trivia.Span).ToList() ?? [];
            if (disabled.Count > 0 && OtherConfigurations.MayHave(root!, node => disabled.Exists(region => region.Contains(node.SpanStart)) && (UsesPatternName(node, oldName) || UsesPatternName(node, newName)), cancellationToken))
            {
                return new RefusalReason(
                    RefusalCodes.PreprocessorRegion,
                    $"A conditionally compiled region has a construct, such as a `foreach` or an `await`, that may look up `{(IsPatternName(newName) ? newName : oldName)}` without naming it, so the rename can't be verified in every configuration.",
                    Ranges.FromSpan(root!.SyntaxTree, disabled[0]),
                    null);
            }
        }

        return null;
    }

    static bool HasDynamicValue(SyntaxNode node, SemanticModel model, CancellationToken cancellationToken)
        => node.DescendantNodesAndSelf().OfType<ExpressionSyntax>().Any(expression => model.GetTypeInfo(expression, cancellationToken) is { Type.TypeKind: TypeKind.Dynamic } or { ConvertedType.TypeKind: TypeKind.Dynamic });

    static async Task<RefusalReason?> FindImplicitUseAsync(
        Solution solution,
        ISymbol symbol,
        string oldName,
        string newName,
        Func<SyntaxNode, SemanticModel, bool> isRelevant,
        CancellationToken cancellationToken)
    {
        if (symbol.Kind is not (SymbolKind.Method or SymbolKind.Property or SymbolKind.Field or SymbolKind.Event))
        {
            return null;
        }

        var isPatternName = IsPatternName(oldName) || IsPatternName(newName);
        if (!isPatternName)
        {
            return null;
        }

        var renamedMemberTypes = PatternLookupScope.ContainingTypesOfRenamedMembers(symbol, RelatedMembers(symbol));
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            bool MayFindRenamedMember(SyntaxNode node, string name)
                => UsesPatternName(node, name) && PatternLookupScope.MayFind(model!, node, name, renamedMemberTypes, cancellationToken);

            var use = root?.DescendantNodes().FirstOrDefault(node => (MayFindRenamedMember(node, oldName) || MayFindRenamedMember(node, newName)) && isRelevant(node, model!));
            if (use is not null)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"`{oldName}` or `{newName}` is looked up implicitly by a language construct, which would find another member, or none.",
                    Ranges.FromSpan(use.SyntaxTree, use.Span),
                    null);
            }
        }

        return null;
    }

    /// <summary>
    /// Refuses when source-generated code mentions the old or new name, or uses a construct that looks either up implicitly.
    /// The rename can't edit generated code, and the binding verifier only sees regular documents.
    /// </summary>
    public static async Task<RefusalReason?> FindGeneratedCodeUseAsync(
        Solution solution,
        string oldName,
        string newName,
        CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            foreach (var generated in await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false))
            {
                var root = await generated.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
                var mentionsName = root?.DescendantTokens(descendIntoTrivia: true)
                    .Any(token => token.IsKind(SyntaxKind.IdentifierToken) && IsOneOf(token.ValueText, oldName, newName)) ?? false;
                var usesPatternName = root?.DescendantNodes().Any(node => UsesPatternName(node, oldName) || UsesPatternName(node, newName)) ?? false;
                if (mentionsName || usesPatternName)
                {
                    return new RefusalReason(
                        RefusalCodes.GeneratedCode,
                        $"Source-generated code ({generated.HintName}) uses `{oldName}` or `{newName}`, and generated code can't be renamed or verified.",
                        null,
                        null);
                }
            }
        }

        return null;
    }

    static bool IsPatternName(string name) => PatternNames.ContainsKey(name);

    static bool UsesPatternName(SyntaxNode node, string name)
        => PatternNames.TryGetValue(name, out var kinds) && kinds.Contains(node.Kind())
            && (node is not LocalDeclarationStatementSyntax declaration || declaration.UsingKeyword != default);

    static bool IsOneOf(string text, string first, string second) => text == first || text == second;

    static IEnumerable<ISymbol> RelatedMembers(ISymbol symbol)
    {
        for (var overridden = OverriddenOf(symbol); overridden is not null; overridden = OverriddenOf(overridden))
        {
            yield return overridden;
        }

        foreach (var explicitImplementation in ExplicitImplementationsOf(symbol))
        {
            yield return explicitImplementation;
        }

        if (symbol.ContainingType is { } type && symbol.Kind is SymbolKind.Method or SymbolKind.Property or SymbolKind.Event)
        {
            foreach (var interfaceMember in type.AllInterfaces.SelectMany(@interface => @interface.GetMembers()))
            {
                if (SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(interfaceMember), symbol))
                {
                    yield return interfaceMember;
                }
            }
        }
    }

    static ISymbol? OverriddenOf(ISymbol symbol) => symbol switch
    {
        IMethodSymbol method => method.OverriddenMethod,
        IPropertySymbol property => property.OverriddenProperty,
        IEventSymbol @event => @event.OverriddenEvent,
        _ => null,
    };

    static IEnumerable<ISymbol> ExplicitImplementationsOf(ISymbol symbol) => symbol switch
    {
        IMethodSymbol method => method.ExplicitInterfaceImplementations,
        IPropertySymbol property => property.ExplicitInterfaceImplementations,
        IEventSymbol @event => @event.ExplicitInterfaceImplementations,
        _ => [],
    };

    static bool IsDeclaredInWorkspace(Solution solution, ISymbol symbol)
        => symbol.Locations.Length > 0
            && symbol.Locations.All(location => location.IsInSource && solution.GetDocumentId(location.SourceTree) is not null);
}
