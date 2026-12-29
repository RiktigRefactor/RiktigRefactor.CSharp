using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Compares the caller information the compiler passes before and after a refactoring: the values of omitted <c>[CallerFilePath]</c>, <c>[CallerMemberName]</c> and <c>[CallerArgumentExpression]</c> parameters.
/// Without <c>allowCallerInfoChanges</c> a changed value is refused; with it, each call that would receive one is reported as a warning.
/// <c>[CallerLineNumber]</c> is not compared: refactorings move lines, and the specification lists line numbers as a limitation.
/// </summary>
public static class CallerInfoChanges
{
    public const string Suggestion = "Allow the caller information to change (`--allow-caller-info-changes`).";

    static readonly Dictionary<string, string> ComparedAttributes = new(StringComparer.Ordinal)
    {
        ["System.Runtime.CompilerServices.CallerFilePathAttribute"] = "[CallerFilePath]",
        ["System.Runtime.CompilerServices.CallerMemberNameAttribute"] = "[CallerMemberName]",
        ["System.Runtime.CompilerServices.CallerArgumentExpressionAttribute"] = "[CallerArgumentExpression]",
    };

    /// <summary>Refuses or warns about <paramref name="changes"/>, as <paramref name="allowCallerInfoChanges"/> says, if <paramref name="result"/> succeeded.</summary>
    public static RefactoringResult Apply(RefactoringResult result, IReadOnlyList<CallerInfoChange> changes, bool allowCallerInfoChanges)
    {
        if (result.Status != RefactoringStatus.Success || changes.Count == 0)
        {
            return result;
        }

        if (!allowCallerInfoChanges)
        {
            var more = changes.Count > 1 ? $" {changes.Count - 1} more call(s) would too." : string.Empty;
            return RefactoringResult.Refuse(RefusalCodes.CallerInfo, changes[0].Message + more, changes[0].Location, Suggestion);
        }

        return result with { Warnings = [.. result.Warnings, .. changes.Select(change => new Warning(WarningCodes.CallerInfoChanged, change.Message, change.Location))] };
    }

    /// <summary>
    /// Finds every call in <paramref name="oldDocuments"/> that would receive different caller information in <paramref name="newSolution"/>.
    /// A call is found again by its last token, which <paramref name="mapOld"/> maps to the new solution; a call whose last token is deleted no longer runs.
    /// </summary>
    /// <param name="newDocuments">Every document of the new solution that <paramref name="mapOld"/> maps a character of <paramref name="oldDocuments"/> into.</param>
    /// <param name="mapOld">Where an original character is now, or null if it was deleted.</param>
    public static async Task<IReadOnlyList<CallerInfoChange>> FindAsync(
        Solution oldSolution,
        IEnumerable<DocumentId> oldDocuments,
        Solution newSolution,
        IEnumerable<DocumentId> newDocuments,
        Func<DocumentId, int, (DocumentId Document, int Start)?> mapOld,
        CancellationToken cancellationToken)
    {
        Dictionary<(DocumentId Document, int Start), List<CallWithCallerInfo>>? newCalls = await FindCallsByPlaceAsync(newDocuments, newSolution, cancellationToken).ConfigureAwait(false);

        var changes = new List<CallerInfoChange>();
        foreach (var documentId in oldDocuments.Distinct())
        {
            foreach (var call in await FindCallsAsync(oldSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false))
            {
                if (mapOld(documentId, call.Anchor) is not { } mapped)
                {
                    continue;
                }

                var candidates = newCalls.GetValueOrDefault(mapped) ?? [];
                var same = candidates.FirstOrDefault(candidate => candidate.Key == call.Key);
                if (same is not null)
                {
                    candidates.Remove(same);
                    continue;
                }

                changes.Add(new CallerInfoChange(Ranges.FromLocation(call.Syntax.GetLocation()), Describe(call, candidates.FirstOrDefault(candidate => candidate.Kind == call.Kind))));
            }
        }

        return [.. changes
            .OrderBy(change => change.Location?.File, StringComparer.Ordinal)
            .ThenBy(change => change.Location?.Start.Line)
            .ThenBy(change => change.Location?.Start.Column)];
    }

