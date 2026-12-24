using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds the members that get a reference to a variable, although the code says neither <c>ref</c> nor <c>in</c> nor calls anything by name:
/// user-defined operators and conversions with an <c>in</c> parameter, and the members that patterns, deconstruction and <c>foreach</c> find in extensions whose receiver is a reference.
/// </summary>
public static class UnwrittenReferences
{
    public static bool MayPassReference(IOperation use) => MembersThatGetReference(use).Any();

    /// <summary>True if a member gets a reference that it can write through, because it is a <c>ref</c>.</summary>
    public static bool MayPassWritableReference(IOperation use) => MembersThatGetReference(use).Any(member => ReferencesTakenBy(member).Any(parameter => parameter.RefKind == RefKind.Ref));

    /// <param name="use">A read of a variable, or of a part of one.</param>
    public static IEnumerable<ISymbol> MembersThatGetReference(IOperation use) => use.Parent switch
    {
        IConversionOperation conversion => conversion.GetConversion().IsIdentity ? MembersThatGetReference(conversion) : TakingReference(conversion.OperatorMethod),
        ITupleOperation tuple => MembersThatGetReference(tuple),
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

    static IEnumerable<ISymbol> MembersOf(IPatternOperation pattern) => pattern.DescendantsAndSelf().SelectMany(part => part switch
    {
        IRecursivePatternOperation recursive => TakingReference(recursive.DeconstructSymbol),
        IPropertyReferenceOperation property => TakingReference(property.Property),
        IListPatternOperation list => TakingReference(list.LengthSymbol, list.IndexerSymbol),
        ISlicePatternOperation slice => TakingReference(slice.SliceSymbol),
        _ => [],
    });

    static IEnumerable<ISymbol> TakingReference(params ISymbol?[] members)
        => members.OfType<ISymbol>().Where(member => ReferencesTakenBy(member).Any());

    static IEnumerable<IParameterSymbol> ReferencesTakenBy(ISymbol member)
        => (member is IMethodSymbol method ? (method.ReducedFrom ?? method).Parameters : [])
            .Append(member.ContainingType?.ExtensionParameter)
            .OfType<IParameterSymbol>()
            .Where(parameter => parameter.RefKind is RefKind.In or RefKind.Ref or RefKind.RefReadOnlyParameter);
}
