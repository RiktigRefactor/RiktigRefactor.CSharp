using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>
/// Plans Replace duplicate method with call: finds both methods, checks that they are identical after binding and the other preconditions,
/// and writes the edits that retarget every reference to the duplicate and delete it.
/// With <c>checkPreconditions</c> off it writes what it can and skips every check, for the naive implementation the tests compare against.
/// </summary>
public class ReplaceDuplicateMethodPlanner
{
    readonly Solution _solution;
    readonly MethodSide _keep;
    readonly MethodSide _duplicate;
    readonly DocumentId _duplicateDocument;
    readonly bool _checkPreconditions;
    readonly CancellationToken _cancellationToken;
    readonly List<SourceEdit> _edits = [];
    readonly List<(DocumentId Document, TextSpan Span)> _removedNames = [];
    readonly List<Warning> _warnings = [];
    readonly List<INamedTypeSymbol?> _retargetedFrom = [];
    readonly Dictionary<DocumentId, List<INamespaceSymbol>> _neededImports = [];

    ReplaceDuplicateMethodPlanner(Solution solution, MethodSide keep, MethodSide duplicate, bool checkPreconditions, CancellationToken cancellationToken)
    {
        this._solution = solution;
        this._keep = keep;
        this._duplicate = duplicate;
        this._duplicateDocument = solution.GetDocumentId(duplicate.Declaration.SyntaxTree)!;
        this._checkPreconditions = checkPreconditions;
        this._cancellationToken = cancellationToken;
    }

    enum ReferenceKind
    {
        Call,
        Value,
        Cref,
        NameOf,
    }

    IMethodSymbol Keep => this._keep.Method;

    IMethodSymbol Duplicate => this._duplicate.Method;

    bool IsSameContainingType => SymbolEqualityComparer.Default.Equals(Keep.ContainingType, Duplicate.ContainingType);

    public static async Task<(ReplaceDuplicateMethodPlan? Plan, RefusalReason? Refusal)> PlanAsync(
        Solution solution,
        DocumentId keepDocumentId,
        int keepPosition,
        DocumentId duplicateDocumentId,
        int duplicatePosition,
        bool checkPreconditions,
        bool widenAccessibility,
        CancellationToken cancellationToken)
    {
        var keep = await FindMethodAsync(solution, keepDocumentId, keepPosition, cancellationToken).ConfigureAwait(false);
        var duplicate = await FindMethodAsync(solution, duplicateDocumentId, duplicatePosition, cancellationToken).ConfigureAwait(false);
        if (keep is null || duplicate is null)
        {
            var which = keep is null ? "the method to keep" : "the duplicate";
            return (null, Refuse(RefusalCodes.NoSymbol, $"There is no method at the cursor for {which}.", null, "Put each cursor on a method's name, in its declaration or a reference."));
        }

        if (SymbolEqualityComparer.Default.Equals(keep, duplicate))
        {
            return (null, Refuse(RefusalCodes.NotReplaceable, $"Both cursors are on `{keep.Name}`.", keep.Locations.FirstOrDefault(), "Put one cursor on the method to keep and the other on its duplicate."));
        }

        var keepSide = await SideAsync(solution, keep, cancellationToken).ConfigureAwait(false);
        var duplicateSide = await SideAsync(solution, duplicate, cancellationToken).ConfigureAwait(false);
        if (keepSide is null || duplicateSide is null)
        {
            var method = keepSide is null ? keep : duplicate;
            return (null, Refuse(RefusalCodes.NotReplaceable, $"`{method.Name}` is not a method with a body declared once in the workspace.", method.Locations.FirstOrDefault(), null));
        }

        var planner = new ReplaceDuplicateMethodPlanner(solution, keepSide, duplicateSide, checkPreconditions, cancellationToken);
        var refusal = checkPreconditions ? await planner.FindProblemAsync().ConfigureAwait(false) : null;
        refusal ??= await planner.PlanReferencesAsync().ConfigureAwait(false);
        if (refusal is null)
        {
            planner.PlanDeletion();
            refusal = await planner.PlanImportsAsync().ConfigureAwait(false);
        }

        if (refusal is null && checkPreconditions)
        {
            refusal = await planner.FindShiftedCallerLineNumberAsync().ConfigureAwait(false);
        }

        if (refusal is null && widenAccessibility)
        {
            refusal = await planner.PlanWideningAsync().ConfigureAwait(false);
        }

        if (refusal is not null)
        {
            return (null, refusal);
        }

        planner.WarnIfVisibleOutsideWorkspace();
        return (new ReplaceDuplicateMethodPlan(planner._edits, planner._removedNames, planner._warnings), null);
    }

