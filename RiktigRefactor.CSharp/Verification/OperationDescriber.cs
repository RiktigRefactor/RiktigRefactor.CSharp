using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Describes what the compiler bound, including the choices no name in the source shows:
/// constructors, operators, conversions, constants, checked arithmetic, and the members that patterns, loops and `await` find.
/// Two descriptions are equal when the same choices were made, so the code before a change can be compared with the code after it.
/// </summary>
/// <param name="solution">The solution the operations are from.</param>
/// <param name="mapDeclaration">Where a declaration of this solution is in the solution it is compared with; null when it is gone.</param>
/// <param name="describeVariable">A description that replaces the one by position, for a local, a parameter or <c>this</c> that the change passes on as another variable.</param>
/// <param name="compareStrings">False when constant strings may change by design, as <c>nameof</c> does in a rename.</param>
/// <param name="compareOtherConstants">False when a value may become a constant by design. Strings are still compared unless <paramref name="compareStrings"/> is false too, because the runtime keeps one object for each constant string.</param>
public class OperationDescriber(
    Solution solution,
    Func<DocumentId, int, (DocumentId Document, int Start)?> mapDeclaration,
    Func<IOperation, string?>? describeVariable = null,
    bool compareStrings = true,
    bool compareOtherConstants = true)
{
    static readonly SyntaxKind[] RootKinds =
    [
        SyntaxKind.MethodDeclaration, SyntaxKind.ConstructorDeclaration, SyntaxKind.DestructorDeclaration, SyntaxKind.OperatorDeclaration, SyntaxKind.ConversionOperatorDeclaration,
        SyntaxKind.GetAccessorDeclaration, SyntaxKind.SetAccessorDeclaration, SyntaxKind.InitAccessorDeclaration, SyntaxKind.AddAccessorDeclaration, SyntaxKind.RemoveAccessorDeclaration,
        SyntaxKind.ArrowExpressionClause, SyntaxKind.EqualsValueClause, SyntaxKind.Attribute, SyntaxKind.PrimaryConstructorBaseType, SyntaxKind.CompilationUnit,
    ];

    /// <summary>The outermost operations of a file: bodies, initializers, default values, attributes and top-level statements.</summary>
    public static IEnumerable<IOperation> Roots(SemanticModel model, CancellationToken cancellationToken)
        => model.SyntaxTree.GetRoot(cancellationToken).DescendantNodesAndSelf()
            .Where(node => RootKinds.Contains(node.Kind()))
            .Select(node => model.GetOperation(node, cancellationToken))
            .OfType<IOperation>()
            .Where(IsRoot);

    /// <summary>The base arguments of a primary constructor are part of an operation of the whole type, which has no body of its own to compare.</summary>
    public static bool IsRoot(IOperation operation) => operation.Parent is null || operation.Syntax.IsKind(SyntaxKind.PrimaryConstructorBaseType);

    /// <summary>The operation and everything in it, in order, except the arguments the compiler fills in, whose caller information is compared elsewhere.</summary>
    public static IEnumerable<IOperation> Flatten(IOperation operation) => Flatten(operation, parent => parent.ChildOperations);

    /// <param name="childrenOf">The operations directly in an operation, in the order to compare them.</param>
    public static IEnumerable<IOperation> Flatten(IOperation operation, Func<IOperation, IEnumerable<IOperation>> childrenOf)
    {
        yield return operation;
        if (operation is IArgumentOperation { ArgumentKind: ArgumentKind.DefaultValue })
        {
            yield break;
        }

        foreach (var descendant in childrenOf(operation).SelectMany(child => Flatten(child, childrenOf)))
        {
            yield return descendant;
        }
    }

    public string Describe(IOperation operation)
    {
        if (describeVariable?.Invoke(operation) is { } variable)
        {
            return variable;
        }

        // `this`, written or not, and `base` are the same object; whether a call through it is virtual is compared at the call.
        if (operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance })
        {
            return "this";
        }

        return string.Join('|', operation.Kind, Describe(operation.Type), DescribeConstant(operation), DescribeChoices(operation));
    }

    public string Describe(ITypeSymbol? type) => type switch
    {
        null => "none",
        IArrayTypeSymbol array => $"{Describe(array.ElementType)}[{array.Rank}]",
        IPointerTypeSymbol pointer => $"{Describe(pointer.PointedAtType)}*",
        IDynamicTypeSymbol => "dynamic",
        ITypeParameterSymbol parameter => DescribeDeclaration(parameter),
        INamedTypeSymbol { IsTupleType: true } tuple => $"({string.Join(',', tuple.TupleElements.Select(element => Describe(element.Type)))})",
        INamedTypeSymbol named => $"{DescribeDeclaration(named)}<{string.Join(',', named.TypeArguments.Select(Describe))}>{Describe(named.ContainingType)}",
        _ => type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
    };

    /// <summary>The declaration, and the type arguments it is used with.</summary>
    public string Describe(ISymbol? symbol) => symbol switch
    {
        null => "none",
        IFieldSymbol { ContainingType.IsTupleType: true } element => $"tuple element {(element.CorrespondingTupleField ?? element).Name}",
        ITypeSymbol type => Describe(type),
        IMethodSymbol method => $"{DescribeDeclaration(method)}<{string.Join(',', method.TypeArguments.Select(Describe))}>{DescribeTypeArgumentsOfContainer(method)}",
        _ => DescribeDeclaration(symbol) + DescribeTypeArgumentsOfContainer(symbol),
    };

    string DescribeTypeArgumentsOfContainer(ISymbol symbol)
        => symbol.ContainingType is { IsGenericType: true, IsTupleType: false } container ? $" in {Describe(container)}" : string.Empty;

    string DescribeDeclaration(ISymbol symbol)
    {
        var definition = SymbolIdentity.Normalize(symbol);
        var location = SymbolIdentity.PreferredSourceLocation(solution, definition);
        if (location is null || SymbolIdentity.RegularDocumentId(solution, location.SourceTree) is not { } document)
        {
            return SymbolIdentity.Describe(solution, symbol);
        }

        // The compiler declares several members at the name of a type, such as a record's equality members, so their signatures tell them apart.
        var signature = definition is IMethodSymbol { IsImplicitlyDeclared: true, AssociatedSymbol: null, ContainingType: { } container } implicitMethod && container.Locations.Contains(location)
            ? $"{implicitMethod.MetadataName}({string.Join(',', implicitMethod.Parameters.Select(parameter => Describe(parameter.Type)))})"
            : string.Empty;
        var kind = definition is IMethodSymbol method ? method.MethodKind.ToString() : definition.Kind.ToString();
        return mapDeclaration(document, location.SourceSpan.Start) is { } mapped
            ? $"{kind}:{mapped.Document.Id}:{mapped.Start}{signature}"
            : $"gone:{definition}";
    }

    string DescribeConstant(IOperation operation) => operation.ConstantValue switch
    {
        _ when !compareOtherConstants && (!compareStrings || operation.Type?.SpecialType != SpecialType.System_String) => "not compared",
        { HasValue: false } => "not constant",
        { Value: string } when !compareStrings => "constant string",
        { Value: double number } => BitConverter.DoubleToInt64Bits(number).ToString(System.Globalization.CultureInfo.InvariantCulture),
        { Value: float number } => BitConverter.SingleToInt32Bits(number).ToString(System.Globalization.CultureInfo.InvariantCulture),
        { Value: var value } => $"{value?.GetType().Name}:{value}",
    };

    string DescribeChoices(IOperation operation) => operation switch
    {
        ILocalReferenceOperation local => Describe(local.Local),
        IMethodReferenceOperation method => $"{Describe(method.Method)} virtual {method.IsVirtual}",
        IMemberReferenceOperation member => Describe(member.Member),
        IParameterReferenceOperation parameter => Describe(parameter.Parameter),
        IInvocationOperation invocation => $"{Describe(invocation.TargetMethod)} virtual {invocation.IsVirtual} constrained {Describe(invocation.ConstrainedToType)}",
        IObjectCreationOperation creation => Describe(creation.Constructor),
        IConversionOperation conversion => $"{DescribeConversion(conversion)} checked {conversion.IsChecked} try {conversion.IsTryCast}",
        IUnaryOperation unary => $"{unary.OperatorKind} {Describe(unary.OperatorMethod)} checked {unary.IsChecked} lifted {unary.IsLifted}",
        IBinaryOperation binary => $"{binary.OperatorKind} {Describe(binary.OperatorMethod)} checked {binary.IsChecked} lifted {binary.IsLifted}",
        ICompoundAssignmentOperation compound => $"{compound.OperatorKind} {Describe(compound.OperatorMethod)} checked {compound.IsChecked} lifted {compound.IsLifted} {Describe(compound.InConversion.MethodSymbol)} {Describe(compound.OutConversion.MethodSymbol)}",
        IIncrementOrDecrementOperation increment => $"{Describe(increment.OperatorMethod)} checked {increment.IsChecked} postfix {increment.IsPostfix}",
        IArgumentOperation argument => $"{argument.ArgumentKind} {argument.Parameter?.Ordinal} {argument.Parameter?.RefKind}",
        ITypeOfOperation typeOf => Describe(typeOf.TypeOperand),
        ISizeOfOperation sizeOf => Describe(sizeOf.TypeOperand),
        IIsTypeOperation isType => Describe(isType.TypeOperand),
        IRecursivePatternOperation pattern => $"{Describe(pattern.DeconstructSymbol)} {Describe(pattern.MatchedType)}",
        IDeclarationPatternOperation pattern => Describe(pattern.MatchedType),
        ITypePatternOperation pattern => Describe(pattern.MatchedType),
        IListPatternOperation pattern => $"{Describe(pattern.LengthSymbol)} {Describe(pattern.IndexerSymbol)}",
        ISlicePatternOperation pattern => Describe(pattern.SliceSymbol),
        IImplicitIndexerReferenceOperation indexer => $"{Describe(indexer.LengthSymbol)} {Describe(indexer.IndexerSymbol)}",
        ICollectionExpressionOperation collection => Describe(collection.ConstructMethod),
        IForEachLoopOperation { Syntax: CommonForEachStatementSyntax loop } => DescribeLoop(operation.SemanticModel!.GetForEachStatementInfo(loop)),
        IAwaitOperation { Syntax: AwaitExpressionSyntax awaited } => DescribeAwait(operation.SemanticModel!.GetAwaitExpressionInfo(awaited)),
        IDeconstructionAssignmentOperation { Syntax: AssignmentExpressionSyntax assignment } => DescribeDeconstruction(operation.SemanticModel!.GetDeconstructionInfo(assignment)),
        IBranchOperation branch => branch.BranchKind.ToString(),
        _ => string.Empty,
    };

    string DescribeConversion(IConversionOperation operation)
    {
        var conversion = operation.GetConversion();
        return $"{conversion} {Describe(conversion.MethodSymbol)} {Describe(conversion.ConstrainedToType)}";
    }

    string DescribeLoop(ForEachStatementInfo loop)
        => string.Join(' ', new ISymbol?[] { loop.GetEnumeratorMethod, loop.MoveNextMethod, loop.CurrentProperty, loop.DisposeMethod, loop.ElementConversion.MethodSymbol, loop.CurrentConversion.MethodSymbol }.Select(Describe));

    string DescribeAwait(AwaitExpressionInfo awaited)
        => string.Join(' ', new ISymbol?[] { awaited.GetAwaiterMethod, awaited.IsCompletedProperty, awaited.GetResultMethod }.Select(Describe));

    string DescribeDeconstruction(DeconstructionInfo deconstruction)
        => $"{Describe(deconstruction.Method)} {Describe(deconstruction.Conversion?.MethodSymbol)} ({string.Join(", ", deconstruction.Nested.Select(DescribeDeconstruction))})";
}
