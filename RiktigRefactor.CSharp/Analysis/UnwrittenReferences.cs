using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds the members that get a reference to a variable, although the code says neither <c>ref</c> nor <c>in</c> nor calls anything by name:
/// user-defined operators and conversions with an <c>in</c> parameter, the <c>Add</c> of a collection expression, and the members that patterns, deconstruction and <c>foreach</c> find in extensions whose receiver is a reference.
/// </summary>
public static class UnwrittenReferences
{
    public static bool MayPassReference(IOperation use) => MembersThatGetReference(use).Any();

    /// <summary>True if a member gets a reference that it can write through, because it is a <c>ref</c>.</summary>
    public static bool MayPassWritableReference(IOperation use) => MembersThatGetReference(use).Any(member => ReferencesTakenBy(member).Any(parameter => parameter.RefKind == RefKind.Ref));

    /// <summary>
    /// True if a member gets the variable itself, and not a copy of its value, at a place that does not say so:
    /// an argument without <c>in</c> or <c>ref</c>, the receiver of an extension that takes a reference, or a value that a member with arguments is called on, which reads the variable after them.
    /// A copy of the variable in its place would not show what is written to the variable meanwhile, or would get what is written to it.
    /// </summary>
    public static bool PassesVariable(IOperation use) => MayPassReference(use) || use.Parent switch
    {
        IConversionOperation conversion => conversion.GetConversion().IsIdentity && PassesVariable(conversion),
        IArgumentOperation argument => argument.Parameter?.RefKind is not (null or RefKind.None),
        IInvocationOperation invocation => invocation.Instance == use && (IsPassedByReference(invocation.TargetMethod) || (use.Type is { IsReferenceType: false } && invocation.Arguments.Length > 0)),
        IPropertyReferenceOperation property => property.Instance == use && (IsPassedByReference(property.Property) || (use.Type is { IsReferenceType: false } && property.Arguments.Length > 0)),
        _ => false,
    };

    /// <summary>True if the variable is the receiver of an extension that takes it as <c>ref</c>, and so can write to it.</summary>
    public static bool PassesVariableToWrite(IOperation use) => MayPassWritableReference(use) || use.Parent switch
    {
        IArgumentOperation argument => argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out,
        IInvocationOperation invocation => invocation.Instance == use && ReceiverOf(invocation.TargetMethod) is { RefKind: RefKind.Ref },
        IPropertyReferenceOperation property => property.Instance == use && ReceiverOf(property.Property) is { RefKind: RefKind.Ref },
        _ => false,
    };

    /// <summary>True for what names a place that can be written to, and false for a value that was computed.</summary>
    public static bool IsVariable(IOperation? operation) => operation switch
    {
        ILocalReferenceOperation or IParameterReferenceOperation or IArrayElementReferenceOperation or IInlineArrayAccessOperation => true,
        IFieldReferenceOperation field => !field.Field.IsConst,
        IInvocationOperation invocation => invocation.TargetMethod.ReturnsByRef || invocation.TargetMethod.ReturnsByRefReadonly,
        IPropertyReferenceOperation property => property.Property.ReturnsByRef || property.Property.ReturnsByRefReadonly,
        IConversionOperation conversion => conversion.GetConversion().IsIdentity && IsVariable(conversion.Operand),
        IConditionalOperation { IsRef: true } or null => true,
        _ => operation.Syntax is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PointerIndirectionExpression } or ElementAccessExpressionSyntax,
    };

    /// <param name="use">A read of a variable, or of a part of one.</param>
    public static IEnumerable<ISymbol> MembersThatGetReference(IOperation use) => use.Parent switch
    {
        IConversionOperation conversion => conversion.GetConversion().IsIdentity ? MembersThatGetReference(conversion) : TakingReference(conversion.OperatorMethod),
        ITupleOperation tuple => MembersThatGetReference(tuple),
        ICollectionExpressionOperation collection => TakingReference([.. AddMethods(collection)]),
        ICoalesceOperation coalesce => TakingReference(coalesce.ValueConversion.MethodSymbol),
        IBinaryOperation binary => TakingReference(binary.OperatorMethod),
        IUnaryOperation unary => TakingReference(unary.OperatorMethod),
        ICompoundAssignmentOperation assignment => TakingReference(assignment.OperatorMethod, assignment.InConversion.MethodSymbol),
        IIncrementOrDecrementOperation increment => TakingReference(increment.OperatorMethod),
        IIsPatternOperation test => MembersOf(test.Pattern),
        ISwitchOperation choice => choice.Cases.SelectMany(section => section.Clauses).OfType<IPatternCaseClauseOperation>().SelectMany(clause => MembersOf(clause.Pattern)),
        ISwitchExpressionOperation choice => choice.Arms.SelectMany(arm => MembersOf(arm.Pattern)),
        IForEachLoopOperation { Syntax: CommonForEachStatementSyntax syntax } loop => TakingReference(loop.SemanticModel!.GetForEachStatementInfo(syntax).GetEnumeratorMethod),
        IDeconstructionAssignmentOperation { Syntax: AssignmentExpressionSyntax syntax } assignment => TakingReference(assignment.SemanticModel!.GetDeconstructionInfo(syntax).Method),
        _ => [],
    };

    /// <summary>The methods that a collection expression may pass an element to. The compiler does not say which it chose, so all with the name count.</summary>
    static IEnumerable<ISymbol> AddMethods(ICollectionExpressionOperation collection)
        => collection.Type is { TypeKind: TypeKind.Class or TypeKind.Struct or TypeKind.TypeParameter } type
            ? collection.SemanticModel!.LookupSymbols(collection.Syntax.SpanStart, type, "Add", includeReducedExtensionMethods: true)
            : [];

    static IEnumerable<ISymbol> MembersOf(IPatternOperation pattern) => pattern.DescendantsAndSelf().SelectMany(part => part switch
    {
        IRecursivePatternOperation recursive => TakingReference(recursive.DeconstructSymbol),
        IPropertyReferenceOperation property => TakingReference(property.Property),
        IListPatternOperation list => TakingReference(list.LengthSymbol, list.IndexerSymbol),
        ISlicePatternOperation slice => TakingReference(slice.SliceSymbol),
        _ => [],
    });

    static bool IsPassedByReference(ISymbol member) => ReceiverOf(member) is { RefKind: not RefKind.None };

    static IParameterSymbol? ReceiverOf(ISymbol member) => member.ContainingType?.ExtensionParameter;

    static IEnumerable<ISymbol> TakingReference(params ISymbol?[] members)
        => members.OfType<ISymbol>().Where(member => ReferencesTakenBy(member).Any());

    static IEnumerable<IParameterSymbol> ReferencesTakenBy(ISymbol member)
        => (member is IMethodSymbol method ? (method.ReducedFrom ?? method).Parameters : [])
            .Append(member.ContainingType?.ExtensionParameter)
            .OfType<IParameterSymbol>()
            .Where(parameter => parameter.RefKind is RefKind.In or RefKind.Ref or RefKind.RefReadOnlyParameter);
}
