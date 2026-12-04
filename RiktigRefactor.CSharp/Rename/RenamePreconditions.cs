using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>Checks that can refuse a rename before any edit is computed, because Roslyn would rename it incorrectly or incompletely.</summary>
public static class RenamePreconditions
{
    const string CallerArgumentExpressionAttribute = "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute";
    const string UnsafeAccessorAttribute = "System.Runtime.CompilerServices.UnsafeAccessorAttribute";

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
                $"The compiler or the runtime may recognize `{symbol.ToDisplayString()}` by its full name, or would when it is named `{newName}`.",
                null,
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
    /// Refuses when a parameter's name appears in a CallerArgumentExpression attribute string, which names the parameter
    /// by text and so is not updated by the rename.
    /// </summary>
    public static RefusalReason? FindParameterNamedInString(ISymbol symbol, string newName)
    {
        if (symbol is not IParameterSymbol { ContainingSymbol: IMethodSymbol method })
        {
            return null;
        }

        var namesParameter = method.Parameters
            .SelectMany(parameter => parameter.GetAttributes())
            .Where(attribute => attribute.AttributeClass?.ToDisplayString() == CallerArgumentExpressionAttribute)
            .Any(attribute => attribute.ConstructorArguments.FirstOrDefault().Value is string named && (named == symbol.Name || named == newName));
        return namesParameter
            ? new RefusalReason(
                RefusalCodes.StringNamesSymbol,
                $"A CallerArgumentExpression attribute names the parameter `{symbol.Name}` or `{newName}` in a string, which the rename would not update.",
                null,
                null)
            : null;
    }

    /// <summary>Refuses when an <c>[UnsafeAccessor]</c> method finds a member with the old or new name, which the runtime does by the attribute's string, or by the method's own name.</summary>
    public static async Task<RefusalReason?> FindUnsafeAccessorAsync(Solution solution, string oldName, string newName, CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var method in MethodTargets.AllTypes(compilation!.Assembly.GlobalNamespace).SelectMany(type => type.GetMembers()).OfType<IMethodSymbol>())
            {
                var accessor = method.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass?.ToDisplayString() == UnsafeAccessorAttribute);
                var writtenName = accessor?.NamedArguments.FirstOrDefault(argument => argument.Key == "Name").Value.Value as string;
                if (accessor is not null && IsOneOf(writtenName ?? method.Name, oldName, newName))
                {
                    return new RefusalReason(
                        RefusalCodes.StringNamesSymbol,
                        $"The [UnsafeAccessor] method `{method.Name}` finds a member named `{writtenName ?? method.Name}` at run time, which the rename would not update.",
                        Ranges.FromLocation(method.Locations[0]),
                        null);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Refuses when a member is renamed from or to a name that the language looks up implicitly
    /// (collection initializers, foreach, await, deconstruction, query expressions, and the like) and the workspace uses that construct.
    /// Records count too: a user-declared Equals, GetHashCode, ToString, PrintMembers, or Deconstruct replaces the one the compiler would synthesize.
    /// Those lookups have no name in the source, so the binding verifier can't see them change.
    /// A construct whose lookup can't reach the renamed member (by the type it looks the name up on) is ignored; see <see cref="PatternLookupScope"/>.
    /// </summary>
    public static async Task<RefusalReason?> FindPatternBasedUseAsync(
        Solution solution,
        ISymbol symbol,
        string oldName,
        string newName,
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

            var use = root?.DescendantNodes().FirstOrDefault(node => MayFindRenamedMember(node, oldName) || MayFindRenamedMember(node, newName));
            if (use is not null)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"`{oldName}` or `{newName}` is looked up implicitly by a language construct, which can't be verified.",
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
                        RefusalCodes.BindingWouldChange,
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
