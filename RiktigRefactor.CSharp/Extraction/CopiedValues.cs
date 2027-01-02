using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Decides whether a use of a variable of a struct type copies its value or a part of it, or calls only members that keep no reference to it.
/// The compiler also passes variables by reference without saying so, to operators, patterns, loops and collection expressions, so only uses that are known not to do that are accepted.
/// </summary>
/// <param name="mayKeepReceiver">Whether a method may keep a reference to the struct that it is called on.</param>
public class CopiedValues(Func<IMethodSymbol, bool> mayKeepReceiver)
{
    /// <param name="value">A reference to a variable, or to a field of one.</param>
    public bool IsCopied(IOperation value) => !IsReferenced(value) && value.Parent switch
    {
        IFieldReferenceOperation field => IsObject(value) || (!field.Field.IsFixedSizeBuffer && IsCopied(field)),
        IPropertyReferenceOperation property => IsObject(value) || (property.Instance == value && !property.Property.ReturnsByRef && !property.Property.ReturnsByRefReadonly && !MayCallUnknownStruct(property.Property, value.Type) && KeepNoReceiver(property.Property.GetMethod, property.Property.SetMethod)),
        IInvocationOperation invocation => IsObject(value) || (invocation.Instance == value && !invocation.TargetMethod.ReturnsByRef && !invocation.TargetMethod.ReturnsByRefReadonly && !MayCallUnknownStruct(invocation.TargetMethod, value.Type) && KeepNoReceiver(invocation.TargetMethod)),
        IArgumentOperation argument => argument.Parameter is { RefKind: RefKind.None },
        IConversionOperation conversion => conversion.GetConversion().IsIdentity ? IsCopied(conversion) : conversion.Type is { IsRefLikeType: false } && TakesValues(conversion.OperatorMethod),
        ITupleOperation tuple => IsCopied(tuple),
        IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } binary => binary.OperatorMethod is null,
        IBinaryOperation binary => TakesValues(binary.OperatorMethod),
        IUnaryOperation unary => TakesValues(unary.OperatorMethod),
        ICompoundAssignmentOperation assignment => assignment.Target == value
            ? ReturnsNewValue(assignment.OperatorMethod) && TakesValues(assignment.InConversion.MethodSymbol)
            : TakesValues(assignment.OperatorMethod),
        IIncrementOrDecrementOperation increment => ReturnsNewValue(increment.OperatorMethod),
        ICollectionExpressionOperation collection => collection.Type is { IsRefLikeType: false } && !UnwrittenReferences.MayPassReference(value),
        ICoalesceOperation coalesce => coalesce.ValueConversion.MethodSymbol is null,
        IIsPatternOperation test => IsObject(value) || CallsNoMember(test.Pattern),
        ISwitchOperation choice => IsObject(value) || choice.Cases.SelectMany(section => section.Clauses).OfType<IPatternCaseClauseOperation>().All(clause => CallsNoMember(clause.Pattern)),
        ISwitchExpressionOperation choice => IsObject(value) || choice.Arms.All(arm => CallsNoMember(arm.Pattern)),
        IVariableInitializerOperation or IFieldInitializerOperation or IPropertyInitializerOperation or ISimpleAssignmentOperation or ICoalesceAssignmentOperation or IArrayInitializerOperation or IWithOperation => true,
        IConditionalAccessOperation => value.Type is not ITypeParameterSymbol { IsReferenceType: false },
        IReturnOperation or IConditionalOperation or ISwitchExpressionArmOperation or IInterpolationOperation => true,
        IArrayElementReferenceOperation or IRangeOperation or IIsTypeOperation or IWhileLoopOperation or IForLoopOperation or INameOfOperation => true,
        IForEachLoopOperation or IUsingOperation or ILockOperation or IAwaitOperation or IThrowOperation or IEventReferenceOperation or IMethodReferenceOperation => IsObject(value),
        _ => false,
    };

    /// <summary>True for the operand of a <c>ref</c>, which initializers, assignments, conditional expressions and <c>return</c> can have where they otherwise copy a value.</summary>
    static bool IsReferenced(IOperation value)
        => value.Syntax.Ancestors().TakeWhile(ancestor => ancestor is ExpressionSyntax && ancestor != value.Parent?.Syntax).Any(ancestor => ancestor is RefExpressionSyntax)
            || value.Parent?.Syntax is RefExpressionSyntax;

    static bool IsObject(IOperation value) => value.Type is { IsReferenceType: true };

    /// <summary>A member of an `extension(in Point point)` block gets a reference to its receiver, but is not one of the struct's own.</summary>
    bool KeepNoReceiver(params IMethodSymbol?[] methods)
        => methods.OfType<IMethodSymbol>().All(method => method.ContainingType is { ExtensionParameter: null } && !mayKeepReceiver(method));

    /// <summary>A property of a struct of .NET, such as <c>Nullable&lt;T&gt;.Value</c>, calls no member of the struct that it holds.</summary>
    static bool MayCallUnknownStruct(ISymbol called, ITypeSymbol? type)
        => StructTypes.IsOrHoldsTypeParameter(type) && !(called is IPropertySymbol && type is INamedTypeSymbol && UnsafeCodeReach.IsTrusted(called.ContainingAssembly));

    /// <summary>Only an operator that is not static changes the variable in place.</summary>
    static bool ReturnsNewValue(IMethodSymbol? operatorMethod) => operatorMethod is null || (operatorMethod.IsStatic && TakesValues(operatorMethod));

    static bool TakesValues(IMethodSymbol? operatorMethod) => operatorMethod is null || operatorMethod.Parameters.All(parameter => parameter.RefKind == RefKind.None);

    static bool CallsNoMember(IPatternOperation pattern)
        => pattern.DescendantsAndSelf().OfType<IPatternOperation>().All(part => part is IConstantPatternOperation or IRelationalPatternOperation or IDeclarationPatternOperation or ITypePatternOperation or IDiscardPatternOperation or INegatedPatternOperation or IBinaryPatternOperation);
}
