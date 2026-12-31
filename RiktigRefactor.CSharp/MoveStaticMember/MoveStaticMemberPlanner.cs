using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Plans Move Static Member: finds the member and the target type, checks the preconditions, and writes the edits that move the declaration and update every reference.
/// With <c>checkPreconditions</c> off it writes what it can and skips every check, for the naive implementation the tests compare against.
/// </summary>
public class MoveStaticMemberPlanner
{
    static readonly HashSet<string> ContextAttributeNames =
    [
        with(StringComparer.Ordinal),
        "SkipLocalsInitAttribute",
        "RequiresPreviewFeaturesAttribute",
        "SupportedOSPlatformAttribute",
        "UnsupportedOSPlatformAttribute",
        "RequiresUnreferencedCodeAttribute",
        "RequiresDynamicCodeAttribute",
        "RequiresAssemblyFilesAttribute",
    ];

    readonly Solution _solution;
    readonly ISymbol _member;
    readonly INamedTypeSymbol _source;
    readonly INamedTypeSymbol _target;
    readonly MemberDeclarationSyntax _declaration;
    readonly DocumentId _sourceDocument;
    readonly TypeDeclarationSyntax _targetDeclaration;
    readonly TargetCreation? _creation;
    readonly bool _checkPreconditions;
    readonly CancellationToken _cancellationToken;
    readonly List<SourceEdit> _edits = [];
    readonly List<(DocumentId Document, TextSpan Span)> _replacedQualifiers = [];
    readonly List<Warning> _warnings = [];
    Compilation? _compilation;
    RefusalReason? _delegateIdentityChange;
    List<SourcePiece> _createdUsings = [];
    List<SourcePiece> _createdMoved = [];

    MoveStaticMemberPlanner(Solution solution, ISymbol member, MemberDeclarationSyntax declaration, INamedTypeSymbol target, TypeDeclarationSyntax targetDeclaration, TargetCreation? creation, bool checkPreconditions, CancellationToken cancellationToken)
    {
        this._creation = creation;
        this._solution = solution;
        this._member = member;
        this._source = member.ContainingType;
        this._target = target;
        this._declaration = declaration;
        this._sourceDocument = solution.GetDocumentId(declaration.SyntaxTree)!;
        this._targetDeclaration = targetDeclaration;
        this._checkPreconditions = checkPreconditions;
        this._cancellationToken = cancellationToken;
    }

