using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ExtractConstant;

/// <summary>
/// An array, dictionary or set that is made of constants: making it reads nothing, has no effect and can't fail.
/// Each evaluation makes an object of its own, and a field holds one for all, so it can be a field only where nothing can change the object or get hold of it.
/// </summary>
public static class CollectionLiteral
{
    static readonly HashSet<string> RuntimeAssemblies =
    [        with(StringComparer.Ordinal),

        "System.Private.CoreLib", "System.Runtime", "System.Collections", "System.Linq", "System.Memory", "mscorlib", "netstandard", "System", "System.Core"
    ];

    /// <summary>True if the expression is written like one, whether or not it is accepted.</summary>
    public static bool IsWrittenLikeOne(ExpressionSyntax? expression)
        => expression is ArrayCreationExpressionSyntax { Initializer: not null } or ImplicitArrayCreationExpressionSyntax or ObjectCreationExpressionSyntax { Initializer.RawKind: (int)SyntaxKind.CollectionInitializerExpression or (int)SyntaxKind.ObjectInitializerExpression };

    /// <summary>Finds why the value is not the same whenever it is made.</summary>
    public static string? FindProblemWithValue(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken)
        => model.GetOperation(expression, cancellationToken) switch
        {
            IArrayCreationOperation { Type: IArrayTypeSymbol { Rank: 1 } array, Initializer.ElementValues: var elements } creation
                when creation.DimensionSizes.All(size => size.ConstantValue.HasValue) => FindProblemWithElements([array.ElementType], elements),
            IObjectCreationOperation { Arguments.IsEmpty: true, Type: INamedTypeSymbol { MetadataName: "Dictionary`2" or "HashSet`1" } type, Initializer.Initializers: var initializers } when IsOfRuntime(type) => FindProblemWithEntries(type, initializers),
            _ => "The selection is not an array with one dimension, a `Dictionary` or a `HashSet` that is made without a comparer or a capacity.",
        };

    static string? FindProblemWithEntries(INamedTypeSymbol type, IReadOnlyList<IOperation> initializers)
    {
        var entries = initializers.Select(ValuesOf).ToList();
        if (entries.Contains(null))
        {
            return "The selection has something other than constants in it.";
        }

        // Adding a key twice fails, which would then happen when the type is initialized.
        var keys = entries.Select(entry => entry![0].ConstantValue is { HasValue: true, Value: { } key } ? key : null).ToList();
        return FindProblemWithElements(type.TypeArguments, entries.SelectMany(entry => entry!))
            ?? (keys.Distinct().Count() < keys.Count ? "The selection has the same key twice." : null);
    }

    static IReadOnlyList<IOperation>? ValuesOf(IOperation initializer) => initializer switch
    {
        IInvocationOperation { TargetMethod.Name: "Add", Arguments: var arguments } => [.. arguments.Select(argument => argument.Value)],
        ISimpleAssignmentOperation { Target: IPropertyReferenceOperation { Property.IsIndexer: true, Arguments: [var key] }, Value: var value } => [key.Value, value],
        _ => null,
    };

    static string? FindProblemWithElements(IEnumerable<ITypeSymbol> types, IEnumerable<IOperation> values)
        => !types.All(IsImmutable) ? "The elements are not numbers, strings, characters, booleans or members of an `enum`, so the shared ones could be changed, or run code."
            : !values.All(value => value.ConstantValue is { HasValue: true, Value: not null }) ? "The selection has something other than constants in it."
            : null;

    static bool IsImmutable(ITypeSymbol type)
        => (NullableTypes.ValueTypeIn(type) ?? type) is { } value && (value.TypeKind == TypeKind.Enum || value.SpecialType is >= SpecialType.System_Boolean and <= SpecialType.System_String);

    /// <summary>True if the place where the collection is used only reads elements of it, so that nothing can change the one object or keep it.</summary>
    public static bool IsOnlyRead(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken)
    {
        var outer = ReferencesPassed.WithParenthesesAround(expression);
        if (outer.Parent is ForEachStatementSyntax loop && loop.Expression == outer)
        {
            // The compiler goes through an array by index, and the loop variable gets a copy of each element.
            return loop.Type is not RefTypeSyntax && loop.AwaitKeyword.IsKind(SyntaxKind.None) && model.GetTypeInfo(expression, cancellationToken).Type is IArrayTypeSymbol;
        }

        var use = outer.Parent switch
        {
            ElementAccessExpressionSyntax access when access.Expression == outer => access,
            MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax call } access when access.Expression == outer && call.Expression == access => call,
            MemberAccessExpressionSyntax access when access.Expression == outer => access,
            ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.None, Parent.Parent: InvocationExpressionSyntax { ArgumentList.Arguments: [var first, ..] } call } argument when first == argument && argument.NameColon is null => call,
            _ => (ExpressionSyntax?)null,
        };
        return use is not null
            && !ExpressionTrees.IsInsideExpressionTreeOrQuery(model, expression, cancellationToken)
            && !ReferencesPassed.IsWrittenOrReferenced(use)
            && model.GetOperation(use, cancellationToken) is { } operation
            && !(UnwrittenReferences.IsVariable(operation) && UnwrittenReferences.PassesVariable(operation))
            && operation switch
            {
                IArrayElementReferenceOperation or IImplicitIndexerReferenceOperation => true,
                IPropertyReferenceOperation { Property: var property } => IsOfRuntime(property.ContainingType) && property.MetadataName is "Item" or "Length" or "Count",

                // As an argument of another collection, it would be the item to look for, which a comparer gets.
                IInvocationOperation { TargetMethod: var method, Arguments: var arguments } => (method.IsStatic || outer.Parent is MemberAccessExpressionSyntax) && IsReadingMethod(method.ReducedFrom ?? method, arguments.Count(argument => argument.ArgumentKind == ArgumentKind.Explicit || !argument.IsImplicit)),
                _ => false,
            };
    }

    /// <summary>True for the value of a static initializer when nothing can tell that it runs, or when: a collection of constants, or a new object of the runtime that is empty.</summary>
    public static bool IsHarmlessInitializer(IOperation value, SemanticModel model, CancellationToken cancellationToken) => value switch
    {
        IArrayCreationOperation { Initializer: null } creation => creation.DimensionSizes.All(size => size.ConstantValue is { HasValue: true, Value: int and >= 0 }),
        IObjectCreationOperation { Arguments.IsEmpty: true, Initializer: null, Type: INamedTypeSymbol type } => IsOfRuntime(type)
            && (type.SpecialType == SpecialType.System_Object || type.MetadataName is "List`1" or "Dictionary`2" or "HashSet`1" or "Queue`1" or "Stack`1" or "StringBuilder"),
        _ => value.Syntax is ExpressionSyntax expression && FindProblemWithValue(expression, model, cancellationToken) is null,
    };

    /// <param name="given">The number of arguments that the code gives; a comparer could be one of the program.</param>
    static bool IsReadingMethod(IMethodSymbol method, int given)
        => IsOfRuntime(method.ContainingType) && (method.ContainingType.MetadataName, method.Name, given) is
            ("Dictionary`2", "ContainsKey" or "TryGetValue", _)
            or ("HashSet`1", "Contains", _)
            or ("CollectionExtensions", "GetValueOrDefault", _)
            or ("Enumerable" or "MemoryExtensions", "Contains", 2)
            or ("Array", "IndexOf", 2);

    static bool IsOfRuntime(INamedTypeSymbol type) => type.DeclaringSyntaxReferences.IsEmpty && RuntimeAssemblies.Contains(type.ContainingAssembly.Name);
}