    static async Task<IMethodSymbol?> FindMethodAsync(Solution solution, DocumentId documentId, int position, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        return await MethodTargets.FindMethodAtAsync(document, position, cancellationToken).ConfigureAwait(false);
    }

    static async Task<MethodSide?> SideAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (method.DeclaringSyntaxReferences is not [var reference]
            || reference.GetSyntax(cancellationToken) is not MethodDeclarationSyntax declaration
            || (declaration.Body is null && declaration.ExpressionBody is null)
            || SymbolIdentity.RegularDocumentId(solution, declaration.SyntaxTree) is not { } documentId)
        {
            return null;
        }

        var model = await solution.GetDocument(documentId)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        return new MethodSide(method, declaration, model!);
    }

    async Task<RefusalReason?> FindProblemAsync()
        => FindUnsupportedMethod(this._duplicate)
            ?? FindUnsupportedMethod(this._keep)
            ?? FindMismatchedKinds()
            ?? await FindDynamicDispatchAsync(Duplicate).ConfigureAwait(false)
            ?? await FindDynamicDispatchAsync(Keep).ConfigureAwait(false)
            ?? FindImplicitCalls()
            ?? FindPreprocessorDirective(this._duplicate)
            ?? FindPreprocessorDirective(this._keep)
            ?? await FindDisabledTextAsync().ConfigureAwait(false)
            ?? MethodEquivalence.FindDifference(this._duplicate, this._keep, this._cancellationToken)
            ?? DeclarationDependence.Find(this._duplicate, this._cancellationToken)
            ?? DeclarationDependence.Find(this._keep, this._cancellationToken)
            ?? await FindContainerProblemAsync().ConfigureAwait(false);

    static RefusalReason? FindUnsupportedMethod(MethodSide side)
    {
        var method = side.Method;
        var isOrdinary = method is { MethodKind: MethodKind.Ordinary, IsExtern: false, IsImplicitlyDeclared: false, IsPartialDefinition: false, PartialImplementationPart: null, PartialDefinitionPart: null }
            && side.Declaration.ExplicitInterfaceSpecifier is null
            && method.ContainingType is { TypeKind: TypeKind.Class or TypeKind.Struct, IsImplicitlyDeclared: false };
        if (!isOrdinary)
        {
            return Refuse(RefusalCodes.NotReplaceable, $"`{method.Name}` is not an ordinary method declared once, with a body, in a class, struct or record.", method.Locations[0], null);
        }

        return method.Name == "Main"
            ? Refuse(RefusalCodes.NotReplaceable, "`Main` may be the program's entry point, which is found by its name.", method.Locations[0], null)
            : null;
    }

    RefusalReason? FindMismatchedKinds()
    {
        var location = Duplicate.Locations[0];
        if (Duplicate.IsStatic != Keep.IsStatic)
        {
            return Refuse(RefusalCodes.NotReplaceable, "One method is static and the other is not.", location, "Use Make method static or Convert static method to instance method first.");
        }

        if (!Duplicate.IsStatic && !IsSameContainingType)
        {
            return Refuse(RefusalCodes.NotReplaceable, "Instance methods can only replace each other within the same type.", location, null);
        }

        var keepProject = this._solution.GetDocument(this._keep.Declaration.SyntaxTree)!.Project.Id;
        var duplicateProject = this._solution.GetDocument(this._duplicate.Declaration.SyntaxTree)!.Project.Id;
        return keepProject == duplicateProject
            ? null
            : Refuse(RefusalCodes.NotReplaceable, "The methods are in different projects, which can compile the same code differently.", location, null);
    }

    async Task<RefusalReason?> FindDynamicDispatchAsync(IMethodSymbol method)
    {
        var takesPartInDispatch = method.IsVirtual || method.IsAbstract || method.IsOverride || method.IsSealed
            || await MethodTargets.ImplementsInterfaceMemberAsync(this._solution, method, this._cancellationToken).ConfigureAwait(false);
        return takesPartInDispatch
            ? Refuse(RefusalCodes.DynamicDispatch, $"`{method.Name}` is virtual, abstract, an override, or implements an interface member.", method.Locations[0], null)
            : null;
    }

    RefusalReason? FindImplicitCalls()
    {
        if (MethodTargets.PatternNames.Contains(Duplicate.Name))
        {
            return Refuse(RefusalCodes.ImplicitReference, $"`{Duplicate.Name}` is a name the compiler looks up by pattern, so code can call it without naming it.", Duplicate.Locations[0], null);
        }

        var isCalledByRuntime = Duplicate.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString()
            is "System.Runtime.CompilerServices.ModuleInitializerAttribute" or "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute");
        return isCalledByRuntime
            ? Refuse(RefusalCodes.ImplicitReference, $"`{Duplicate.Name}` is called by the runtime.", Duplicate.Locations[0], null)
            : null;
    }

    static RefusalReason? FindPreprocessorDirective(MethodSide side)
    {
        var declaration = side.Declaration;
        var hasDirective = declaration.DescendantTrivia(descendIntoTrivia: true).Any(trivia => trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia))
            || declaration.GetLeadingTrivia().Any(trivia => trivia.IsDirective);
        return hasDirective || ConditionalRegions.Contains(declaration)
            ? Refuse(RefusalCodes.PreprocessorRegion, $"`{side.Method.Name}` is in or contains a conditionally compiled region.", side.Method.Locations[0], null)
            : null;
    }

    async Task<RefusalReason?> FindDisabledTextAsync()
        => await MethodTargets.FindDisabledTextMentioningAsync(this._solution, Duplicate.Name, this._cancellationToken).ConfigureAwait(false) is { } disabled
            ? Refuse(RefusalCodes.PreprocessorRegion, $"A conditionally compiled region mentions `{Duplicate.Name}`, so its references can't be updated in every configuration.", disabled, null)
            : null;

    /// <summary>Calls that move to another type run that type's static initialization instead, and lock a different type object.</summary>
    async Task<RefusalReason?> FindContainerProblemAsync()
    {
        if (IsSameContainingType)
        {
            return null;
        }

        var location = Duplicate.Locations[0];
        var types = new[] { Duplicate.ContainingType, Keep.ContainingType };
        if (types.Any(MoveGenerics.IsGenericOrInGeneric))
        {
            return Refuse(RefusalCodes.GenericType, "A method's type is generic, or nested in a generic type; each constructed type has its own static state and type parameters.", location, null);
        }

        if (new[] { Duplicate, Keep }.Any(IsSynchronized))
        {
            return Refuse(RefusalCodes.LockOnType, "The methods lock on their type objects, which differ.", location, null);
        }

        if (SkipsLocalsInit(Duplicate.ContainingType) != SkipsLocalsInit(Keep.ContainingType))
        {
            return Refuse(RefusalCodes.NotEquivalent, "Only one of the methods' types skips zeroing locals (`[SkipLocalsInit]`).", location, null);
        }

        if ((FindDynamicOperation(this._duplicate) ?? FindDynamicOperation(this._keep)) is { } dynamicOperation)
        {
            return Refuse(RefusalCodes.NotEquivalent, "The body uses `dynamic`, which the runtime binds with the accessibility of the type the code is in, and the types differ.", dynamicOperation, null);
        }

        var compilation = (await this._solution.GetDocument(this._duplicateDocument)!.Project.GetCompilationAsync(this._cancellationToken).ConfigureAwait(false))!;
        foreach (var type in types)
        {
            if (StaticInitialization.FindNonConstant(type, null, compilation, this._cancellationToken) is { } initialization)
            {
                return Refuse(RefusalCodes.InitializationOrder, $"`{type.Name}` has a static constructor or a static initializer that is not a constant, so calling the other type's method would run static initialization at a different time.", initialization, null);
            }
        }

        return null;
    }

    /// <summary>The compiler's decoding of <c>[MethodImpl]</c>, which accepts the options as a <c>MethodImplOptions</c> or a <c>short</c>.</summary>
    static bool IsSynchronized(IMethodSymbol method) => method.MethodImplementationFlags.HasFlag(System.Reflection.MethodImplAttributes.Synchronized);

    Location? FindDynamicOperation(MethodSide side)
        => side.Model.GetOperation(side.Declaration, this._cancellationToken)?.DescendantsAndSelf()
            .FirstOrDefault(operation => operation.Kind is OperationKind.DynamicInvocation or OperationKind.DynamicMemberReference or OperationKind.DynamicIndexerAccess or OperationKind.DynamicObjectCreation)
            ?.Syntax.GetLocation();

    static bool SkipsLocalsInit(INamedTypeSymbol type)
    {
        for (ISymbol? current = type; current is not null; current = current.ContainingSymbol)
        {
            if (current.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.SkipLocalsInitAttribute"))
            {
                return true;
            }
        }

        return false;
    }

    async Task<RefusalReason?> PlanReferencesAsync()
    {
        var keepIsUsedAsValue = this._checkPreconditions && await IsUsedAsValueAsync(Keep).ConfigureAwait(false);
        foreach (var location in await MethodTargets.FindReferenceLocationsAsync(this._solution, Duplicate, this._cancellationToken).ConfigureAwait(false))
        {
            var document = this._solution.GetDocument(location.SourceTree)!;
            var root = await document.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false);
            var model = (await document.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            var token = root!.FindToken(location.SourceSpan.Start, findInsideTrivia: true);
            if (token.Parent is not SimpleNameSyntax name || name.Identifier.ValueText != Duplicate.Name)
            {
                if (this._checkPreconditions)
                {
                    return Refuse(RefusalCodes.ImplicitReference, $"`{Duplicate.Name}` is used implicitly here, and the use can't be retargeted.", location, null);
                }

                continue;
            }

            var kind = ClassifyReference(model, name);
            if (this._checkPreconditions && kind == ReferenceKind.Value && keepIsUsedAsValue)
            {
                return Refuse(RefusalCodes.MethodIdentityObservable, $"Both methods are used as delegates or function pointers, which could be compared; after the change they would be equal.", location, null);
            }

            if (IsInDuplicateDeclaration(document.Id, name))
            {
                continue;
            }

            var problem = (this._checkPreconditions ? FindReferenceProblem(model, name, kind) : null) ?? PlanReference(document.Id, model, name, kind);
            if (problem is not null)
            {
                return problem;
            }
        }

        return null;
    }

    bool IsInDuplicateDeclaration(DocumentId documentId, SyntaxNode node)
        => documentId == this._duplicateDocument && this._duplicate.Declaration.FullSpan.Contains(node.Span);

    async Task<bool> IsUsedAsValueAsync(IMethodSymbol method)
    {
        foreach (var location in await MethodTargets.FindReferenceLocationsAsync(this._solution, method, this._cancellationToken).ConfigureAwait(false))
        {
            var document = this._solution.GetDocument(location.SourceTree)!;
            var root = await document.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false);
            var model = (await document.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            if (root!.FindToken(location.SourceSpan.Start, findInsideTrivia: true).Parent is not SimpleNameSyntax name || ClassifyReference(model, name) == ReferenceKind.Value)
            {
                return true;
            }
        }

        return false;
    }

    ReferenceKind ClassifyReference(SemanticModel model, SimpleNameSyntax name)
    {
        if (name.AncestorsAndSelf().Any(ancestor => ancestor is CrefSyntax))
        {
            return ReferenceKind.Cref;
        }

        if (name.Ancestors().Any(ancestor => ancestor is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } invocation
            && model.GetOperation(invocation, this._cancellationToken) is INameOfOperation))
        {
            return ReferenceKind.NameOf;
        }

        return InvocationOf(name) is null ? ReferenceKind.Value : ReferenceKind.Call;
    }

    static InvocationExpressionSyntax? InvocationOf(SimpleNameSyntax name)
    {
        ExpressionSyntax invoked = name.Parent switch
        {
            MemberAccessExpressionSyntax memberAccess when memberAccess.Name == name => memberAccess,
            MemberBindingExpressionSyntax binding => binding,
            _ => name,
        };
        return invoked.Parent is InvocationExpressionSyntax invocation && invocation.Expression == invoked ? invocation : null;
    }

    RefusalReason? FindReferenceProblem(SemanticModel model, SimpleNameSyntax name, ReferenceKind kind)
    {
        if (kind == ReferenceKind.NameOf)
        {
            return Refuse(RefusalCodes.MethodIdentityObservable, $"`nameof` reads the name `{Duplicate.Name}`, which would change.", name.GetLocation(), null);
        }

        if (ExpressionTrees.IsInsideExpressionTreeOrQuery(model, name, this._cancellationToken))
        {
            return Refuse(RefusalCodes.ExpressionTreeOrQuery, "The reference is inside an expression tree or a query, whose shape would show the method's name.", name.GetLocation(), null);
        }

        if (ConditionalRegions.Contains(name))
        {
            return Refuse(RefusalCodes.PreprocessorRegion, "The reference is in a conditionally compiled region.", name.GetLocation(), null);
        }

        if (IsInArgumentExpressionCapture(model, name))
        {
            return Refuse(RefusalCodes.MethodIdentityObservable, $"The reference is inside a call that passes its arguments' text (`[CallerArgumentExpression]`), which would show the new name.", name.GetLocation(), null);
        }

        var isReduced = model.GetSymbolInfo(name, this._cancellationToken).Symbol is IMethodSymbol { ReducedFrom: not null };
        if (!IsSameContainingType && !isReduced && QualifierOf(name) is { } qualifier && model.GetSymbolInfo(qualifier, this._cancellationToken).Symbol is not INamedTypeSymbol)
        {
            return Refuse(RefusalCodes.NotReplaceable, $"`{qualifier}` is not a type name, so the reference can't be retargeted to another type.", qualifier.GetLocation(), null);
        }

        return null;
    }

    /// <summary>True if a call around <paramref name="name"/> receives the text of an argument, which could contain the name.</summary>
    bool IsInArgumentExpressionCapture(SemanticModel model, SimpleNameSyntax name)
        => name.Ancestors()
            .TakeWhile(ancestor => ancestor is not MemberDeclarationSyntax)

            // The reference's own call passes the same argument text before and after.
            .Where(ancestor => ancestor != InvocationOf(name))
            .Select(ancestor => model.GetOperation(ancestor, this._cancellationToken))
            .Any(operation => operation?.ChildOperations.OfType<IArgumentOperation>().Any(argument => argument is { ArgumentKind: ArgumentKind.DefaultValue, Parameter: { } parameter }
                && HasAttribute(parameter, "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute")) == true);

    static bool HasAttribute(ISymbol symbol, string attributeName) => symbol.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == attributeName);

    static SyntaxNode? QualifierOf(SimpleNameSyntax name) => name.Parent switch
    {
        MemberAccessExpressionSyntax memberAccess when memberAccess.Name == name => memberAccess.Expression,
        QualifiedNameSyntax qualified when qualified.Right == name => qualified.Left,
        NameMemberCrefSyntax { Parent: QualifiedCrefSyntax qualifiedCref } => qualifiedCref.Container,
        _ => null,
    };

    RefusalReason? PlanReference(DocumentId documentId, SemanticModel model, SimpleNameSyntax name, ReferenceKind kind)
    {
        var bound = model.GetSymbolInfo(name, this._cancellationToken).Symbol as IMethodSymbol;
        var keepName = new NamePiece(EscapedKeepName(), new BindsToOriginal(ExpectedKeep(bound)));
        var isReduced = bound?.ReducedFrom is not null;
        if (IsSameContainingType || isReduced)
        {
            Replace(documentId, name.Identifier.Span, keepName);
        }
        else if (QualifierOf(name) is { } qualifier)
        {
            Replace(documentId, qualifier.Span, KeepType(model, qualifier.SpanStart));
            Replace(documentId, name.Identifier.Span, keepName);
        }
        else
        {
            Replace(documentId, name.Identifier.Span, KeepType(model, name.SpanStart), new LiteralPiece("."), keepName);
        }

        if (isReduced && !IsSameContainingType)
        {
            NeedNamespaceOfKeep(documentId, model, name.SpanStart);
        }

        if (kind != ReferenceKind.Cref)
        {
            var enclosing = model.GetEnclosingSymbol(name.SpanStart, this._cancellationToken);
            this._retargetedFrom.Add(enclosing as INamedTypeSymbol ?? enclosing?.ContainingType);
        }

        return InvocationOf(name) is { } invocation ? PlanNamedArguments(documentId, model, invocation) : null;
    }

    /// <summary>A named argument names a parameter of the duplicate, so it is rewritten to name the kept method's parameter in the same position.</summary>
    RefusalReason? PlanNamedArguments(DocumentId documentId, SemanticModel model, InvocationExpressionSyntax invocation)
    {
        foreach (var argumentName in invocation.ArgumentList.Arguments.Select(argument => argument.NameColon?.Name).OfType<IdentifierNameSyntax>())
        {
            if (model.GetSymbolInfo(argumentName, this._cancellationToken).Symbol is not IParameterSymbol parameter
                || !SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(parameter.ContainingSymbol), Duplicate))
            {
                continue;
            }

            var keepParameter = Keep.Parameters[parameter.Ordinal];
            if (this._checkPreconditions && keepParameter.Name != parameter.Name)
            {
                return Refuse(RefusalCodes.ParameterNameDiffers, $"The argument is named `{parameter.Name}`, and the kept method's parameter in that position is `{keepParameter.Name}`.", argumentName.GetLocation(), $"Rename the parameter `{keepParameter.Name}` to `{parameter.Name}`, or the other way around, first.");
            }

            Replace(documentId, argumentName.Identifier.Span, new NamePiece(argumentName.Identifier.Text, new BindsToOriginal(keepParameter)));
        }

        return null;
    }

    /// <summary>The kept method as the reference will bind to it, with the same type arguments and in reduced form for an extension method call.</summary>
    IMethodSymbol ExpectedKeep(IMethodSymbol? bound)
    {
        if (bound is null)
        {
            return Keep;
        }

        var keep = Keep;
        if (bound.ReducedFrom is not null && bound.ReceiverType is { } receiver)
        {
            keep = Keep.ReduceExtensionMethod(receiver) ?? Keep;
        }

        return keep.IsGenericMethod && bound.IsGenericMethod && keep.TypeParameters.Length == bound.TypeArguments.Length
            ? keep.Construct([.. bound.TypeArguments])
            : keep;
    }

    string EscapedKeepName() => SyntaxFacts.GetKeywordKind(Keep.Name) == SyntaxKind.None ? Keep.Name : "@" + Keep.Name;

    TypePiece KeepType(SemanticModel model, int position) => new(Keep.ContainingType.ToMinimalDisplayString(model, position), Keep.ContainingType);

    void Replace(DocumentId documentId, TextSpan span, params SourcePiece[] pieces)
    {
        this._edits.Add(SourceEdit.Replace(documentId, span, pieces));
        this._removedNames.Add((documentId, span));
    }

    /// <summary>An extension method call finds the kept method only where its namespace is imported.</summary>
    void NeedNamespaceOfKeep(DocumentId documentId, SemanticModel model, int position)
    {
        var needed = Keep.ContainingType.ContainingNamespace;
        if (needed.IsGlobalNamespace || IsInScope(model, position, needed))
        {
            return;
        }

        if (!this._neededImports.TryGetValue(documentId, out var namespaces))
        {
            namespaces = [];
            this._neededImports[documentId] = namespaces;
        }

        if (!namespaces.Contains(needed, SymbolEqualityComparer.Default))
        {
            namespaces.Add(needed);
        }
    }

    bool IsInScope(SemanticModel model, int position, INamespaceSymbol needed)
    {
        var isImported = model.GetImportScopes(position, this._cancellationToken)
            .SelectMany(scope => scope.Imports)
            .Any(import => SymbolEqualityComparer.Default.Equals(import.NamespaceOrType, needed));
        for (var enclosing = model.GetEnclosingSymbol(position, this._cancellationToken)?.ContainingNamespace; enclosing is not null && !isImported; enclosing = enclosing.ContainingNamespace)
        {
            isImported = SymbolEqualityComparer.Default.Equals(enclosing, needed);
        }

        return isImported;
    }

    async Task<RefusalReason?> PlanImportsAsync()
    {
        foreach (var (documentId, namespaces) in this._neededImports)
        {
            var root = (CompilationUnitSyntax)(await this._solution.GetDocument(documentId)!.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false))!;
            if (this._checkPreconditions && ImportsForMovedDeclaration.HasConditionalUsings(root))
            {
                return Refuse(RefusalCodes.PreprocessorRegion, "A file needs a `using` for the kept method, and its `using`s are conditionally compiled.", root.GetLocation(), null);
            }

            this._edits.Add(ImportsForMovedDeclaration.AddUsings(documentId, root, [.. namespaces.OrderBy(needed => needed.ToDisplayString(), StringComparer.Ordinal)]));
        }

        return null;
    }

    /// <summary>
    /// Deleting the duplicate, and adding a `using`, move the code after them to other lines,
    /// which changes what a call there passes to a `[CallerLineNumber]` parameter it leaves out.
    /// </summary>
    async Task<RefusalReason?> FindShiftedCallerLineNumberAsync()
    {
        var shifted = this._neededImports.Keys.Select(documentId => (Document: documentId, From: 0)).Append((Document: this._duplicateDocument, From: this._duplicate.Declaration.FullSpan.End));
        foreach (var (documentId, from) in shifted)
        {
            var document = this._solution.GetDocument(documentId)!;
            var root = (await document.GetSyntaxRootAsync(this._cancellationToken).ConfigureAwait(false))!;
            var model = (await document.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            var call = root.DescendantNodes()
                .Select(node => model.GetOperation(node, this._cancellationToken))
                .Where(operation => operation is { Parent: null })
                .SelectMany(operation => operation!.DescendantsAndSelf().OfType<IArgumentOperation>())
                .FirstOrDefault(argument => argument is { ArgumentKind: ArgumentKind.DefaultValue, Parameter: { } parameter }
                    && argument.Syntax.SpanStart >= from
                    && HasAttribute(parameter, "System.Runtime.CompilerServices.CallerLineNumberAttribute"));
            if (call is not null)
            {
                return Refuse(RefusalCodes.MethodIdentityObservable, "This call passes its line number (`[CallerLineNumber]`), and the change moves it to another line.", call.Syntax.GetLocation(), null);
            }
        }

        return null;
    }

    /// <summary>Deletes the duplicate with its leading trivia, and the blank line after it when it was the first member.</summary>
    void PlanDeletion()
    {
        var declaration = this._duplicate.Declaration;
        var span = declaration.FullSpan;
        var next = declaration.GetLastToken().GetNextToken();
        if (declaration.GetFirstToken().GetPreviousToken().IsKind(SyntaxKind.OpenBraceToken) && next.LeadingTrivia is [var first, ..] && first.IsKind(SyntaxKind.EndOfLineTrivia))
        {
            span = TextSpan.FromBounds(span.Start, first.FullSpan.End);
        }

        this._edits.Add(SourceEdit.Delete(this._duplicateDocument, span));
        this._removedNames.Add((this._duplicateDocument, span));
    }

    async Task<RefusalReason?> PlanWideningAsync()
    {
        var (widening, refusal) = await AccessibilityWidening.PlanForNewReferencesAsync(this._solution, Keep, this._retargetedFrom, this._checkPreconditions, this._cancellationToken).ConfigureAwait(false);
        this._edits.InsertRange(0, widening.Edits);
        this._warnings.AddRange(widening.Warnings);
        return refusal;
    }

    void WarnIfVisibleOutsideWorkspace()
    {
        if (IsVisibleOutsideAssembly(Duplicate))
        {
            this._warnings.Add(new Warning(WarningCodes.VisibleOutsideWorkspace, $"`{Duplicate.Name}` can be used from outside the workspace, where its references are not updated.", Ranges.FromLocation(Duplicate.Locations[0])));
        }
    }

    static bool IsVisibleOutsideAssembly(ISymbol symbol)
    {
        var hasFriends = symbol.ContainingAssembly.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.InternalsVisibleToAttribute");
        for (var current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingType)
        {
            var isVisible = current.DeclaredAccessibility switch
            {
                Accessibility.Public => true,
                Accessibility.Protected or Accessibility.ProtectedOrInternal => current.ContainingType is not { IsSealed: true },
                Accessibility.Internal or Accessibility.ProtectedAndInternal => hasFriends,
                _ => false,
            };
            if (!isVisible)
            {
                return false;
            }
        }

        return true;
    }

    static RefusalReason Refuse(string code, string message, Location? location, string? suggestion)
        => new(code, message, location is null ? null : Ranges.FromLocation(location), suggestion);
}