    public static async Task<(MoveStaticMemberPlan? Plan, RefusalReason? Refusal)> PlanAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string target,
        bool checkPreconditions,
        bool widenAccessibility,
        bool createTarget,
        CancellationToken cancellationToken)
    {
        var (member, refusal) = await FindMemberAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (member is null)
        {
            return (null, refusal);
        }

        var declaration = MovedDeclaration(member, cancellationToken)!;
        var sourceProject = solution.GetDocument(declaration.SyntaxTree)!.Project;
        var targetType = await FindTargetAsync(sourceProject, target, cancellationToken).ConfigureAwait(false);
        TargetCreation? creation = null;
        if (targetType is null)
        {
            if (!createTarget)
            {
                return (null, await RefuseMissingTargetAsync(sourceProject, target, cancellationToken).ConfigureAwait(false));
            }

            (creation, refusal) = await TargetCreation.PlanAsync(solution, member, declaration, target, checkPreconditions, cancellationToken).ConfigureAwait(false);
            if (creation is null)
            {
                return (null, refusal);
            }

            // From here on, the move is planned in the solution that has the new, empty type.
            solution = creation.Solution;
            member = (await FindMemberAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false)).Member!;
            declaration = MovedDeclaration(member, cancellationToken)!;
            targetType = (await FindTargetAsync(solution.GetProject(sourceProject.Id)!, target, cancellationToken).ConfigureAwait(false))!;
        }

        var targetDeclaration = targetType.DeclaringSyntaxReferences
            .Select(reference => reference.GetSyntax(cancellationToken))
            .OfType<TypeDeclarationSyntax>()
            .First(syntax => SymbolIdentity.RegularDocumentId(solution, syntax.SyntaxTree) is not null);
        var planner = new MoveStaticMemberPlanner(solution, member, declaration, targetType, targetDeclaration, creation, checkPreconditions, cancellationToken);
        refusal = await planner.PlanAsync().ConfigureAwait(false);
        if (refusal is null && widenAccessibility)
        {
            refusal = await planner.PlanWideningAsync().ConfigureAwait(false);
        }

        return refusal is null ? (planner.Plan(), null) : (null, refusal);
    }

    static async Task<(ISymbol? Member, RefusalReason? Refusal)> FindMemberAsync(Solution solution, DocumentId documentId, int position, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var found = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (found is null or INamespaceOrTypeSymbol or ILocalSymbol or IParameterSymbol or IRangeVariableSymbol or ILabelSymbol)
        {
            return (null, RefactoringResult.ReasonAt(RefusalCodes.NoSymbol, "There is no member at the cursor.", null, "Put the cursor on the member's name."));
        }

        var member = SymbolIdentity.Normalize(found);
        return FindUnmovableMember(member, cancellationToken) is { } unmovable ? (null, unmovable) : (member, null);
    }

    static async Task<RefusalReason> RefuseMissingTargetAsync(Project sourceProject, string target, CancellationToken cancellationToken)
    {
        var compilation = (await sourceProject.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
        var suggestion = TargetCreation.CouldCreate(compilation, target)
            ? "Check the name, or create the target as part of the move (`--create-target`)."
            : "Write the target's namespace-qualified name, such as `Shop.Pricing`.";
        return RefactoringResult.ReasonAt(RefusalCodes.InvalidTarget, $"`{target}` is not a class, struct or record with a body declared in the same project as the member.", null, suggestion);
    }

    MoveStaticMemberPlan Plan()
    {
        if (this._creation is null)
        {
            return new MoveStaticMemberPlan(this._member, this._edits, this._replacedQualifiers, this._warnings, [], this._delegateIdentityChange);
        }

        var created = this._creation.Document(this._target, this._createdUsings, this._createdMoved);
        return new MoveStaticMemberPlan(this._member, this._edits, this._replacedQualifiers, [this._creation.Warning(this._member.Locations[0]), .. this._warnings], [created], this._delegateIdentityChange);
    }

    static RefusalReason? FindUnmovableMember(ISymbol member, CancellationToken cancellationToken)
    {
        var location = member.Locations.FirstOrDefault();
        if (member is IMethodSymbol { IsStatic: false } or IPropertySymbol { IsStatic: false } or IEventSymbol { IsStatic: false } or IFieldSymbol { IsStatic: false, IsConst: false })
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, $"`{member.Name}` is an instance member, which needs an instance.", location, "Use Make Method Static first.");
        }

        var isSupportedKind = member is IMethodSymbol { MethodKind: MethodKind.Ordinary, IsExtern: false, IsPartialDefinition: false, PartialImplementationPart: null, PartialDefinitionPart: null }
            or IFieldSymbol or IPropertySymbol { IsIndexer: false } or IEventSymbol;
        var isInSupportedType = member.ContainingType is { TypeKind: TypeKind.Class or TypeKind.Struct, IsImplicitlyDeclared: false };
        if (!isSupportedKind || !isInSupportedType || member.IsAbstract || member.IsVirtual || member.IsOverride || MovedDeclaration(member, cancellationToken) is null)
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, $"`{member.Name}` is not a static method, field, property, event or constant declared once, with its own declaration, in a class, struct or record.", location, null);
        }

        return null;
    }

    /// <summary>The declaration to move; a field must be the only variable its declaration declares.</summary>
    static MemberDeclarationSyntax? MovedDeclaration(ISymbol member, CancellationToken cancellationToken)
    {
        if (member.DeclaringSyntaxReferences is not [var reference])
        {
            return null;
        }

        return reference.GetSyntax(cancellationToken) switch
        {
            VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Variables.Count: 1, Parent: BaseFieldDeclarationSyntax field } } => field,
            MethodDeclarationSyntax method when method.Body is not null || method.ExpressionBody is not null => method,
            PropertyDeclarationSyntax property => property,
            EventDeclarationSyntax eventDeclaration => eventDeclaration,
            _ => null,
        };
    }

    static async Task<INamedTypeSymbol?> FindTargetAsync(Project project, string target, CancellationToken cancellationToken)
    {
        var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var unqualified = target.StartsWith("global::", StringComparison.Ordinal) ? target["global::".Length..] : target;
        return MethodTargets.AllTypes(compilation!.Assembly.GlobalNamespace)
            .Where(type => type.TypeKind is TypeKind.Class or TypeKind.Struct && type.ToDisplayString() == unqualified)
            .FirstOrDefault(type => type.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax(cancellationToken) is TypeDeclarationSyntax { OpenBraceToken.RawKind: not 0 }));
    }

    async Task<RefusalReason?> PlanAsync()
    {
        if (this._checkPreconditions && await FindProblemAsync().ConfigureAwait(false) is { } problem)
        {
            return problem;
        }

        var referenceProblem = await PlanReferencesAsync().ConfigureAwait(false);
        if (referenceProblem is not null)
        {
            return referenceProblem;
        }

        await PlanQualifiedNamesInDeclarationAsync().ConfigureAwait(false);
        if (this._checkPreconditions && await FindAliasInInterpolationAsync().ConfigureAwait(false) is { } aliasProblem)
        {
            return aliasProblem;
        }

        await PlanMoveAsync().ConfigureAwait(false);
        this._warnings.AddRange(await StringsMatchingName.FindAsync(this._solution, this._member.Name, $"A string equals the name `{this._member.Name}`. If it's used to find the member by reflection, it won't be found in `{this._source.Name}`.", this._cancellationToken).ConfigureAwait(false));
        return await PlanImportsAsync().ConfigureAwait(false);
    }

    async Task<RefusalReason?> PlanWideningAsync()
    {
        var (widening, refusal) = await AccessibilityWidening.PlanAsync(this._solution, this._member, this._declaration, this._target, this._checkPreconditions, this._cancellationToken).ConfigureAwait(false);

        // First, so that a keyword written where a qualifier is also inserted comes before it.
        this._edits.InsertRange(0, widening.Edits);
        this._warnings.AddRange(widening.Warnings);
        if (refusal is null && this._checkPreconditions)
        {
            // Run-time binding finds only accessible members, so it would start to find the widened ones.
            refusal = await DynamicAccess.FindAsync(this._solution, widening.WidenedNames, this._cancellationToken).ConfigureAwait(false)
                ?? await NamesWithoutMeaning.FindAsync(this._solution, widening.WidenedNames, this._cancellationToken).ConfigureAwait(false);
        }

        return refusal;
    }

    async Task<RefusalReason?> PlanImportsAsync()
    {
        var targetDocument = this._solution.GetDocument(this._targetDeclaration.SyntaxTree)!;
        var sourceModel = (await this._solution.GetDocument(this._sourceDocument)!.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
        var targetModel = (await targetDocument.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
        var missing = ImportsForMovedDeclaration.FindMissingNamespaces(sourceModel, this._declaration, targetModel, this._targetDeclaration, this._cancellationToken);
        if (this._creation is not null)
        {
            this._createdUsings = ImportsForMovedDeclaration.UsingDirectives(missing, this._creation.Newline);
            return null;
        }

        if (missing.Count == 0)
        {
            return null;
        }

        var root = this._targetDeclaration.SyntaxTree.GetCompilationUnitRoot(this._cancellationToken);
        if (this._checkPreconditions && ImportsForMovedDeclaration.HasConditionalUsings(root))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.PreprocessorRegion, "The target's file needs a `using`, and its `using`s are conditionally compiled.", this._targetDeclaration.Identifier.GetLocation(), null);
        }

        this._edits.Add(ImportsForMovedDeclaration.AddUsings(targetDocument.Id, root, missing));
        return null;
    }

    async Task<RefusalReason?> FindProblemAsync()
    {
        this._compilation = (await this._solution.GetDocument(this._sourceDocument)!.Project.GetCompilationAsync(this._cancellationToken).ConfigureAwait(false))!;
        this._delegateIdentityChange = new SharedDelegates(this._compilation, this._declaration, this._cancellationToken).FindChange([this._source, this._target]);
        var location = this._member.Locations[0];
        if (SymbolEqualityComparer.Default.Equals(this._source, this._target))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.InvalidTarget, $"`{this._member.Name}` is already in `{this._target.Name}`.", location, null);
        }

        if (MoveGenerics.IsGenericOrInGeneric(this._source) || MoveGenerics.IsGenericOrInGeneric(this._target))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.GenericType, "The member's type or the target is generic, or nested in a generic type; each constructed type has its own static state and type parameters.", location, null);
        }

        if (this._member is IMethodSymbol { IsExtensionMethod: true } && !this._target.IsStatic)
        {
            return RefactoringResult.ReasonAt(RefusalCodes.InvalidTarget, "An extension method can only move to a static class.", location, null);
        }

        if (this._member is IMethodSymbol { IsExtensionMethod: true } && (this._target.ContainingType is not null || MethodTargets.PatternNames.Contains(this._member.Name)))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.InvalidTarget, "An extension method can only move to a top-level static class, and not when its name is looked up by pattern.", location, null);
        }

        if (RecognizedNames.MayBeRecognized(this._member, this._member.Name) || RecognizedNames.MayBeRecognized(this._target, this._target.Name))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, $"The compiler or the runtime may recognize `{this._source.Name}`, `{this._target.Name}` or `{this._member.Name}` by its full name.", location, null);
        }

        if (this._member.Name == "Main" && this._member is IMethodSymbol)
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, "`Main` may be the program's entry point, which is found by its containing type.", location, null);
        }

        if (this._member.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.ModuleInitializerAttribute"))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, "Module initializers run in an order that depends on where they are declared, which the move would change.", location, null);
        }

        return FindNameCollision()
            ?? FindLockOnType()
            ?? FindInitializationProblem()
            ?? FindContextAttributeDifference()
            ?? FindUnmovableOperation()
            ?? await FindLookupByNameAsync().ConfigureAwait(false)
            ?? FindPreprocessorDirectiveInDeclaration()
            ?? FindConditionalCompilationAround()
            ?? await FindDisabledTextAsync(this._solution, this._member.Name, this._cancellationToken).ConfigureAwait(false)
            ?? await FindConfigurationDependentCodeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Another configuration can give either type a static constructor, and can give a name that the move writes or moves another meaning, also in the projects that use the member.
    /// In a member of either type it can also make a delegate that shares something with one that the moved member makes.
    /// </summary>
    async Task<RefusalReason?> FindConfigurationDependentCodeAsync()
    {
        var typeParts = this._member.ContainingType.DeclaringSyntaxReferences.Concat(this._target.DeclaringSyntaxReferences);
        if (typeParts.Select(part => ConfigurationDependentCode.FindInMember(part.GetSyntax(this._cancellationToken), this._solution)).FirstOrDefault(problem => problem is not null) is { } inEitherType)
        {
            return inEitherType;
        }

        var project = this._solution.GetDocument(this._sourceDocument)!.Project.Id;
        foreach (var affected in this._solution.GetProjectDependencyGraph().GetProjectsThatTransitivelyDependOnThisProject(project).Prepend(project))
        {
            if (await ConfigurationDependentCode.FindRefusalAsync(this._solution.GetProject(affected)!, "names might mean something else, or a type might be initialized at another time, there", this._cancellationToken).ConfigureAwait(false) is { } refusal)
            {
                return refusal;
            }
        }

        return null;
    }

    RefusalReason? FindNameCollision()
    {
        var location = this._member.Locations[0];
        var existing = this._target.GetMembers(this._member.Name).Cast<ISymbol>().Concat(this._target.GetTypeMembers(this._member.Name));
        if (existing.Any(other => this._member is not IMethodSymbol || other is not IMethodSymbol))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NameCollision, $"`{this._target.Name}` already has a member named `{this._member.Name}`.", location, "Rename the member first.");
        }

        for (var baseType = this._target.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (!baseType.GetMembers(this._member.Name).IsEmpty || !baseType.GetTypeMembers(this._member.Name).IsEmpty)
            {
                return RefactoringResult.ReasonAt(RefusalCodes.NameCollision, $"`{this._member.Name}` would hide a member of `{baseType.Name}`, a base type of the target.", location, "Rename the member first.");
            }
        }

        return null;
    }

    RefusalReason? FindLockOnType()
    {
        IEnumerable<IMethodSymbol?> methods = this._member switch
        {
            IMethodSymbol method => [method],
            IPropertySymbol property => [property.GetMethod, property.SetMethod],
            IEventSymbol @event => [@event.AddMethod, @event.RemoveMethod],
            _ => [],
        };
        var isSynchronized = methods.OfType<IMethodSymbol>().Any(SynchronizedFunctions.IsSynchronized)
            || SynchronizedFunctions.AreIn(this._compilation!.GetSemanticModel(this._declaration.SyntaxTree), this._declaration, this._cancellationToken);
        var locksType = this._declaration.DescendantNodes().OfType<LockStatementSyntax>().Any(statement => statement.Expression is TypeOfExpressionSyntax);
        return isSynchronized || locksType
            ? RefactoringResult.ReasonAt(RefusalCodes.LockOnType, "The member locks on its type object, or an object of its type, which would change.", this._member.Locations[0], null)
            : null;
    }

    /// <summary>
    /// An attribute on a type can say something about the code of its members.
    /// `[SkipLocalsInit]` decides whether their locals start as zero; the others decide what analyzers let them call, which can be a build error.
    /// </summary>
    RefusalReason? FindContextAttributeDifference()
    {
        var different = ContextAttributes(this._source).ToHashSet(StringComparer.Ordinal);
        different.SymmetricExceptWith(ContextAttributes(this._target));
        return different.Count == 0
            ? null
            : RefactoringResult.ReasonAt(RefusalCodes.InvalidTarget, $"Only one of the types has `[{different.First()}]`, which says something about the code in it.", this._member.Locations[0], null);
    }

    static IEnumerable<string> ContextAttributes(INamedTypeSymbol type)
    {
        for (var container = type; container is not null; container = container.ContainingType)
        {
            foreach (var attribute in container.GetAttributes().Where(attribute => ContextAttributeNames.Contains(attribute.AttributeClass?.Name ?? string.Empty)))
            {
                yield return attribute.ToString()!;
            }
        }
    }

    RefusalReason? FindUnmovableOperation()
    {
        var model = this._compilation!.GetSemanticModel(this._declaration.SyntaxTree);
        var operations = OperationDescriber.Roots(model, this._cancellationToken)
            .Where(root => this._declaration.Span.Contains(root.Syntax.Span))
            .SelectMany(OperationDescriber.Flatten);
        return MovableOperations.FindUnmovableWithMember(operations) is { } unmovable
            ? RefactoringResult.ReasonAt(RefusalCodes.UnsupportedConstruct, $"The member contains `{unmovable.Syntax}`, whose meaning may depend on the type it is in.", unmovable.Syntax.GetLocation(), null)
            : null;
    }

    /// <summary>A dynamically bound call picks a member by name at run time, among the members the type then has, and an `[UnsafeAccessor]` and reflection look for it in the source.</summary>
    async Task<RefusalReason?> FindLookupByNameAsync()
        => await DynamicAccess.FindAsync(this._solution, [this._member.Name], this._cancellationToken).ConfigureAwait(false)
            ?? await UnsafeAccessors.FindAsync(this._solution, this._member.Name, this._member.Name, this._cancellationToken).ConfigureAwait(false)
            ?? await ReflectionLookups.FindMemberAsync(this._solution, this._member, this._target, this._cancellationToken).ConfigureAwait(false)
            ?? ReflectionLookups.Refuse(await NamesAsTexts.FindAsync(this._solution, [this._member.Name], null, this._cancellationToken).ConfigureAwait(false))
            ?? ReflectionLookups.Refuse([.. NamesMadeFromOtherNames.Find(this._member, this._member.Name, this._member.Name)])
            ?? await NamesWithoutMeaning.FindAsync(this._solution, [this._member.Name], this._cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// When a type's static state is initialized is observable, so the member's own initializer must be a constant,
    /// and neither type may have a static constructor or, when the member has storage, a static initializer that isn't a constant.
    /// </summary>
    RefusalReason? FindInitializationProblem()
    {
        if (this._member is IFieldSymbol { IsConst: true })
        {
            return null;
        }

        if (InitializerOf(this._declaration) is { } initializer && !StaticInitialization.IsConstant(this._member, initializer, this._compilation!, this._cancellationToken))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.InitializationOrder, $"`{this._member.Name}` has an initializer that is not a constant, and it would run at a different time.", initializer.GetLocation(), null);
        }

        var types = new[] { this._source, this._target };
        return MemberHasNoStorage()
            ? types.Select(FindStaticConstructorProblem).FirstOrDefault(problem => problem is not null)
            : types.Select(FindStaticInitializationProblem).FirstOrDefault(problem => problem is not null);
    }

    static RefusalReason? FindStaticConstructorProblem(INamedTypeSymbol type)
        => StaticInitialization.FindStaticConstructor(type) is { } constructor
            ? RefactoringResult.ReasonAt(RefusalCodes.InitializationOrder, $"`{type.Name}` has a static constructor, so using the member there would run it at a different time.", constructor, null)
            : null;

    RefusalReason? FindStaticInitializationProblem(INamedTypeSymbol type)
        => StaticInitialization.FindNonConstant(type, this._member, this._compilation!, this._cancellationToken) is { } initialization
            ? RefactoringResult.ReasonAt(RefusalCodes.InitializationOrder, $"`{type.Name}` has a static constructor or a static initializer that is not a constant, so using the member there would run it at a different time.", initialization, null)
            : null;

    bool MemberHasNoStorage() => this._member switch
    {
        IMethodSymbol => true,
        IPropertySymbol property => !property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property)),
        IEventSymbol => this._declaration is EventDeclarationSyntax,
        _ => false,
    };

    static ExpressionSyntax? InitializerOf(MemberDeclarationSyntax declaration) => declaration switch
    {
        BaseFieldDeclarationSyntax field => field.Declaration.Variables[0].Initializer?.Value,
        PropertyDeclarationSyntax property => property.Initializer?.Value,
        _ => null,
    };

    RefusalReason? FindPreprocessorDirectiveInDeclaration()
        => this._declaration.DescendantTrivia(descendIntoTrivia: true).Any(trivia => trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia))
            || this._declaration.GetLeadingTrivia().Any(trivia => trivia.IsDirective)
            ? RefactoringResult.ReasonAt(RefusalCodes.PreprocessorRegion, "The member's declaration contains a preprocessor directive.", this._member.Locations[0], null)
            : null;

    /// <summary>
    /// A `#define` or `#undef` decides which calls to `[Conditional]` methods its file compiles, and an `#if` around the member or the target makes it exist only in some configurations,
    /// so the member doesn't move out of or into such a file or region.
    /// </summary>
    RefusalReason? FindConditionalCompilationAround()
    {
        List<SyntaxNode> declarations = this._creation is null ? [this._declaration, this._targetDeclaration] : [this._declaration];
        var location = this._member.Locations[0];
        if (declarations.Any(declaration => Directives(declaration.SyntaxTree).Any(directive => directive is DefineDirectiveTriviaSyntax or UndefDirectiveTriviaSyntax)))
        {
            return RefactoringResult.ReasonAt(RefusalCodes.PreprocessorRegion, "The member's or the target's file has `#define` or `#undef`, which decides which calls to `[Conditional]` methods it compiles.", location, null);
        }

        return declarations.Any(IsInConditionalRegion)
            ? RefactoringResult.ReasonAt(RefusalCodes.PreprocessorRegion, "The member or the target is inside `#if`, so it exists only in some configurations.", location, null)
            : null;
    }

    static IEnumerable<DirectiveTriviaSyntax> Directives(SyntaxTree tree)
        => tree.GetRoot().DescendantTrivia().Select(trivia => trivia.GetStructure()).OfType<DirectiveTriviaSyntax>();

    static bool IsInConditionalRegion(SyntaxNode node)
    {
        var depth = 0;
        foreach (var directive in Directives(node.SyntaxTree).TakeWhile(directive => directive.SpanStart < node.SpanStart))
        {
            depth += directive switch
            {
                IfDirectiveTriviaSyntax => 1,
                EndIfDirectiveTriviaSyntax => -1,
                _ => 0,
            };
        }

        return depth > 0;
    }

    static async Task<RefusalReason?> FindDisabledTextAsync(Solution solution, string name, CancellationToken cancellationToken)
        => await MethodTargets.FindDisabledTextMentioningAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } disabled
            ? RefactoringResult.ReasonAt(RefusalCodes.PreprocessorRegion, $"A conditionally compiled region mentions `{name}`, so its references can't be updated in every configuration.", disabled, null)
            : null;

    async Task<RefusalReason?> PlanReferencesAsync()
    {
        foreach (var location in await MethodTargets.FindReferenceLocationsAsync(this._solution, this._member, this._cancellationToken).ConfigureAwait(false))
        {
            var document = this._solution.GetDocument(location.SourceTree)!;
            var root = await document.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false);
            var model = (await document.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            var token = root!.FindToken(location.SourceSpan.Start, findInsideTrivia: true);
            if (token.Parent is not SimpleNameSyntax name || name.Identifier.ValueText != this._member.Name)
            {
                if (this._checkPreconditions)
                {
                    return RefactoringResult.ReasonAt(RefusalCodes.ImplicitReference, $"`{this._member.Name}` is used implicitly here, and the use can't be rewritten.", location, null);
                }

                continue;
            }

            // An extension method called on a value doesn't name its type, so it needs no edit.
            if (document is SourceGeneratedDocument generated && model.GetSymbolInfo(name, this._cancellationToken).Symbol is not IMethodSymbol { ReducedFrom: not null })
            {
                if (this._checkPreconditions)
                {
                    return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, $"Source-generated code ({generated.HintName}) refers to `{this._member.Name}`, and generated code can't be edited.", location, null);
                }

                continue;
            }

            var problem = PlanReference(document.Id, model, name);
            if (problem is not null)
            {
                return problem;
            }
        }

        return null;
    }

    RefusalReason? PlanReference(DocumentId documentId, SemanticModel model, SimpleNameSyntax name)
    {
        var attribute = FindAttributeGivenName(name);
        if (attribute is not null && IsFrameworkAttribute(attribute, model))
        {
            this._warnings.Add(FrameworkUse.WarnAboutNameInAttribute(this._member.Name, Ranges.FromSpan(attribute.SyntaxTree, attribute.Span)));
        }
        else if (this._checkPreconditions && attribute is not null)
        {
            return RefactoringResult.ReasonAt(RefusalCodes.StringNamesSymbol, $"An attribute is given the name of `{this._member.Name}`, and may look for it in the type it is in, as test data attributes do.", name.GetLocation(), null);
        }

        if (model.GetSymbolInfo(name, this._cancellationToken).Symbol is IMethodSymbol { ReducedFrom: not null })
        {
            return null;
        }

        var qualifier = MethodTargets.QualifierOf(name);
        if (qualifier is null)
        {
            Insert(documentId, name.SpanStart, TargetType(model, name.SpanStart), new LiteralPiece("."));
            return null;
        }

        if (this._checkPreconditions && model.GetSymbolInfo(qualifier, this._cancellationToken).Symbol is not INamedTypeSymbol)
        {
            return RefactoringResult.ReasonAt(RefusalCodes.NotMovable, $"`{qualifier}` is not a type name, so the reference can't be rewritten.", qualifier.GetLocation(), null);
        }

        this._replacedQualifiers.Add((documentId, qualifier.Span));
        Replace(documentId, qualifier.Span, TargetType(model, qualifier.SpanStart));
        return null;
    }

    /// <summary>The attribute that is given the name in a <c>nameof</c>, or null.</summary>
    static AttributeSyntax? FindAttributeGivenName(SimpleNameSyntax name)
        => name.Ancestors().OfType<InvocationExpressionSyntax>().Any(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" })
            ? name.Ancestors().OfType<AttributeSyntax>().FirstOrDefault()
            : null;

    bool IsFrameworkAttribute(AttributeSyntax attribute, SemanticModel model)
        => FrameworkUse.IsFrameworkAttribute(model.GetSymbolInfo(attribute, this._cancellationToken).Symbol?.ContainingType);

    async Task PlanQualifiedNamesInDeclarationAsync()
    {
        var model = (await this._solution.GetDocument(this._sourceDocument)!.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
        this._edits.AddRange(SourceScopeNames.Qualify(model, this._sourceDocument, this._declaration, this._source, symbol => SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(symbol), this._member), this._cancellationToken));
    }

    /// <summary>In an interpolation, the `:` of `global::` starts a format, unless parentheses or brackets are around it.</summary>
    async Task<RefusalReason?> FindAliasInInterpolationAsync()
    {
        foreach (var edit in this._edits.Where(edit => edit.Pieces.OfType<TypePiece>().Any(type => type.Text.Contains("::", StringComparison.Ordinal))))
        {
            var root = (await this._solution.GetDocument(edit.Document)!.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false))!;
            var place = root.FindToken(edit.Span.Start, findInsideTrivia: true).Parent!;
            var nearest = place.AncestorsAndSelf().FirstOrDefault(node => node is InterpolationSyntax or StatementSyntax
                || (node is ParenthesizedExpressionSyntax or BaseArgumentListSyntax && node.SpanStart < edit.Span.Start));
            if (nearest is InterpolationSyntax)
            {
                return RefactoringResult.ReasonAt(RefusalCodes.BindingWouldChange, $"The reference in `{nearest}` would need `global::`, whose `:` would start a format there.", place.GetLocation(), "Put parentheses around the expression in the interpolation.");
            }
        }

        return null;
    }

    async Task PlanMoveAsync()
    {
        if (this._creation is null)
        {
            this._edits.AddRange(await DeclarationMove.PlanAsync(this._solution, this._declaration, this._targetDeclaration, this._cancellationToken).ConfigureAwait(false));
            return;
        }

        var (edits, moved) = await DeclarationMove.PlanIntoNewFileAsync(this._solution, this._declaration, this._creation.MemberIndent, this._creation.Newline, this._cancellationToken).ConfigureAwait(false);
        this._edits.AddRange(edits);
        this._createdMoved = moved;
    }

    TypePiece TargetType(SemanticModel model, int position) => new(this._target.ToMinimalDisplayString(model, position), this._target);

    void Insert(DocumentId documentId, int position, params SourcePiece[] pieces)
        => Replace(documentId, new TextSpan(position, 0), pieces);

    void Replace(DocumentId documentId, TextSpan span, params SourcePiece[] pieces)
        => this._edits.Add(SourceEdit.Replace(documentId, span, pieces));
}
