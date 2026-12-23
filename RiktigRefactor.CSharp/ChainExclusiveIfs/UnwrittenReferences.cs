using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.ChainExclusiveIfs;

/// <summary>
/// Finds the uses of a variable that pass a reference to it, although the code says neither <c>ref</c> nor <c>in</c> nor calls anything by name:
/// user-defined operators and conversions with an <c>in</c> parameter, and the members that patterns, deconstruction and <c>foreach</c> find in extensions whose receiver is a reference.
/// </summary>
public static class UnwrittenReferences
{
    public static bool MayPassReference(SemanticModel model, IOperation use) => use.Parent switch
    {
        IConversionOperation conversion => TakesReference(conversion.OperatorMethod) || (conversion.GetConversion().IsIdentity && MayPassReference(model, conversion)),
        ITupleOperation tuple => MayPassReference(model, tuple),
        ICoalesceOperation coalesce => TakesReference(coalesce.ValueConversion.MethodSymbol),
        IBinaryOperation binary => TakesReference(binary.OperatorMethod),
        IUnaryOperation unary => TakesReference(unary.OperatorMethod),
        ICompoundAssignmentOperation assignment => TakesReference(assignment.OperatorMethod) || TakesReference(assignment.InConversion.MethodSymbol),
        IIncrementOrDecrementOperation increment => TakesReference(increment.OperatorMethod),
        IIsPatternOperation test => HasMemberThatTakesReference(test.Pattern),
        ISwitchOperation choice => choice.Cases.SelectMany(section => section.Clauses).OfType<IPatternCaseClauseOperation>().Any(clause => HasMemberThatTakesReference(clause.Pattern)),
        ISwitchExpressionOperation choice => choice.Arms.Any(arm => HasMemberThatTakesReference(arm.Pattern)),
        IForEachLoopOperation { Syntax: CommonForEachStatementSyntax loop } => TakesReference(model.GetForEachStatementInfo(loop).GetEnumeratorMethod),
        IDeconstructionAssignmentOperation { Syntax: AssignmentExpressionSyntax assignment } => TakesReference(model.GetDeconstructionInfo(assignment).Method),
        _ => false,
    };

    static bool HasMemberThatTakesReference(IPatternOperation pattern) => pattern.DescendantsAndSelf().Any(part => part switch
    {
        IRecursivePatternOperation recursive => TakesReference(recursive.DeconstructSymbol),
        IPropertyReferenceOperation property => TakesReference(property.Property),
        IListPatternOperation list => TakesReference(list.LengthSymbol) || TakesReference(list.IndexerSymbol),
        ISlicePatternOperation slice => TakesReference(slice.SliceSymbol),
        _ => false,
    });

    static bool TakesReference(ISymbol? member)
        => member is not null
            && (IsReference(member.ContainingType?.ExtensionParameter)
                || (member is IMethodSymbol method && (method.ReducedFrom ?? method).Parameters.Any(IsReference)));

    static bool IsReference(IParameterSymbol? parameter) => parameter?.RefKind is RefKind.In or RefKind.Ref or RefKind.RefReadOnlyParameter;
}
