using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>
/// Decides whether two methods are identical after binding: the same syntax apart from trivia, the methods' own names, and consistently renamed parameters, type parameters and locals,
/// with every name, and every symbol the compiler picks without a name (operators, conversions, pattern-based calls), bound to the same symbol.
/// </summary>
public class MethodEquivalence
{
    readonly MethodSide _duplicate;
    readonly MethodSide _keep;
    readonly CancellationToken _cancellationToken;
    readonly Dictionary<ISymbol, ISymbol> _duplicateToKeep = [with(SymbolEqualityComparer.Default)];
    readonly Dictionary<ISymbol, ISymbol> _keepToDuplicate = [with(SymbolEqualityComparer.Default)];
    readonly List<(SyntaxToken Duplicate, SyntaxToken Keep)> _identifiers = [];
    readonly List<(SyntaxNode Duplicate, SyntaxNode Keep)> _nodes = [];

    MethodEquivalence(MethodSide duplicate, MethodSide keep, CancellationToken cancellationToken)
    {
        this._duplicate = duplicate;
        this._keep = keep;
        this._cancellationToken = cancellationToken;
    }

    /// <returns>The first difference found, or null when the methods are identical after binding.</returns>
    public static RefusalReason? FindDifference(MethodSide duplicate, MethodSide keep, CancellationToken cancellationToken)
    {
        var equivalence = new MethodEquivalence(duplicate, keep, cancellationToken);
        return equivalence.FindNullableContextDifference()
            ?? equivalence.FindSyntaxDifference()
            ?? equivalence.FindNameDifference()
            ?? equivalence.FindParameterNamedInAttribute()
            ?? equivalence.FindImplicitSymbolDifference()
            ?? equivalence.FindOperationDifference()
            ?? equivalence.FindContextDependentConstruct();
    }

    /// <summary>Callers get nullable warnings from the method's annotations, so a caller could get a warning, an error with warnings as errors, from the kept method only.</summary>
    RefusalReason? FindNullableContextDifference()
    {
        var duplicate = this._duplicate.Model.GetNullableContext(this._duplicate.Declaration.SpanStart) & NullableContext.Enabled;
        var keep = this._keep.Model.GetNullableContext(this._keep.Declaration.SpanStart) & NullableContext.Enabled;
        return duplicate == keep ? null : Differ(this._duplicate.Declaration.Identifier, "The methods are in different nullable contexts (`#nullable`), so callers would get different warnings.");
    }

    /// <summary>
    /// An attribute can name a parameter in a string, as `[CallerArgumentExpression("a")]` does.
    /// The same string names the parameter in a different position when the parameters are named differently.
    /// </summary>
    RefusalReason? FindParameterNamedInAttribute()
    {
        var duplicateNames = this._duplicate.Method.Parameters.Select(parameter => parameter.Name).ToList();
        var keepNames = this._keep.Method.Parameters.Select(parameter => parameter.Name).ToList();
        if (duplicateNames.SequenceEqual(keepNames))
        {
            return null;
        }

        var parameterNames = duplicateNames.Concat(keepNames).ToHashSet(StringComparer.Ordinal);
        var declaration = this._duplicate.Declaration;
        var namingString = declaration.AttributeLists
            .Concat(declaration.ParameterList.Parameters.SelectMany(parameter => parameter.AttributeLists))
            .Concat(declaration.TypeParameterList?.Parameters.SelectMany(parameter => parameter.AttributeLists) ?? [])
            .SelectMany(list => list.DescendantNodes().OfType<AttributeArgumentSyntax>())
            .FirstOrDefault(argument => this._duplicate.Model.GetConstantValue(argument.Expression, this._cancellationToken) is { HasValue: true, Value: string text } && parameterNames.Contains(text));
        return namingString is null ? null : Differ(namingString, "An attribute names a parameter in a string, and the parameters are named differently.");
    }

