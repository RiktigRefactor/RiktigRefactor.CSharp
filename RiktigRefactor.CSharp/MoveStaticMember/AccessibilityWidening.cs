using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Widens members to the least accessibility that every reference needs after a refactoring: a moved member and the members of its type that its declaration uses, or a member that new references will use.
/// Nothing is narrowed: a level is only replaced by one that allows everything it allowed.
/// </summary>
public class AccessibilityWidening
{
    /// <summary>From narrowest to widest.</summary>
    static readonly Accessibility[] Levels =
    [
        Accessibility.Private,
        Accessibility.ProtectedAndInternal,
        Accessibility.Internal,
        Accessibility.Protected,
        Accessibility.ProtectedOrInternal,
        Accessibility.Public,
    ];

    readonly Solution _solution;
    readonly List<INamedTypeSymbol> _types = [];
    readonly bool _checkPreconditions;
    readonly CancellationToken _cancellationToken;

    AccessibilityWidening(Solution solution, bool checkPreconditions, CancellationToken cancellationToken)
    {
        this._solution = solution;
        this._checkPreconditions = checkPreconditions;
        this._cancellationToken = cancellationToken;
    }

    public List<SourceEdit> Edits { get; } = [];

    public List<Warning> Warnings { get; } = [];

    public List<string> WidenedNames { get; } = [];

    /// <summary>Widens a member that moves to <paramref name="target"/>, and the members of its type that its declaration uses.</summary>
    public static async Task<(AccessibilityWidening Widening, RefusalReason? Refusal)> PlanAsync(
        Solution solution,
        ISymbol movedMember,
        MemberDeclarationSyntax movedDeclaration,
        INamedTypeSymbol target,
        bool checkPreconditions,
        CancellationToken cancellationToken)
    {
        var widening = await CreateAsync(solution, checkPreconditions, cancellationToken).ConfigureAwait(false);
        var movedSites = await widening.ReferencingTypesAsync(movedMember, movedDeclaration, target).ConfigureAwait(false);
        var refusal = widening.Widen(movedMember, target, movedSites);
        foreach (var used in await widening.FindUsedSourceMembersAsync(movedMember, movedDeclaration).ConfigureAwait(false))
        {
            // The moved body is where the target is, and every other reference can already access the member.
            refusal ??= widening.Widen(used, used.ContainingType, [target]);
        }

        return (widening, refusal);
    }

    /// <summary>Widens a member that stays where it is, so that it can also be used from <paramref name="referencingTypes"/>.</summary>
    /// <param name="referencingTypes">Where new references to the member will be; null for code outside every type.</param>
    public static async Task<(AccessibilityWidening Widening, RefusalReason? Refusal)> PlanForNewReferencesAsync(
        Solution solution,
        ISymbol member,
        IReadOnlyList<INamedTypeSymbol?> referencingTypes,
        bool checkPreconditions,
        CancellationToken cancellationToken)
    {
        var widening = await CreateAsync(solution, checkPreconditions, cancellationToken).ConfigureAwait(false);
        return (widening, widening.Widen(member, member.ContainingType, referencingTypes));
    }

    static async Task<AccessibilityWidening> CreateAsync(Solution solution, bool checkPreconditions, CancellationToken cancellationToken)
    {
        var widening = new AccessibilityWidening(solution, checkPreconditions, cancellationToken);
        foreach (var project in solution.Projects)
        {
            var compilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            widening._types.AddRange(MethodTargets.AllTypes(compilation.Assembly.GlobalNamespace));
        }

        return widening;
    }