    private static async Task<Dictionary<(DocumentId Document, int Start), List<CallWithCallerInfo>>> FindCallsByPlaceAsync(IEnumerable<DocumentId> newDocuments, Solution newSolution, CancellationToken cancellationToken)
    {
        var newCalls = new Dictionary<(DocumentId Document, int Start), List<CallWithCallerInfo>>();
        foreach (var documentId in newDocuments.Distinct())
        {
            foreach (var call in await FindCallsAsync(newSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false))
            {
                var key = (documentId, call.Anchor);
                if (!newCalls.TryGetValue(key, out var list))
                {
                    list = [];
                    newCalls[key] = list;
                }

                list.Add(call);
            }
        }
        return newCalls;
    }

    static string Describe(CallWithCallerInfo call, CallWithCallerInfo? now)
    {
        var differences = call.Values
            .Where(value => now?.Values.FirstOrDefault(other => other.Parameter == value.Parameter) is not { } newValue || newValue.Value != value.Value)
            .Select(value => now?.Values.FirstOrDefault(other => other.Parameter == value.Parameter) is { } newValue
                ? $"{value.Attribute} `{value.Parameter}` would be {Quote(newValue.Value)} instead of {Quote(value.Value)}"
                : $"{value.Attribute} `{value.Parameter}` would no longer be {Quote(value.Value)}");
        return $"`{call.Syntax}` would receive different caller information: {string.Join("; ", differences)}.";
    }

    static string Quote(string? value) => value is null ? "null" : $"\"{value}\"";

    /// <summary>
    /// Finds every call in <paramref name="replaced"/> that would receive different caller information when the code of <paramref name="replacement"/>, which has the same calls in the same order, runs instead.
    /// </summary>
    public static IReadOnlyList<CallerInfoChange> FindInReplacedCode(SemanticModel replacedModel, SyntaxNode replaced, SemanticModel replacementModel, SyntaxNode replacement, CancellationToken cancellationToken)
    {
        var replacedCalls = FindCallsIn(replacedModel, replaced, cancellationToken);
        var replacementCalls = FindCallsIn(replacementModel, replacement, cancellationToken);
        var changes = new List<CallerInfoChange>();
        for (var index = 0; index < replacedCalls.Count; index++)
        {
            var now = index < replacementCalls.Count && replacementCalls.Count == replacedCalls.Count ? replacementCalls[index] : null;
            if (now?.Key != replacedCalls[index].Key)
            {
                changes.Add(new CallerInfoChange(Ranges.FromLocation(replacedCalls[index].Syntax.GetLocation()), Describe(replacedCalls[index], now)));
            }
        }

        return changes;
    }

    /// <summary>
    /// Finds every value of caller information that a rename changed, in a document that has the same calls in the same order before and after it.
    /// The parameter that receives a value can be what was renamed, so values are paired by their place and not by its name.
    /// </summary>
    public static IReadOnlyList<ChangedCallerInfo> FindInRenamedCode(SemanticModel oldModel, SemanticModel newModel, CancellationToken cancellationToken)
    {
        var oldCalls = FindCalls(oldModel, oldModel.SyntaxTree.GetRoot(cancellationToken), cancellationToken);
        var newCalls = FindCalls(newModel, newModel.SyntaxTree.GetRoot(cancellationToken), cancellationToken);
        var sameCalls = oldCalls.Select(call => call.Values.Count).SequenceEqual(newCalls.Select(call => call.Values.Count));
        return [.. oldCalls.SelectMany((call, callIndex) => call.Values.Select((value, valueIndex) =>
                new ChangedCallerInfo(call.Operation, value.Declaration, value.Attribute, value.Value, sameCalls ? newCalls[callIndex].Values[valueIndex].Value : null)))
            .Where(change => change.OldValue != change.NewValue)];
    }

    static async Task<List<CallWithCallerInfo>> FindCallsAsync(Document document, CancellationToken cancellationToken)
    {
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        return FindCalls(model, root, cancellationToken);
    }

    /// <summary>The calls in <paramref name="code"/>, which may be a part of a member.</summary>
    static List<CallWithCallerInfo> FindCallsIn(SemanticModel model, SyntaxNode code, CancellationToken cancellationToken)
        => [.. FindCalls(model, code, cancellationToken).Where(call => code.Span.Contains(call.Syntax.Span))];