    RefusalReason? FindSyntaxDifference()
    {
        var duplicate = this._duplicate.Declaration;
        var keep = this._keep.Declaration;
        if (!BehaviorModifiers(duplicate).SequenceEqual(BehaviorModifiers(keep)))
        {
            return Differ(duplicate.Identifier, "The methods have different modifiers.");
        }

        if (duplicate.AttributeLists.Count != keep.AttributeLists.Count || duplicate.ConstraintClauses.Count != keep.ConstraintClauses.Count)
        {
            return Differ(duplicate.Identifier, "The methods have different attributes or constraints.");
        }

        var parts = new List<(SyntaxNode? Duplicate, SyntaxNode? Keep)>
        {
            (duplicate.ReturnType, keep.ReturnType),
            (duplicate.TypeParameterList, keep.TypeParameterList),
            (duplicate.ParameterList, keep.ParameterList),
            (duplicate.Body, keep.Body),
            (duplicate.ExpressionBody, keep.ExpressionBody),
        };
        parts.AddRange(duplicate.AttributeLists.Zip(keep.AttributeLists, (first, second) => ((SyntaxNode?)first, (SyntaxNode?)second)));
        parts.AddRange(duplicate.ConstraintClauses.Zip(keep.ConstraintClauses, (first, second) => ((SyntaxNode?)first, (SyntaxNode?)second)));
        foreach (var (duplicatePart, keepPart) in parts)
        {
            if (CompareSyntax(duplicatePart, keepPart) is { } difference)
            {
                return difference;
            }
        }

        return null;
    }

    static IEnumerable<SyntaxKind> BehaviorModifiers(MethodDeclarationSyntax declaration)
        => declaration.Modifiers.Select(modifier => modifier.Kind()).Where(kind => !SyntaxFacts.IsAccessibilityModifier(kind)).Order();

    RefusalReason? CompareSyntax(SyntaxNode? duplicate, SyntaxNode? keep)
    {
        if (duplicate is null || keep is null)
        {
            return duplicate is null && keep is null ? null : Differ(duplicate ?? this._duplicate.Declaration, "The methods have a different form.");
        }

        var duplicateChildren = duplicate.ChildNodesAndTokens();
        var keepChildren = keep.ChildNodesAndTokens();
        if (duplicate.RawKind != keep.RawKind || duplicateChildren.Count != keepChildren.Count)
        {
            return Differ(duplicate, "The methods' code has a different form here.");
        }

        this._nodes.Add((duplicate, keep));
        for (var index = 0; index < duplicateChildren.Count; index++)
        {
            var (duplicateChild, keepChild) = (duplicateChildren[index], keepChildren[index]);
            var difference = (duplicateChild.AsNode(), keepChild.AsNode()) switch
            {
                (null, null) => CompareToken(duplicateChild.AsToken(), keepChild.AsToken()),
                (var duplicateNode, var keepNode) => CompareSyntax(duplicateNode, keepNode),
            };
            if (difference is not null)
            {
                return difference;
            }
        }

        return null;
    }

    RefusalReason? CompareToken(SyntaxToken duplicate, SyntaxToken keep)
    {
        if (duplicate.RawKind != keep.RawKind)
        {
            return Differ(duplicate, "The methods' code has a different form here.");
        }

        if (duplicate.IsKind(SyntaxKind.IdentifierToken))
        {
            this._identifiers.Add((duplicate, keep));
            return null;
        }

        return duplicate.Text == keep.Text ? null : Differ(duplicate, $"`{duplicate.Text}` differs from `{keep.Text}`.");
    }

