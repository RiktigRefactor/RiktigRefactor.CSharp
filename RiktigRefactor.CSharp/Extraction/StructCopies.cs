using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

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

        if (PassesVariableItself(reference))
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
                return !IsAssigned(field) && !PassesVariableItself(field);
            }
        }

        return !IsAssigned(part) && !PassesVariableItself(part) && TakesValue(part);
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
        IIsPatternOperation or IIsTypeOperation or ISwitchOperation or ISwitchExpressionOperation when MayChangeWhenMatched(value.Type) => false,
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
            IPatternOperation matched when MayChangeWhenMatched(matched.InputType) => false,
            IRecursivePatternOperation recursive => recursive.DeconstructSymbol is null or IMethodSymbol { IsReadOnly: true } or IMethodSymbol { IsStatic: true, Parameters: [{ RefKind: not RefKind.Ref }, ..] } || recursive.InputType.IsReferenceType,
            IPropertyReferenceOperation property => IsReadOnly(property.Property),
            _ => true,
        });

    /// <summary>A pattern looks at the value in a union by calling members that the union may declare itself.</summary>
    static bool MayChangeWhenMatched(ITypeSymbol? type)
        => type is { IsValueType: true, IsReadOnly: false }
            && type.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.UnionAttribute")
            && type.GetMembers().OfType<IMethodSymbol>().Any(member => member is { IsStatic: false, IsReadOnly: false, Name: "get_Value" or "get_HasValue" or "TryGetValue" });

    /// <summary>True if the use gets the variable, and not a copy of its value, also when its type can't be changed.</summary>
    static bool PassesVariableItself(IOperation variable)
        => MakesReference(variable) || IsReferenceReceiver(variable) || IsNullableThatCallsItsValue(variable) || UnwrittenReferences.MayPassWritableReference(variable);

    /// <summary>The members of an `extension(ref int number)` block get a reference to the variable they are called on, which data flow analysis doesn't count as a write.</summary>
    static bool IsReferenceReceiver(IOperation variable)
    {
        ISymbol? member = variable.Parent switch
        {
            IInvocationOperation invocation when invocation.Instance == variable => invocation.TargetMethod,
            IPropertyReferenceOperation property when property.Instance == variable => property.Property,
            _ => null,
        };
        return member?.ContainingType?.ExtensionParameter is { RefKind: RefKind.Ref };
    }

    /// <summary>These methods of a nullable value call the same method of the value in it, in place.</summary>
    static bool IsNullableThatCallsItsValue(IOperation variable)
        => variable.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            && IsMutableValueType(nullable.TypeArguments[0])
            && variable.Parent is IInvocationOperation { TargetMethod.Name: nameof(ToString) or nameof(Equals) or nameof(GetHashCode) } invocation
            && invocation.Instance == variable;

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

    /// <summary>A nullable value is copied before anything uses it, except by <see cref="IsNullableThatCallsItsValue"/>.</summary>
    static bool IsMutableValueType(ITypeSymbol? type) => type switch
    {
        null => false,
        ITypeParameterSymbol typeParameter => !typeParameter.IsReferenceType,
        _ => type.IsValueType && !type.IsReadOnly && type.TypeKind != TypeKind.Enum && type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T,
    };
}
