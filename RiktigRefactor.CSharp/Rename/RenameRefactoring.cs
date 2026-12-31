using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Rename;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.CompiledCode;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

public static class RenameRefactoring
{
    /// <summary>Compiler errors that mean the new name collides with an existing declaration.</summary>
    static readonly HashSet<string> DeclarationConflictErrors = ["CS0100", "CS0101", "CS0102", "CS0111", "CS0128", "CS0136"];

    const string AllowDynamicBinding = "allowDynamicBindingAccess";
    const string AllowReflection = "allowReflectionAccess";

    const string SuggestionForNameTexts = "Only if none of these strings is data that must stay the same, let them change (`--allow-name-text-changes`).";

    /// <param name="allowDynamicAccess">Allows what <paramref name="allowDynamicBindingAccess"/> and <paramref name="allowReflectionAccess"/> allow.</param>
    /// <param name="allowDynamicBindingAccess">Allows a <c>dynamic</c> operation that uses the old or the new name.</param>
    /// <param name="allowReflectionAccess">Allows a call of the reflection API that is given the old or the new name.</param>
    public static async Task<RefactoringResult> RenameAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string newName,
        bool allowDynamicAccess = false,
        bool allowNameTextChanges = false,
        bool allowDynamicBindingAccess = false,
        bool allowReflectionAccess = false,
        CancellationToken cancellationToken = default)
        => await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false)
            ?? await RenameInCompilingCodeAsync(solution, documentId, position, newName, new AllowedLookups(allowDynamicAccess || allowDynamicBindingAccess, allowDynamicAccess || allowReflectionAccess), allowNameTextChanges, cancellationToken).ConfigureAwait(false);

    static async Task<RefactoringResult> RenameInCompilingCodeAsync(Solution solution, DocumentId documentId, int position, string newName, AllowedLookups allowed, bool allowNameTextChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var symbol = await FindRenameableSymbolAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol.Refusal is { } refusal)
        {
            return RefactoringResult.Refuse(refusal);
        }

        var target = symbol.Symbol!;
        var oldName = DeclaredName(target);
        var unescapedNewName = newName.StartsWith('@') ? newName[1..] : newName;
        if (FindProblemWithName(newName, unescapedNewName) is { } nameProblem)
        {
            return RefactoringResult.Refuse(nameProblem);
        }

        if (unescapedNewName == oldName)
        {
            return new RefactoringResult(RefactoringStatus.Success, [], [], []) { NewSolution = solution };
        }

        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var unmetPrecondition = RenamePreconditions.FindQueryVariableInObject(compilation!, target, cancellationToken)
            ?? await FindUnmetPreconditionAsync(solution, target, oldName, unescapedNewName, cancellationToken).ConfigureAwait(false);
        if (unmetPrecondition is not null)
        {
            return RefactoringResult.Refuse(unmetPrecondition);
        }

        var dynamicAccesses = await FindDynamicAccessesAsync(solution, target, oldName, unescapedNewName, cancellationToken).ConfigureAwait(false);
        if (dynamicAccesses.FirstOrDefault(access => !allowed.Includes(access)) is { } notAllowed)
        {
            return RefuseDynamicAccess(notAllowed);
        }

        var (originalSolution, originalTarget) = (solution, target);
        if (await InferredAnonymousMemberNames.MakeExplicitAsync(solution, target, cancellationToken).ConfigureAwait(false) is not { } withExplicitNames)
        {
            return RefactoringResult.Refuse(
                RefusalCodes.InternalVerificationFailed,
                "Naming inferred anonymous type members explicitly changed the anonymous types.");
        }

        (solution, target) = withExplicitNames;
        if (await ImplicitDllImportEntryPoints.MakeExplicitAsync(solution, target, cancellationToken).ConfigureAwait(false) is not { } withExplicitEntryPoint)
        {
            return RefactoringResult.Refuse(
                RefusalCodes.InternalVerificationFailed,
                "Writing the DllImport entry point explicitly changed the entry point.");
        }

        (solution, target) = withExplicitEntryPoint;
        var errorsBefore = await ErrorCountsAsync(solution, cancellationToken).ConfigureAwait(false);
        var options = new SymbolRenameOptions(RenameOverloads: false, RenameInStrings: false, RenameInComments: false, RenameFile: false);
        var newSolution = await Renamer.RenameSymbolAsync(solution, target, options, unescapedNewName, cancellationToken).ConfigureAwait(false);
        newSolution = await CapturedStaticMemberReferences.QualifyAsync(solution, newSolution, target, newName, cancellationToken).ConfigureAwait(false);
        newSolution = await ParsedAgainAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);

        var errorsAfter = await ErrorCountsAsync(newSolution, cancellationToken).ConfigureAwait(false);
        var newErrors = errorsAfter.Where(pair => pair.Value > errorsBefore.GetValueOrDefault(pair.Key)).Select(pair => pair.Key).ToList();
        var implicitUse = await RenamePreconditions.FindPatternBasedUseAsync(solution, target, oldName, unescapedNewName, cancellationToken).ConfigureAwait(false);
        if (newErrors.Count > 0 && implicitUse is not null)
        {
            return RefactoringResult.Refuse(implicitUse);
        }

        if (newErrors.Count > 0)
        {
            return RefuseNewCompileErrors(newErrors, oldName, unescapedNewName);
        }

        var generatedOutputChange = await GeneratedSources.FindChangeAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (generatedOutputChange is not null)
        {
            return RefactoringResult.Refuse(generatedOutputChange);
        }

        var nameChange = await FindNameChangeAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (nameChange is not null)
        {
            return RefactoringResult.Refuse(nameChange);
        }

        var renamedSymbols = await FindRenamedSymbolsAsync(solution, target, unescapedNewName, cancellationToken).ConfigureAwait(false);
        var bindingChange = await BindingVerifier.FindFirstBindingChangeAsync(solution, newSolution, renamedSymbols, cancellationToken).ConfigureAwait(false)
            ?? await FindUnnamedChangeAsync(solution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await AttributePropertiesSetByName.FindHiddenAsync(newSolution, unescapedNewName, cancellationToken).ConfigureAwait(false);
        if (bindingChange is not null)
        {
            return RefactoringResult.Refuse((implicitUse ?? bindingChange) with { Suggestion = "Choose a different name." });
        }

        var otherRefusal = await LinkedFiles.FindDivergingAsync(newSolution, cancellationToken).ConfigureAwait(false)
            ?? await GeneratedFiles.FindEditedAsync(solution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        if (otherRefusal is not null)
        {
            return RefactoringResult.Refuse(otherRefusal);
        }

        var nameTexts = await FindNameTextsThatMayBeDataAsync(originalSolution, newSolution, originalTarget, unescapedNewName, cancellationToken).ConfigureAwait(false);
        var edits = await Edits.ComputeAsync(originalSolution, newSolution, cancellationToken).ConfigureAwait(false);
        var warnings = await StringsMatchingName.FindAsync(solution, oldName, $"A string equals the old name `{oldName}`. If it's used for reflection or serialization, it wasn't updated.", cancellationToken).ConfigureAwait(false);
        var result = new RefactoringResult(RefactoringStatus.Success, edits, warnings, []) { NewSolution = newSolution }
            .WithWarnings(dynamicAccesses)
            .WithWarnings(renamedSymbols.Keys.SelectMany(symbol => FrameworkUse.FindWarnings(symbol, newName: unescapedNewName)))
            .WithWarnings(OutsideVisibility.FindWarnings(renamedSymbols.Keys, "where its uses keep the old name, and would no longer find it"));
        return Apply(result, nameTexts, allowNameTextChanges);
    }

    static RefactoringResult RefuseDynamicAccess(Warning notAllowed)
    {
        var option = notAllowed.AllowedBy == AllowReflection ? "--allow-reflection-access" : "--allow-dynamic-binding-access";
        return RefactoringResult.Refuse(RefusalCodes.DynamicAccessPossible, notAllowed.Message, notAllowed.Location, $"Allow the program's behavior to change there (`{option}`, or `--allow-dynamic-access` for every kind of use by name).");
    }

    static RefactoringResult RefuseNewCompileErrors(List<(string File, string Id)> newErrors, string oldName, string unescapedNewName)
    {
        var isDeclarationConflict = newErrors.Any(error => DeclarationConflictErrors.Contains(error.Id));
        return RefactoringResult.Refuse(
            isDeclarationConflict ? RefusalCodes.ConflictingDeclaration : RefusalCodes.WouldIntroduceErrors,
            $"Renaming `{oldName}` to `{unescapedNewName}` would introduce compile errors ({string.Join(", ", newErrors.Select(error => error.Id).Distinct())}) in {string.Join(", ", newErrors.Select(error => error.File).Distinct())}.",
            suggestion: "Choose a different name.");
    }

    /// <summary>Refuses or warns at each of <paramref name="nameTexts"/>.</summary>
    static RefactoringResult Apply(RefactoringResult result, IReadOnlyList<NameTextChange> nameTexts, bool allowNameTextChanges)
        => nameTexts.Count == 0 || allowNameTextChanges
            ? result.WithWarnings(nameTexts.Select(change => new Warning(WarningCodes.NameTextChanged, change.Message, change.Location)))
            : RefactoringResult.Refuse(nameTexts.Select(change => new RefusalReason(RefusalCodes.NameMayBeData, change.Message, change.Location, SuggestionForNameTexts)));

    static RefusalReason? FindProblemWithName(string newName, string unescapedNewName)
    {
        var isReservedKeyword = SyntaxFacts.GetKeywordKind(unescapedNewName) != SyntaxKind.None;
        var hasIgnoredCharacter = unescapedNewName.Any(character => char.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.Format);
        return !SyntaxFacts.IsValidIdentifier(unescapedNewName) || hasIgnoredCharacter || (isReservedKeyword && !newName.StartsWith('@'))
            ? new RefusalReason(
                RefusalCodes.InvalidIdentifier,
                $"`{newName}` is not a valid C# identifier.",
                null,
                isReservedKeyword ? $"Write `@{newName}` to use a keyword as an identifier." : null)
            : null;
    }

    /// <summary>Finds a name that the program or the runtime uses as a value, and that would change.</summary>
    static async Task<RefusalReason?> FindNameChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
        => await AttributeStrings.FindChangeAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await AnonymousMemberNames.FindChangeAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await ResourceNames.FindChangeAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false)
            ?? await NativeEntryPoints.FindChangeAsync(oldSolution, newSolution, cancellationToken).ConfigureAwait(false);

    /// <summary>The strings that the compiler makes of names, that the rename changes, and that are not known to be something else than data.</summary>
    static async Task<IReadOnlyList<NameTextChange>> FindNameTextsThatMayBeDataAsync(Solution oldSolution, Solution newSolution, ISymbol target, string newName, CancellationToken cancellationToken)
    {
        var renamed = (await FindRenamedSymbolsAsync(oldSolution, target, newName, cancellationToken).ConfigureAwait(false)).Keys;
        var consumers = new NameTextConsumers(new RenamedMemberLookups(oldSolution, renamed, newName));
        var mayBeData = new List<NameTextChange>();
        foreach (var change in await NameTextChanges.FindAsync(oldSolution, newSolution, renamed, cancellationToken).ConfigureAwait(false))
        {
            if (!await consumers.IsKnownNotToBeDataAsync(change, cancellationToken).ConfigureAwait(false))
            {
                mayBeData.Add(change);
            }
        }

        return mayBeData;
    }

    static async Task<RefusalReason?> FindUnmetPreconditionAsync(Solution solution, ISymbol target, string oldName, string newName, CancellationToken cancellationToken)
        => ConditionalSourceFiles.FindProblem(solution)
            ?? await InterceptorLocations.FindAsync(solution, cancellationToken).ConfigureAwait(false)
            ?? RenamePreconditions.FindExternalHierarchy(solution, target)
            ?? RenamePreconditions.FindRecognizedName(target, newName)
            ?? RenamePreconditions.FindAccessorNamed(target, newName)
            ?? ResourceNames.FindNamedAfter(solution, target)
            ?? await UnsafeAccessors.FindAsync(solution, oldName, newName, cancellationToken).ConfigureAwait(false)
            ?? await NamesWithoutMeaning.FindAsync(solution, [oldName, newName], cancellationToken).ConfigureAwait(false)
            ?? await FindPreprocessorConflictAsync(solution, target, oldName, newName, cancellationToken).ConfigureAwait(false)
            ?? await RenamePreconditions.FindImplicitUseInDisabledCodeAsync(solution, target, oldName, newName, cancellationToken).ConfigureAwait(false)
            ?? await RenamePreconditions.FindUseThatComparingCodeMissesAsync(solution, target, oldName, newName, cancellationToken).ConfigureAwait(false)
            ?? await RenamePreconditions.FindGeneratedCodeUseAsync(solution, oldName, newName, cancellationToken).ConfigureAwait(false);

    /// <summary>The code that uses the old or the new name by its spelling when it runs: `dynamic` operations, and, for what reflection can find, calls that are given the name.</summary>
    static async Task<IReadOnlyList<Warning>> FindDynamicAccessesAsync(Solution solution, ISymbol target, string oldName, string newName, CancellationToken cancellationToken)
    {
        var bound = (await DynamicAccess.FindAllAsync(solution, [oldName, newName], cancellationToken).ConfigureAwait(false)).Select(use => use with { AllowedBy = AllowDynamicBinding }).ToList();
        var canBeReflected = target is (INamespaceOrTypeSymbol and not ITypeParameterSymbol) or IFieldSymbol or IPropertySymbol or IEventSymbol or IMethodSymbol { MethodKind: not MethodKind.LocalFunction };
        if (target is IParameterSymbol { ContainingSymbol: not IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction } })
        {
            var ofParameter = await ReflectionLookups.FindAllOfParameterAsync(solution, oldName, cancellationToken).ConfigureAwait(false);
            var ofNewParameter = await ReflectionLookups.FindAllOfParameterAsync(solution, newName, cancellationToken).ConfigureAwait(false);
            return [.. bound, .. ofParameter.Concat(ofNewParameter).Select(lookup => lookup with { AllowedBy = AllowReflection })];
        }

        if (!canBeReflected)
        {
            return bound;
        }

        var ofOldName = await ReflectionLookups.FindAllAsync(solution, oldName, target.ContainingType, target, cancellationToken).ConfigureAwait(false);
        var ofNewName = await ReflectionLookups.FindAllAsync(solution, newName, target.ContainingType, null, cancellationToken).ConfigureAwait(false);
        var ofFullName = target is INamespaceOrTypeSymbol space ? await FullNamesInTexts.FindTypeAsync(solution, space, newName, cancellationToken).ConfigureAwait(false) : [];
        var ofMember = target is INamespaceSymbol or INamedTypeSymbol { ContainingType: null }
            ? []
            : await FullNamesInTexts.FindMemberAsync(solution, [.. (await FindRenamedSymbolsAsync(solution, target, newName, cancellationToken).ConfigureAwait(false)).Keys.Select(symbol => symbol.ContainingType).OfType<INamedTypeSymbol>()], [oldName, newName], target, cancellationToken).ConfigureAwait(false);
        var ofNameAlone = await NamesAsTexts.FindAsync(solution, [oldName, newName], target, cancellationToken).ConfigureAwait(false);
        var lookups = ofOldName.Concat(ofNewName).ToList();
        var texts = ofFullName.Concat(ofMember).Concat(ofNameAlone).DistinctBy(text => text.Location).Where(text => !lookups.Any(lookup => lookup.Location!.Contains(text.Location!)));
        return [.. bound, .. lookups.Concat(texts).Concat(NamesMadeFromOtherNames.Find(target, oldName, newName)).Select(lookup => lookup with { AllowedBy = AllowReflection })];
    }

    /// <summary>
    /// Roslyn changes the syntax tree, and the same text can be parsed as another tree: `field`, `not` or `_` is a name in one and a keyword in the other.
    /// Everything after this checks what the compiler will read from the files.
    /// </summary>
    static async Task<Solution> ParsedAgainAsync(Solution solution, Solution newSolution, CancellationToken cancellationToken)
    {
        var parsed = newSolution;
        foreach (var documentId in newSolution.GetChanges(solution).GetProjectChanges().SelectMany(changes => changes.GetChangedDocuments()))
        {
            var text = await newSolution.GetDocument(documentId)!.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var withoutTree = SourceText.From(text.ToString(), text.Encoding, text.ChecksumAlgorithm);
            parsed = parsed.WithDocumentText(documentId, withoutTree, PreservationMode.PreserveIdentity);
        }

        return parsed;
    }

    static async Task<RefusalReason?> FindUnnamedChangeAsync(Solution solution, Solution newSolution, CancellationToken cancellationToken)
    {
        var map = await DocumentChangeMap.MapAllAsync(solution, newSolution, cancellationToken).ConfigureAwait(false);
        return await DispatchVerifier.FindChangeAsync(solution, newSolution, map, cancellationToken).ConfigureAwait(false)
            ?? await OperationVerifier.FindChangeAsync(solution, newSolution, map, compareStrings: false, cancellationToken).ConfigureAwait(false)
            ?? await CompiledCodeVerifier.FindChangeAsync(solution, newSolution, map, cancellationToken).ConfigureAwait(false);
    }

    static string DeclaredName(ISymbol symbol) => symbol switch
    {
        IMethodSymbol { ExplicitInterfaceImplementations: [var implemented, ..] } => implemented.Name,
        IPropertySymbol { ExplicitInterfaceImplementations: [var implemented, ..] } => implemented.Name,
        IEventSymbol { ExplicitInterfaceImplementations: [var implemented, ..] } => implemented.Name,
        _ => symbol.Name,
    };

    /// <summary>The target and the symbols that must be renamed with it (overrides, implementations, and the like), which share its name and are declared in source.</summary>
    static async Task<Dictionary<ISymbol, string>> FindRenamedSymbolsAsync(
        Solution solution,
        ISymbol target,
        string newName,
        CancellationToken cancellationToken)
    {
        var renamed = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default) { [target] = newName };
        foreach (var referenced in await SymbolFinder.FindReferencesAsync(target, solution, cancellationToken).ConfigureAwait(false))
        {
            var isCascade = DeclaredName(referenced.Definition) == DeclaredName(target) && referenced.Definition.Locations.Any(location => location.IsInSource);
            if (isCascade)
            {
                renamed[referenced.Definition] = newName;
            }
        }

        return renamed;
    }

    static async Task<(ISymbol? Symbol, RefusalReason? Refusal)> FindRenameableSymbolAsync(
        Document document,
        int position,
        CancellationToken cancellationToken)
    {
        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol is null)
        {
            return (null, new RefusalReason(RefusalCodes.NoSymbol, "There is no renameable symbol at the cursor.", null, "Put the cursor on a name."));
        }

        symbol = SymbolIdentity.Normalize(symbol);
        if (symbol is IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor } method)
        {
            symbol = method.ContainingType;
        }

        if (!IsSupported(symbol))
        {
            return (null, new RefusalReason(RefusalCodes.NotRenameable, $"`{symbol.ToDisplayString()}` can't be renamed.", null, null));
        }

        if (symbol.Locations.Any(location => location.IsInSource && document.Project.Solution.GetDocumentId(location.SourceTree) is null))
        {
            return (null, new RefusalReason(RefusalCodes.GeneratedCode, $"`{symbol.ToDisplayString()}` is declared in source-generated code, which can't be edited.", null, null));
        }

        if (symbol.Locations.Any(location => !location.IsInSource))
        {
            return (null, new RefusalReason(
                RefusalCodes.NotRenameable,
                $"`{symbol.ToDisplayString()}` is declared outside this workspace.",
                null,
                null));
        }

        return (symbol, null);
    }

    /// <summary>The kinds of declaration whose every use the compiler can find by its name. A tuple element is not one, because tuple types with different element names convert to each other.</summary>
    static bool IsSupported(ISymbol symbol)
    {
        var hasSupportedKind = symbol switch
        {
            IMethodSymbol method => method.MethodKind is MethodKind.Ordinary or MethodKind.LocalFunction or MethodKind.ExplicitInterfaceImplementation,
            IPropertySymbol property => !property.IsIndexer,
            IFieldSymbol field => field.ContainingType is not { IsTupleType: true },
            INamedTypeSymbol type => type.TypeKind is TypeKind.Class or TypeKind.Struct or TypeKind.Interface or TypeKind.Enum or TypeKind.Delegate,
            INamespaceSymbol namespaceSymbol => !namespaceSymbol.IsGlobalNamespace,
            IAliasSymbol alias => alias.Name != "global",
            ILocalSymbol or IParameterSymbol or IEventSymbol or ITypeParameterSymbol or IRangeVariableSymbol or ILabelSymbol => true,
            _ => false,
        };
        return hasSupportedKind && !symbol.IsImplicitlyDeclared;
    }

    static async Task<RefusalReason?> FindPreprocessorConflictAsync(
        Solution solution,
        ISymbol target,
        string oldName,
        string newName,
        CancellationToken cancellationToken)
    {
        if (await PlacesOfUses.FindOnlyMemberAsync(solution, target, cancellationToken).ConfigureAwait(false) is { } member && OtherConfigurations.MayEndElsewhere(member, cancellationToken))
        {
            return new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                "Conditional compilation can end the member that declares the name elsewhere, so in another configuration a use of the name may belong to another member.",
                Ranges.FromSpan(member.SyntaxTree, member.Span),
                null);
        }

        // An attribute can be used without the suffix of its name.
        var names = new[] { oldName, newName }.SelectMany(name => new[] { name, name.EndsWith("Attribute", StringComparison.Ordinal) ? name[..^"Attribute".Length] : name }).Where(name => name.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        foreach (var place in await PlacesOfUses.FindAsync(solution, target, cancellationToken).ConfigureAwait(false))
        {
            var disabled = place.DescendantTrivia(descendIntoTrivia: true)
                .FirstOrDefault(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia) && names.Any(name => IdentifierText.Mentions(trivia.ToString(), name)));
            if (disabled is var trivia && trivia != default)
            {
                return new RefusalReason(
                    RefusalCodes.PreprocessorRegion,
                    "A conditionally-compiled region mentions the old or new name, so the rename can't be verified in every configuration.",
                    Ranges.FromSpan(trivia.SyntaxTree!, trivia.Span),
                    null);
            }
        }

        return null;
    }

    static async Task<Dictionary<(string File, string Id), int>> ErrorCountsAsync(Solution solution, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<(string File, string Id), int>();
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            if (compilation is null)
            {
                continue;
            }

            foreach (var error in CompileErrors.In(compilation, cancellationToken))
            {
                var key = (error.Location.SourceTree?.FilePath ?? project.Name, error.Id);
                counts[key] = counts.GetValueOrDefault(key) + 1;
            }
        }

        return counts;
    }

    /// <summary>The kinds of use by name that the caller allows.</summary>
    record AllowedLookups(bool DynamicBinding, bool Reflection)
    {
        public bool Includes(Warning access) => access.AllowedBy == AllowReflection ? Reflection : DynamicBinding;
    }
}