    RefusalReason? FindNameDifference()
    {
        foreach (var (duplicate, keep) in this._identifiers)
        {
            var duplicateSymbols = SymbolsOf(this._duplicate.Model, duplicate);
            var keepSymbols = SymbolsOf(this._keep.Model, keep);
            var isCallee = duplicate.Parent is SimpleNameSyntax name && IsInvokedName(name);
            if (duplicateSymbols.Count != keepSymbols.Count
                || (duplicateSymbols.Count == 0 && duplicate.ValueText != keep.ValueText)
                || !duplicateSymbols.Zip(keepSymbols).All(pair => Equivalent(pair.First, pair.Second, isCallee)))
            {
                return Differ(duplicate, $"`{duplicate.ValueText}` and `{keep.ValueText}` refer to different declarations.");
            }

            if (duplicate.ValueText != keep.ValueText && FindObservableName(duplicate) is { } observable)
            {
                return observable;
            }
        }

        return null;
    }

    /// <summary>Where a renamed parameter, local or method shows its name at run time, the two methods would behave differently.</summary>
    RefusalReason? FindObservableName(SyntaxToken duplicate)
    {
        var node = duplicate.Parent!;
        if (node.Ancestors().Any(IsNameOf))
        {
            return new RefusalReason(RefusalCodes.MethodIdentityObservable, $"`nameof({duplicate.ValueText})` names something whose name differs between the methods.", Verification.Ranges.FromLocation(duplicate.GetLocation()), null);
        }

        var isInferredMemberName = node.Ancestors().Any(ancestor => ancestor is AnonymousObjectMemberDeclaratorSyntax { NameEquals: null } or ArgumentSyntax { NameColon: null, Parent: TupleExpressionSyntax });
        if (isInferredMemberName || ExpressionTrees.IsInsideExpressionTreeOrQuery(this._duplicate.Model, node, this._cancellationToken))
        {
            return Differ(duplicate, $"`{duplicate.ValueText}` is named differently in a place where its name is visible at run time.");
        }

        return null;
    }