    /// <summary>The calls in the operations of <paramref name="root"/> and the nodes in it, in the order the operation trees list them.</summary>
    static List<CallWithCallerInfo> FindCalls(SemanticModel model, SyntaxNode root, CancellationToken cancellationToken)
    {
        var calls = new List<CallWithCallerInfo>();
        var visitedRoots = new HashSet<IOperation>();
        foreach (var node in root.DescendantNodesAndSelf())
        {
            if (model.GetOperation(node, cancellationToken) is not { } operation)
            {
                continue;
            }

            while (operation.Parent is not null)
            {
                operation = operation.Parent;
            }

            if (!visitedRoots.Add(operation))
            {
                continue;
            }

            calls.AddRange(operation.DescendantsAndSelf().Select(descendant => Describe(model, descendant, cancellationToken)).OfType<CallWithCallerInfo>());
        }

        return calls;
    }

    static CallWithCallerInfo? Describe(SemanticModel model, IOperation operation, CancellationToken cancellationToken)
    {
        var values = operation switch
        {
            IInvocationOperation invocation => ValuesOfOmittedArguments(invocation.Arguments),
            IObjectCreationOperation { Parent: IAttributeOperation } attribute when NameOfPropertyOrEventWith(model, attribute.Syntax, cancellationToken) is { } name => ValuesOfAttributeOf(name, attribute),
            IObjectCreationOperation creation => ValuesOfOmittedArguments(creation.Arguments),
            IPropertyReferenceOperation property => ValuesOfOmittedArguments(property.Arguments),
            _ => ValuesForMethodsCalledWithoutACall(model, operation, cancellationToken),
        };
        return values.Count == 0 ? null : new CallWithCallerInfo(operation, operation.Syntax.GetLastToken().SpanStart, values);
    }

    static List<CallerInfoValue> ValuesOfOmittedArguments(ImmutableArray<IArgumentOperation> arguments)
        => [.. arguments
            .Where(argument => argument.ArgumentKind == ArgumentKind.DefaultValue)
            .Select(argument => (argument, attribute: argument.Parameter is { } parameter ? ComparedAttributeOf(parameter) : null))
            .Where(pair => pair.attribute is not null)
            .Select(pair => new CallerInfoValue(pair.argument.Parameter!, pair.argument.Parameter!.Name, pair.attribute!, pair.argument.Value.ConstantValue is { HasValue: true } constant ? constant.Value?.ToString() : null))];

    /// <summary>The name of the property, indexer or event that has the attribute, for which the compiler passes the name to a <c>[CallerMemberName]</c> parameter but the operation tree does not say so.</summary>
    static string? NameOfPropertyOrEventWith(SemanticModel model, SyntaxNode attribute, CancellationToken cancellationToken) => attribute.Parent switch
    {
        { Parent: BasePropertyDeclarationSyntax property } => model.GetDeclaredSymbol(property, cancellationToken)?.Name,
        { Parent: EventFieldDeclarationSyntax events } => string.Join(", ", events.Declaration.Variables.Select(variable => variable.Identifier.ValueText)),
        AttributeListSyntax { Target.Identifier.ValueText: "property", Parent: ParameterSyntax parameter } => parameter.Identifier.ValueText,
        _ => null,
    };

    static List<CallerInfoValue> ValuesOfAttributeOf(string property, IObjectCreationOperation attribute)
        => [.. ValuesOfOmittedArguments(attribute.Arguments).Select(value => value.Attribute == "[CallerMemberName]" ? value with { Value = property } : value)];

    static string? ComparedAttributeOf(IParameterSymbol parameter)
        => parameter.GetAttributes()
            .Select(attribute => ComparedAttributes.GetValueOrDefault(attribute.AttributeClass?.ToDisplayString() ?? string.Empty))
            .FirstOrDefault(name => name is not null);

    /// <summary>
    /// The caller information the compiler passes to methods it calls for a statement or expression that has no call in the operation tree,
    /// such as `Dispose` at the end of `using` or `foreach`, and the constructor and `Add` of a collection expression.
    /// Every candidate method counts, since the operation tree does not say which one the compiler chose.
    /// </summary>
    static List<CallerInfoValue> ValuesForMethodsCalledWithoutACall(SemanticModel model, IOperation operation, CancellationToken cancellationToken)
        => [.. MethodsCalledWithoutACall(model, operation)
            .SelectMany(method => method.Parameters)
            .Select(parameter => (parameter, attribute: ComparedAttributeOf(parameter)))
            .Where(pair => pair.attribute is not null)
            .Select(pair => new CallerInfoValue(pair.parameter, $"{pair.parameter.ContainingSymbol.Name}.{pair.parameter.Name}", pair.attribute!, ValuePassedWithoutACall(model, operation, pair.attribute!, cancellationToken)))];