    /// <summary>The type each reference to the moved member will be in; a reference inside the moved declaration will be in the target.</summary>
    async Task<List<INamedTypeSymbol?>> ReferencingTypesAsync(ISymbol movedMember, MemberDeclarationSyntax movedDeclaration, INamedTypeSymbol target)
    {
        var types = new List<INamedTypeSymbol?>();
        foreach (var location in await MethodTargets.FindReferenceLocationsAsync(this._solution, movedMember, this._cancellationToken).ConfigureAwait(false))
        {
            var root = await location.SourceTree!.GetRootAsync(this._cancellationToken).ConfigureAwait(false);
            var node = root.FindNode(location.SourceSpan, findInsideTrivia: true);
            if (node.AncestorsAndSelf().Any(ancestor => ancestor is CrefSyntax))
            {
                continue;
            }

            if (location.SourceTree == movedDeclaration.SyntaxTree && movedDeclaration.Span.Contains(location.SourceSpan))
            {
                types.Add(target);
                continue;
            }

            var model = (await this._solution.GetDocument(location.SourceTree)!.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            var enclosing = model.GetEnclosingSymbol(location.SourceSpan.Start, this._cancellationToken);
            types.Add(enclosing as INamedTypeSymbol ?? enclosing?.ContainingType);
        }

        return types;
    }

    /// <summary>The members of the source type that the moved declaration names, and the constructors it calls.</summary>
    async Task<List<ISymbol>> FindUsedSourceMembersAsync(ISymbol movedMember, MemberDeclarationSyntax movedDeclaration)
    {
        var model = (await this._solution.GetDocument(movedDeclaration.SyntaxTree)!.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
        return [.. movedDeclaration.DescendantNodes()
            .Where(node => node is SimpleNameSyntax or BaseObjectCreationExpressionSyntax)
            .SelectMany(node =>
            {
                var info = model.GetSymbolInfo(node, this._cancellationToken);
                return info.Symbol is { } symbol ? [symbol] : info.CandidateSymbols;
            })
            .Select(symbol => symbol.OriginalDefinition)
            .Where(symbol => SymbolEqualityComparer.Default.Equals(symbol.ContainingType, movedMember.ContainingType)
                && !SymbolEqualityComparer.Default.Equals(symbol, movedMember))
            .Distinct(SymbolEqualityComparer.Default)];
    }

    /// <param name="container">The type that will declare the member.</param>
    /// <param name="referencingTypes">Where the member must be accessible from; null for code outside every type.</param>
    RefusalReason? Widen(ISymbol member, INamedTypeSymbol container, IReadOnlyList<INamedTypeSymbol?> referencingTypes)
    {
        var current = member.DeclaredAccessibility;
        var needed = Levels
            .Where(level => Includes(level, current) && CanDeclare(container, level))
            .First(level => level == Accessibility.Public || referencingTypes.All(type => Allows(level, container, type)));
        if (needed == current)
        {
            return null;
        }

        if (this._checkPreconditions && FindWideningProblem(member, container, needed) is { } problem)
        {
            return new RefusalReason(RefusalCodes.Inaccessible, $"{Description(member)} can't be widened: {problem}", Ranges.FromLocation(member.Locations[0]), null);
        }

        var declaration = DeclarationOf(member);
        if (declaration is null)
        {
            // Left as it is, so the compile check refuses the move.
            return null;
        }

        WriteAccessibility(declaration, needed);
        WidenedNames.Add(member.Name);
        Warnings.Add(new Warning(WarningCodes.AccessibilityWidened, $"{Description(member)} is widened from `{Keywords(current)}` to `{Keywords(needed)}`.", Ranges.FromLocation(member.Locations[0])));
        return null;
    }

    string? FindWideningProblem(ISymbol member, INamedTypeSymbol container, Accessibility needed)
    {
        if (member.IsVirtual || member.IsAbstract || member.IsOverride)
        {
            return "it takes part in dynamic dispatch.";
        }

        if (MethodTargets.PatternNames.Contains(member.Name))
        {
            return "its name is looked up by pattern.";
        }

        // Only a public member implements an interface member implicitly.
        var isNamedByAnInterface = needed == Accessibility.Public
            && this._types
                .Where(type => DerivesFromOrIs(type, container))
                .Any(type => type.AllInterfaces.Any(implemented => !implemented.GetMembers(member.Name).IsEmpty));
        return isNamedByAnInterface ? "it could start implementing an interface member of the same name." : null;
    }

    MemberDeclarationSyntax? DeclarationOf(ISymbol member)
    {
        if (member.DeclaringSyntaxReferences is not [var reference])
        {
            return null;
        }

        return reference.GetSyntax(this._cancellationToken) switch
        {
            VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Variables.Count: 1, Parent: BaseFieldDeclarationSyntax field } } => field,
            // A record declares its implicit copy constructor, which has no accessibility of its own to write.
            BaseTypeDeclarationSyntax => null,
            MemberDeclarationSyntax declaration => declaration,
            _ => null,
        };
    }