    bool IsNameOf(SyntaxNode node)
        => node is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } invocation
            && this._duplicate.Model.GetOperation(invocation, this._cancellationToken) is INameOfOperation;

    static bool IsInvokedName(SimpleNameSyntax name)
    {
        ExpressionSyntax invoked = InvokedExpressionOf(name);
        return invoked.Parent is InvocationExpressionSyntax invocation && invocation.Expression == invoked;
    }

    private static ExpressionSyntax InvokedExpressionOf(SimpleNameSyntax name)
    {
        ExpressionSyntax invoked = name.Parent switch
        {
            MemberAccessExpressionSyntax memberAccess when memberAccess.Name == name => memberAccess,
            MemberBindingExpressionSyntax binding => binding,
            _ => name,
        };
        return invoked;
    }

    List<ISymbol> SymbolsOf(SemanticModel model, SyntaxToken token)
    {
        if (token.Parent is SimpleNameSyntax name)
        {
            if (name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier, this._cancellationToken) is { } alias)
            {
                return [alias];
            }

            var info = model.GetSymbolInfo(name, this._cancellationToken);
            return info.Symbol is { } symbol ? [symbol] : [.. info.CandidateSymbols];
        }

        return model.GetDeclaredSymbol(token.Parent!, this._cancellationToken) is { } declared ? [declared] : [];
    }

    /// <summary>Symbols the compiler finds by pattern for syntax with no name of its own, which can depend on the extension methods in scope.</summary>
    RefusalReason? FindImplicitSymbolDifference()
    {
        foreach (var (duplicate, keep) in this._nodes)
        {
            var (duplicateSymbols, keepSymbols) = (ImplicitSymbols(this._duplicate.Model, duplicate), ImplicitSymbols(this._keep.Model, keep));
            if (duplicateSymbols.Count != keepSymbols.Count || !duplicateSymbols.Zip(keepSymbols).All(pair => Equivalent(pair.First, pair.Second, isCallee: false)))
            {
                return Differ(duplicate, "The compiler finds a different method for this code in each method.");
            }
        }

        return null;
    }

    List<ISymbol?> ImplicitSymbols(SemanticModel model, SyntaxNode node)
    {
        switch (node)
        {
            case CommonForEachStatementSyntax forEach:
                return ForEachSymbols(model, forEach);
            case AwaitExpressionSyntax awaitExpression:
                var awaited = model.GetAwaitExpressionInfo(awaitExpression);
                return [awaited.GetAwaiterMethod, awaited.GetResultMethod, awaited.IsCompletedProperty];
            case AssignmentExpressionSyntax { Left: TupleExpressionSyntax or DeclarationExpressionSyntax } assignment:
                return DeconstructMethods(model.GetDeconstructionInfo(assignment));
            case QueryClauseSyntax clause:
                var query = model.GetQueryClauseInfo(clause, this._cancellationToken);
                return [query.CastInfo.Symbol, query.OperationInfo.Symbol];
            default:
                return [];
        }
    }

    static List<ISymbol?> ForEachSymbols(SemanticModel model, CommonForEachStatementSyntax forEach)
    {
        var loop = model.GetForEachStatementInfo(forEach);
        List<ISymbol?> symbols = [loop.GetEnumeratorMethod, loop.MoveNextMethod, loop.CurrentProperty, loop.DisposeMethod, loop.ElementType];
        if (forEach is ForEachVariableStatementSyntax deconstructing)
        {
            symbols.AddRange(DeconstructMethods(model.GetDeconstructionInfo(deconstructing)));
        }

        return symbols;
    }

    static List<ISymbol?> DeconstructMethods(DeconstructionInfo info)
        => [info.Method, .. info.Nested.SelectMany(DeconstructMethods)];

    /// <summary>Compares the operation trees, which spell out every implicit call, conversion and operator.</summary>
    RefusalReason? FindOperationDifference()
    {
        var duplicateOperations = this._duplicate.Model.GetOperation(this._duplicate.Declaration, this._cancellationToken)?.DescendantsAndSelf().ToList() ?? [];
        var keepOperations = this._keep.Model.GetOperation(this._keep.Declaration, this._cancellationToken)?.DescendantsAndSelf().ToList() ?? [];
        if (duplicateOperations.Count != keepOperations.Count)
        {
            return Differ(this._duplicate.Declaration.Identifier, "The compiler translates the methods differently.");
        }

        foreach (var (duplicate, keep) in duplicateOperations.Zip(keepOperations))
        {
            if (duplicate.Kind != keep.Kind || !Equivalent(duplicate.Type, keep.Type, isCallee: false) || !OperationSymbolsEquivalent(duplicate, keep))
            {
                return Differ(duplicate.Syntax, "The compiler translates this code differently in each method.");
            }
        }

        return null;
    }

    /// <summary>
    /// Some code calls methods that the operation tree doesn't show: the `Add` calls of a collection expression, the enumeration of a spread, and the pinning of `fixed`.
    /// The compiler finds those methods by lookups that depend on where the code is: its type, for accessibility, and the extension methods in scope.
    /// </summary>
    RefusalReason? FindContextDependentConstruct()
    {
        if (HaveSameLookupContext())
        {
            return null;
        }

        var construct = this._duplicate.Model.GetOperation(this._duplicate.Declaration, this._cancellationToken)?.DescendantsAndSelf()
            .FirstOrDefault(operation => operation is ICollectionExpressionOperation { ConstructMethod: IMethodSymbol { MethodKind: MethodKind.Constructor } } or ISpreadOperation)
            ?.Syntax
            ?? this._duplicate.Declaration.DescendantNodes().OfType<FixedStatementSyntax>().FirstOrDefault();
        return construct is null ? null : Differ(construct, "The compiler finds the methods this code calls by a lookup that depends on the type and the `using`s around it, which differ between the methods.");
    }

    bool HaveSameLookupContext()
    {
        if (!SymbolEqualityComparer.Default.Equals(this._duplicate.Method.ContainingType, this._keep.Method.ContainingType))
        {
            return false;
        }

        var duplicateScopes = this._duplicate.Model.GetImportScopes(this._duplicate.Declaration.SpanStart, this._cancellationToken);
        var keepScopes = this._keep.Model.GetImportScopes(this._keep.Declaration.SpanStart, this._cancellationToken);
        return duplicateScopes.Length == keepScopes.Length
            && duplicateScopes.Zip(keepScopes).All(pair => SameSymbols(pair.First.Imports.Select(import => import.NamespaceOrType), pair.Second.Imports.Select(import => import.NamespaceOrType))
                && SameSymbols(pair.First.Aliases, pair.Second.Aliases)
                && SameSymbols(pair.First.ExternAliases, pair.Second.ExternAliases));
    }

    static bool SameSymbols(IEnumerable<ISymbol> duplicate, IEnumerable<ISymbol> keep) => duplicate.SequenceEqual(keep, SymbolEqualityComparer.Default);

    bool OperationSymbolsEquivalent(IOperation duplicate, IOperation keep)
    {
        var properties = duplicate.GetType().GetInterfaces()
            .Where(face => face.Namespace == typeof(IInvocationOperation).Namespace && face.IsAssignableTo(typeof(IOperation)))
            .SelectMany(face => face.GetProperties())
            .Where(property => property.GetIndexParameters().Length == 0 && (typeof(ISymbol).IsAssignableFrom(property.PropertyType) || IsSymbolArray(property.PropertyType)))

            // Labels the compiler makes for loops have no location; the syntax already pairs every written label.
            .Where(property => !typeof(ILabelSymbol).IsAssignableFrom(property.PropertyType));
        foreach (var property in properties)
        {
            var isCallee = duplicate is IInvocationOperation && property.Name == nameof(IInvocationOperation.TargetMethod);
            var duplicateSymbols = SymbolsIn(property.GetValue(duplicate));
            var keepSymbols = SymbolsIn(property.GetValue(keep));
            if (duplicateSymbols.Count != keepSymbols.Count || !duplicateSymbols.Zip(keepSymbols).All(pair => Equivalent(pair.First, pair.Second, isCallee)))
            {
                return false;
            }
        }

        return true;
    }

    static bool IsSymbolArray(Type type)
        => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(System.Collections.Immutable.ImmutableArray<>) && typeof(ISymbol).IsAssignableFrom(type.GetGenericArguments()[0]);

    static List<ISymbol?> SymbolsIn(object? value) => value switch
    {
        ISymbol symbol => [symbol],
        IEnumerable symbols => [.. symbols.Cast<ISymbol?>()],
        _ => [null],
    };

    bool Equivalent(ISymbol? duplicate, ISymbol? keep, bool isCallee)
    {
        if (duplicate is null || keep is null)
        {
            return duplicate is null && keep is null;
        }

        // A parameter of either method, named by an argument to either, corresponds by position, as the calls do.
        if (IsParameterOfEitherMethod(duplicate) || IsParameterOfEitherMethod(keep))
        {
            return IsParameterOfEitherMethod(duplicate) && IsParameterOfEitherMethod(keep) && ((IParameterSymbol)duplicate).Ordinal == ((IParameterSymbol)keep).Ordinal;
        }

        if (this._duplicate.Declares(duplicate) || this._keep.Declares(keep))
        {
            return this._duplicate.Declares(duplicate) && this._keep.Declares(keep) && Mapped(duplicate, keep);
        }

        if (duplicate is IMethodSymbol duplicateMethod && keep is IMethodSymbol keepMethod && IsEitherMethod(duplicateMethod) && IsEitherMethod(keepMethod))
        {
            return CallsCorrespond(duplicateMethod, keepMethod, isCallee);
        }

        return OtherSymbolsEquivalent(duplicate, keep);
    }

    bool IsParameterOfEitherMethod(ISymbol symbol) => symbol is IParameterSymbol { ContainingSymbol: IMethodSymbol owner } && IsEitherMethod(owner);

    bool OtherSymbolsEquivalent(ISymbol duplicate, ISymbol keep)
        => (duplicate, keep) switch
        {
            (ITypeSymbol duplicateType, ITypeSymbol keepType) => TypesEquivalent(duplicateType, keepType),
            (IMethodSymbol duplicateMethod2, IMethodSymbol keepMethod2) => MethodsEquivalent(duplicateMethod2, keepMethod2),
            (IFieldSymbol duplicateField, IFieldSymbol keepField) => duplicateField.Name == keepField.Name
                && SameDefinition(duplicateField.CorrespondingTupleField ?? duplicateField, keepField.CorrespondingTupleField ?? keepField)
                && Equivalent(duplicateField.ContainingType, keepField.ContainingType, isCallee: false),
            (IPropertySymbol duplicateProperty, IPropertySymbol keepProperty) => duplicateProperty.Name == keepProperty.Name
                && (duplicateProperty.ContainingType.IsAnonymousType || SameDefinition(duplicateProperty, keepProperty))
                && Equivalent(duplicateProperty.ContainingType, keepProperty.ContainingType, isCallee: false),
            (IEventSymbol duplicateEvent, IEventSymbol keepEvent) => SameDefinition(duplicateEvent, keepEvent)
                && Equivalent(duplicateEvent.ContainingType, keepEvent.ContainingType, isCallee: false),
            (IParameterSymbol duplicateParameter, IParameterSymbol keepParameter) => duplicateParameter.Ordinal == keepParameter.Ordinal
                && duplicateParameter.Name == keepParameter.Name
                && Equivalent(duplicateParameter.ContainingSymbol, keepParameter.ContainingSymbol, isCallee: false),
            _ => SymbolEqualityComparer.Default.Equals(duplicate, keep),
        };

    bool IsEitherMethod(IMethodSymbol method)
    {
        var definition = Unreduced(method).OriginalDefinition;
        return SymbolEqualityComparer.Default.Equals(definition, this._duplicate.Method) || SymbolEqualityComparer.Default.Equals(definition, this._keep.Method);
    }

    /// <summary>
    /// A call to either method may correspond to a call to either, since both bodies are the same function of their calls.
    /// Any other use, such as a method group, must name the method in the same position of its own body, or the same method in both, since a delegate shows which method it is.
    /// </summary>
    bool CallsCorrespond(IMethodSymbol duplicate, IMethodSymbol keep, bool isCallee)
    {
        var duplicateDefinition = Unreduced(duplicate).OriginalDefinition;
        var keepDefinition = Unreduced(keep).OriginalDefinition;
        var isOwnInBoth = SymbolEqualityComparer.Default.Equals(duplicateDefinition, this._duplicate.Method) && SymbolEqualityComparer.Default.Equals(keepDefinition, this._keep.Method);
        var isSameMethod = SymbolEqualityComparer.Default.Equals(duplicateDefinition, keepDefinition);
        return (isCallee || isOwnInBoth || isSameMethod)
            && (duplicate.ReducedFrom is null) == (keep.ReducedFrom is null)
            && TypeArgumentsEquivalent(duplicate.TypeArguments, keep.TypeArguments);
    }

    bool MethodsEquivalent(IMethodSymbol duplicate, IMethodSymbol keep)
        => SameDefinition(Unreduced(duplicate), Unreduced(keep))
            && (duplicate.ReducedFrom is null) == (keep.ReducedFrom is null)
            && TypeArgumentsEquivalent(duplicate.TypeArguments, keep.TypeArguments)
            && Equivalent(duplicate.ContainingType, keep.ContainingType, isCallee: false);

    bool TypesEquivalent(ITypeSymbol duplicate, ITypeSymbol keep) => (duplicate, keep) switch
    {
        (IArrayTypeSymbol duplicateArray, IArrayTypeSymbol keepArray) => duplicateArray.Rank == keepArray.Rank && Equivalent(duplicateArray.ElementType, keepArray.ElementType, isCallee: false),
        (IPointerTypeSymbol duplicatePointer, IPointerTypeSymbol keepPointer) => Equivalent(duplicatePointer.PointedAtType, keepPointer.PointedAtType, isCallee: false),
        (INamedTypeSymbol { IsAnonymousType: true } duplicateAnonymous, INamedTypeSymbol { IsAnonymousType: true } keepAnonymous) => AnonymousTypesEquivalent(duplicateAnonymous, keepAnonymous),
        (INamedTypeSymbol duplicateNamed, INamedTypeSymbol keepNamed) => SameDefinition(duplicateNamed, keepNamed)
            && TypeArgumentsEquivalent(duplicateNamed.TypeArguments, keepNamed.TypeArguments)
            && Equivalent(duplicateNamed.ContainingType, keepNamed.ContainingType, isCallee: false),
        _ => SymbolEqualityComparer.Default.Equals(duplicate, keep),
    };

    /// <summary>Anonymous types written in two places are the same type when their members have the same names and types, in the same order.</summary>
    bool AnonymousTypesEquivalent(INamedTypeSymbol duplicate, INamedTypeSymbol keep)
    {
        var duplicateProperties = duplicate.GetMembers().OfType<IPropertySymbol>().ToList();
        var keepProperties = keep.GetMembers().OfType<IPropertySymbol>().ToList();
        return duplicateProperties.Count == keepProperties.Count
            && duplicateProperties.Zip(keepProperties).All(pair => pair.First.Name == pair.Second.Name && Equivalent(pair.First.Type, pair.Second.Type, isCallee: false));
    }

    bool TypeArgumentsEquivalent(IReadOnlyList<ITypeSymbol> duplicate, IReadOnlyList<ITypeSymbol> keep)
        => duplicate.Count == keep.Count && duplicate.Zip(keep).All(pair => Equivalent(pair.First, pair.Second, isCallee: false));

    /// <summary>Pairs a parameter, type parameter, local, local function, lambda, range variable or label of one method with the one of the other, the same way everywhere.</summary>
    bool Mapped(ISymbol duplicate, ISymbol keep)
    {
        if (duplicate.Kind != keep.Kind)
        {
            return false;
        }

        if (duplicate is IMethodSymbol { IsGenericMethod: true } duplicateMethod && keep is IMethodSymbol keepMethod
            && !TypeArgumentsEquivalent(duplicateMethod.TypeArguments, keepMethod.TypeArguments))
        {
            return false;
        }

        var (duplicateDefinition, keepDefinition) = (duplicate.OriginalDefinition, keep.OriginalDefinition);
        var knownKeep = this._duplicateToKeep.GetValueOrDefault(duplicateDefinition);
        var knownDuplicate = this._keepToDuplicate.GetValueOrDefault(keepDefinition);
        if (knownKeep is null && knownDuplicate is null)
        {
            this._duplicateToKeep[duplicateDefinition] = keepDefinition;
            this._keepToDuplicate[keepDefinition] = duplicateDefinition;
            return true;
        }

        return SymbolEqualityComparer.Default.Equals(knownKeep, keepDefinition) && SymbolEqualityComparer.Default.Equals(knownDuplicate, duplicateDefinition);
    }

    static IMethodSymbol Unreduced(IMethodSymbol method) => method.ReducedFrom ?? method;

    static bool SameDefinition(ISymbol duplicate, ISymbol keep) => SymbolEqualityComparer.Default.Equals(duplicate.OriginalDefinition, keep.OriginalDefinition);

    static RefusalReason Differ(SyntaxNode node, string message) => Differ(node.GetLocation(), message);

    static RefusalReason Differ(SyntaxToken token, string message) => Differ(token.GetLocation(), message);

    static RefusalReason Differ(Location location, string message)
        => new(RefusalCodes.NotEquivalent, message, Verification.Ranges.FromLocation(location), "Make the methods identical first, apart from the names of their parameters and locals.");
}