    static IEnumerable<IMethodSymbol> MethodsCalledWithoutACall(SemanticModel model, IOperation operation) => operation switch
    {
        IForEachLoopOperation { Syntax: CommonForEachStatementSyntax forEach } => MethodsOfForEach(model.GetForEachStatementInfo(forEach)),
        IUsingOperation usingStatement => DisposeMethods(model, usingStatement.Syntax.SpanStart, usingStatement.Resources, usingStatement.IsAsynchronous),
        IUsingDeclarationOperation usingDeclaration => DisposeMethods(model, usingDeclaration.Syntax.SpanStart, usingDeclaration.DeclarationGroup, usingDeclaration.IsAsynchronous),
        ISpreadOperation { Operand.Type: { } spread } => EnumeratorMethods(model, operation.Syntax.SpanStart, spread),
        ICollectionExpressionOperation { Type: { } type } collection => MethodsNamed(model, collection.Syntax.SpanStart, type, "Add").Concat(collection.ConstructMethod is { } construct ? [construct] : []),
        _ => [],
    };

    static IEnumerable<IMethodSymbol> MethodsOfForEach(ForEachStatementInfo info)
        => new[] { info.GetEnumeratorMethod, info.MoveNextMethod, info.CurrentProperty?.GetMethod, info.DisposeMethod }.OfType<IMethodSymbol>();

    /// <summary>The methods of the enumerators of <paramref name="type"/>, which the operation tree of a spread element does not name.</summary>
    static IEnumerable<IMethodSymbol> EnumeratorMethods(SemanticModel model, int position, ITypeSymbol type)
        => MethodsNamed(model, position, type, "GetEnumerator")
            .SelectMany(getEnumerator => MethodsNamed(model, position, getEnumerator.ReturnType, "MoveNext")
                .Concat(MethodsNamed(model, position, getEnumerator.ReturnType, "Dispose"))
                .Prepend(getEnumerator));

    static IEnumerable<IMethodSymbol> DisposeMethods(SemanticModel model, int position, IOperation resources, bool isAsynchronous)
    {
        var types = resources is IVariableDeclarationGroupOperation group
            ? group.Declarations.SelectMany(declaration => declaration.Declarators).Select(declarator => (ITypeSymbol?)declarator.Symbol.Type)
            : [resources.Type];
        return types.OfType<ITypeSymbol>().SelectMany(type => MethodsNamed(model, position, type, isAsynchronous ? "DisposeAsync" : "Dispose"));
    }

    static IEnumerable<IMethodSymbol> MethodsNamed(SemanticModel model, int position, ITypeSymbol type, string name)
        => model.LookupSymbols(position, type, name, includeReducedExtensionMethods: true).OfType<IMethodSymbol>();

    /// <summary>The value the compiler passes for a parameter with <paramref name="attribute"/> when it calls a method for <paramref name="operation"/>.</summary>
    static string? ValuePassedWithoutACall(SemanticModel model, IOperation operation, string attribute, CancellationToken cancellationToken) => attribute switch
    {
        "[CallerMemberName]" => NameOfMemberAround(model, operation.Syntax.SpanStart, cancellationToken),
        "[CallerFilePath]" => operation.Syntax.SyntaxTree.FilePath,
        _ => operation.Syntax.ToString(),
    };

    static string? NameOfMemberAround(SemanticModel model, int position, CancellationToken cancellationToken)
    {
        var symbol = model.GetEnclosingSymbol(position, cancellationToken);
        while (symbol is IMethodSymbol { MethodKind: MethodKind.AnonymousFunction or MethodKind.LocalFunction })
        {
            symbol = symbol.ContainingSymbol;
        }

        return symbol is IMethodSymbol { AssociatedSymbol: { } property } ? property.Name : symbol?.Name;
    }

    record CallerInfoValue(IParameterSymbol Declaration, string Parameter, string Attribute, string? Value);

    /// <param name="Anchor">The start of the call's last token, by which it is found again.</param>
    record CallWithCallerInfo(IOperation Operation, int Anchor, IReadOnlyList<CallerInfoValue> Values)
    {
        public SyntaxNode Syntax => Operation.Syntax;

        public OperationKind Kind => Operation.Kind;

        /// <summary>Gets what is compared. The order of the parameters is no part of it, since a refactoring can change it.</summary>
        public string Key { get; } = $"{Operation.Kind}|{string.Join("|", Values.OrderBy(value => value.Parameter, StringComparer.Ordinal).Select(value => $"{value.Parameter}={value.Value}"))}";
    }
}
