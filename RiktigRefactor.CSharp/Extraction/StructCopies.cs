using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Decides whether a use of a variable only reads it, so that a copy of the variable does as well.
/// Members of a mutable struct can change the variable they are called on, and the compiler also calls members that the code doesn't name, for patterns, indices and `foreach`.
/// Data flow analysis doesn't count those as writes, so only uses that are known to read the value are accepted.
/// </summary>
public static class StructCopies
{
    /// <param name="reference">A reference to a local, a parameter or a field.</param>
    public static bool OnlyReads(IOperation reference)
    {
        // Elements and members of an object are not copied, so references to them still work.
        if (reference.Type is { IsReferenceType: true } && reference.Parent is IArrayElementReferenceOperation or IMemberReferenceOperation)
        {
            return true;
        }

        if (MakesReference(reference))
        {
            return false;
        }

        if (!IsMutableValueType(reference.Type))
        {
            return true;
        }

        var part = reference;
        while (part.Parent is IFieldReferenceOperation field && field.Instance == part)
        {
            part = field;
            if (!IsMutableValueType(field.Type))
            {
                return !IsAssigned(field) && !MakesReference(field);
            }
        }

        return !IsAssigned(part) && !MakesReference(part) && TakesValue(part);
    }

    /// <param name="reference">A reference to a local, a parameter or a field.</param>
    /// <returns>True if the use may assign the variable or a part of it, or change it through one of its members.</returns>
    public static bool MayWrite(IOperation reference)
        => IsAssigned(reference)
            || (reference.Parent is ITupleOperation tuple && tuple.Parent is IDeconstructionAssignmentOperation deconstruction && deconstruction.Target == tuple)
            || !OnlyReads(reference);

    /// <summary>The uses that copy the value, or call only members that can't change it.</summary>
    static bool TakesValue(IOperation value) => value.Parent switch
    {
        IInvocationOperation invocation => invocation.Instance != value || invocation.TargetMethod.IsReadOnly,
        IPropertyReferenceOperation property => property.Instance != value || IsReadOnly(property.Property),
        IArgumentOperation argument => argument.Parameter?.RefKind is RefKind.None or RefKind.In or RefKind.RefReadOnlyParameter,
        IIsPatternOperation pattern => ReadsOnly(pattern.Pattern),
        ISwitchOperation switchStatement => switchStatement.Cases.SelectMany(section => section.Clauses).OfType<IPatternCaseClauseOperation>().All(clause => ReadsOnly(clause.Pattern)),
        ISwitchExpressionOperation switchExpression => switchExpression.Value != value || switchExpression.Arms.All(arm => ReadsOnly(arm.Pattern)),
        IForEachLoopOperation loop => EnumeratingOnlyReads(loop),
        IConversionOperation { Parent: IForEachLoopOperation loop } => EnumeratingOnlyReads(loop),
        IDeconstructionAssignmentOperation => value.Type is { IsTupleType: true },
        IConversionOperation or IDelegateCreationOperation or IMethodReferenceOperation => true,
        IAssignmentOperation or ISymbolInitializerOperation or IArrayInitializerOperation or ITupleOperation or ICollectionExpressionOperation or IWithOperation => true,
        IUnaryOperation or IBinaryOperation or ITupleBinaryOperation or ICoalesceOperation or IIsTypeOperation => true,
        IReturnOperation or IConditionalOperation or ISwitchExpressionArmOperation or IInterpolationOperation or IExpressionStatementOperation => true,
        _ => false,
    };

    static bool EnumeratingOnlyReads(IForEachLoopOperation loop)
        => loop.Syntax is CommonForEachStatementSyntax syntax
            && loop.SemanticModel!.GetForEachStatementInfo(syntax).GetEnumeratorMethod is { } getEnumerator
            && (getEnumerator.IsReadOnly || getEnumerator.IsExtensionMethod);

    static bool ReadsOnly(IPatternOperation pattern)
        => pattern.DescendantsAndSelf().All(part => part switch
        {
            IListPatternOperation => false,
            IRecursivePatternOperation recursive => recursive.DeconstructSymbol is null or IMethodSymbol { IsReadOnly: true } or IMethodSymbol { IsStatic: true, Parameters: [{ RefKind: not RefKind.Ref }, ..] } || recursive.InputType.IsReferenceType,
            IPropertyReferenceOperation property => IsReadOnly(property.Property),
            _ => true,
        });

    /// <summary>True if the variable itself, not its value, is used: a <c>ref</c> local, return or expression.</summary>
    static bool MakesReference(IOperation operation)
        => operation.Syntax.AncestorsAndSelf().TakeWhile(node => node is ExpressionSyntax).Any(node => node is RefExpressionSyntax);

    static bool IsAssigned(IOperation operation) => operation.Parent switch
    {
        IAssignmentOperation assignment => assignment.Target == operation,
        IIncrementOrDecrementOperation => true,
        IArgumentOperation argument => argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out,
        _ => false,
    };

    /// <summary>A property of an interface may belong to a struct, when the variable's type is a type parameter.</summary>
    static bool IsReadOnly(IPropertySymbol property)
        => property.ContainingType.TypeKind == TypeKind.Class || ((property.GetMethod?.IsReadOnly ?? true) && (property.SetMethod?.IsReadOnly ?? true));

    /// <summary>A nullable value's own members only read it, and its value is copied before anything uses it.</summary>
    static bool IsMutableValueType(ITypeSymbol? type) => type switch
    {
        null => false,
        ITypeParameterSymbol typeParameter => !typeParameter.IsReferenceType,
        _ => type.IsValueType && !type.IsReadOnly && type.TypeKind != TypeKind.Enum && type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T,
    };
}