    /// <summary>Replaces the declaration's accessibility keywords, or writes them before its first token after any attributes.</summary>
    void WriteAccessibility(MemberDeclarationSyntax declaration, Accessibility level)
    {
        var document = this._solution.GetDocument(declaration.SyntaxTree)!.Id;
        var written = declaration.Modifiers.Where(modifier => SyntaxFacts.IsAccessibilityModifier(modifier.Kind())).ToList();
        if (written.Count == 0)
        {
            var start = declaration.ChildNodesAndTokens().First(child => !child.IsKind(SyntaxKind.AttributeList)).SpanStart;
            Edits.Add(SourceEdit.Insert(document, start, new LiteralPiece(Keywords(level) + " ")));
            return;
        }

        Edits.Add(SourceEdit.Replace(document, written[0].Span, new LiteralPiece(Keywords(level))));
        Edits.AddRange(written.Skip(1).Select(modifier => SourceEdit.Delete(document, Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(modifier.SpanStart, modifier.FullSpan.End))));
    }

    static string Description(ISymbol member)
        => member is IMethodSymbol { MethodKind: MethodKind.Constructor }
            ? $"The constructor `{member.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}`"
            : $"`{member.Name}`";

    static string Keywords(Accessibility level) => SyntaxFacts.GetText(level);

    static bool Includes(Accessibility wider, Accessibility narrower) => narrower switch
    {
        Accessibility.Internal => wider is Accessibility.Internal or Accessibility.ProtectedOrInternal or Accessibility.Public,
        Accessibility.Protected => wider is Accessibility.Protected or Accessibility.ProtectedOrInternal or Accessibility.Public,
        _ => Array.IndexOf(Levels, wider) >= Array.IndexOf(Levels, narrower),
    };

    /// <summary>Structs and static classes can't declare protected members.</summary>
    static bool CanDeclare(INamedTypeSymbol container, Accessibility level)
        => (!container.IsStatic && container.TypeKind == TypeKind.Class)
            || level is Accessibility.Private or Accessibility.Internal or Accessibility.Public;

    static bool Allows(Accessibility level, INamedTypeSymbol container, INamedTypeSymbol? type)
    {
        var isInternal = type is null || container.ContainingAssembly.Name == type.ContainingAssembly.Name || container.ContainingAssembly.GivesAccessTo(type.ContainingAssembly);
        var isDerived = Outwards(type).Any(outer => DerivesFromOrIs(outer, container));
        return level switch
        {
            Accessibility.Private => Outwards(type).Any(outer => SameType(outer, container)),
            Accessibility.ProtectedAndInternal => isInternal && isDerived,
            Accessibility.Internal => isInternal,
            Accessibility.Protected => isDerived,
            Accessibility.ProtectedOrInternal => isInternal || isDerived,
            _ => true,
        };
    }

    static IEnumerable<INamedTypeSymbol> Outwards(INamedTypeSymbol? type)
    {
        for (; type is not null; type = type.ContainingType)
        {
            yield return type;
        }
    }

    static bool DerivesFromOrIs(INamedTypeSymbol type, INamedTypeSymbol baseType)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (SameType(current, baseType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Compares by name, since another project sees the type through its own compilation.</summary>
    static bool SameType(INamedTypeSymbol first, INamedTypeSymbol second)
        => first.OriginalDefinition.ToDisplayString() == second.OriginalDefinition.ToDisplayString();
}
