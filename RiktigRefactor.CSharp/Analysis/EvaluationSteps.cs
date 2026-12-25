using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Lists everything that a statement evaluates before one of its expressions, from Roslyn's operations, which also have what the code does not say, such as conversions and the array of a `params` parameter.
/// What the compiler does without an operation, such as making the left operand of a concatenation into text, is added here.
/// An operation that is not in <see cref="ReviewedOperations.OrderingOperands"/>, or whose details are not known to keep that order, has no list.
/// </summary>
public static class EvaluationSteps
{
    /// <summary>What happens to the value of a step before the expression is evaluated.</summary>
    public enum Kind
    {
        /// <summary>It is only evaluated.</summary>
        Evaluated,

        /// <summary>It has been evaluated, and is made into text.</summary>
        MadeIntoText,
    }

    /// <summary>What <paramref name="parent"/> evaluates before its operand <paramref name="operand"/>, or null if that is not known.</summary>
    /// <param name="moved">The code that would run before these steps, or after them, instead of the other way round.</param>
    public static IReadOnlyList<Step>? Before(IOperation parent, IOperation operand, IOperation moved)
        => ReviewedOperations.OrderingOperands.ContainsKey(parent.Kind) ? FindBefore(parent, operand, moved) : null;

    static IReadOnlyList<Step>? FindBefore(IOperation parent, IOperation operand, IOperation moved) => parent switch
    {
        IConditionalOperation conditional => OnlyIf(conditional.Condition == operand),
        ISwitchOperation choice => OnlyIf(choice.Value == operand),
        ISwitchExpressionOperation choice => OnlyIf(choice.Value == operand),
        IForEachLoopOperation loop => OnlyIf(loop.Collection == operand),
        ILoopOperation => null,
        ILockOperation lockOperation => OnlyIf(lockOperation.LockedValue == operand),
        IUsingOperation usingOperation => OnlyIf(usingOperation.Resources == operand),
        IIsPatternOperation test => OnlyIf(test.Value == operand),
        ICoalesceOperation coalesce => OnlyIf(coalesce.Value == operand),
        IConditionalAccessOperation access => OnlyIf(access.Operation == operand),
        IInterpolationOperation interpolation => OnlyIf(interpolation.Expression == operand),
        IVariableDeclarationGroupOperation or IVariableDeclarationOperation or IVariableDeclaratorOperation => OnlyIf(parent.ChildOperations.First() == operand),
        IInvocationOperation call => call.Instance == operand ? [] : Join(Receiver(call.Instance, call.TargetMethod), ArgumentsBefore(call.Arguments, operand)),
        IPropertyReferenceOperation property => property.Instance == operand ? [] : Join(Receiver(property.Instance, property.Property), ArgumentsBefore(property.Arguments, operand)),
        IObjectCreationOperation creation => creation.Arguments.Contains(operand) ? ArgumentsBefore(creation.Arguments, operand) : null,
        IArrayElementReferenceOperation element => element.ArrayReference == operand ? [] : [new Step(element.ArrayReference), .. ValuesBefore(element.Indices, operand)],
        IArrayCreationOperation creation => ValuesBefore(creation.DimensionSizes, operand),
        IArrayInitializerOperation initializer => ValuesBefore(initializer.ElementValues, operand),
        ICollectionExpressionOperation collection => IsMadeByCompiler(collection) ? ValuesBefore(collection.Elements, operand) : null,
        IBinaryOperation binary => BeforeOperandOf(binary, operand),
        ITupleOperation tuple => tuple.Elements[0] == operand || !IsConvertedOrTakenApart(tuple) ? ValuesBefore(tuple.Elements, operand) : null,
        IInterpolatedStringOperation text => [.. text.Parts.TakeWhile(part => part != operand).OfType<IInterpolationOperation>().SelectMany(hole => Text(hole.Expression))],
        ISimpleAssignmentOperation { IsRef: true } => null,
        ISimpleAssignmentOperation assignment => assignment.Target == operand ? [] : Location(assignment.Target, moved),
        ICompoundAssignmentOperation assignment => BeforeOperandOf(assignment, operand),
        IEventAssignmentOperation { EventReference: IEventReferenceOperation reference } assignment => assignment.HandlerValue == operand ? Receiver(reference.Instance, reference.Event) : null,
        IDeconstructionAssignmentOperation assignment => OnlyIf(assignment.Value == operand && IsFoundWithoutFailing(assignment.Target)),

        // The kinds of which only one operand is in the list.
        _ => OnlyIf(parent.ChildOperations.Count == 1),
    };

    static IReadOnlyList<Step>? OnlyIf(bool isFirst) => isFirst ? [] : null;

    static IReadOnlyList<Step>? Join(params IReadOnlyList<Step>?[] parts) => parts.Any(part => part is null) ? null : [.. parts.SelectMany(part => part!)];

    static IReadOnlyList<Step> ValuesBefore(IEnumerable<IOperation> values, IOperation operand) => [.. values.TakeWhile(value => value != operand).Select(value => new Step(value))];

    static IReadOnlyList<Step> Text(IOperation value) => [new Step(value), new Step(value, Kind.MadeIntoText)];

    /// <summary>What a `ref` or `out` argument needs to be found comes before the next argument, but its value may be read later. For `in`, the compiler may pass a copy.</summary>
    static IReadOnlyList<Step> ArgumentsBefore(IEnumerable<IArgumentOperation> arguments, IOperation operand)
        => [.. arguments
            .TakeWhile(argument => argument != operand)
            .Where(argument => !(argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out && IsVariableOfFunction(argument.Value)))
            .Select(argument => new Step(argument.Value))];

    /// <summary>
    /// A call reads its receiver before the arguments, except where the compiler passes a reference to the variable itself, which the member then finds as the arguments left it.
    /// Reading a variable that the arguments can't change is the same in both cases, so only what the member finds changed there needs the exception.
    /// </summary>
    static IReadOnlyList<Step> Receiver(IOperation? instance, ISymbol member)
        => instance is null || IsPassedByReference(instance, member) ? [] : [new Step(instance)];

    /// <summary>
    /// Follows how the compiler emits a call on a struct (<c>EmitInstanceCallExpression</c> and <c>HasHome</c> in Roslyn's code generator).
    /// A member of the struct itself gets a reference to the variable, and so does an override of a virtual member of its base types; any other inherited member gets the struct in a box.
    /// The reference is to a copy where the member may write and the variable is readonly.
    /// </summary>
    static bool IsPassedByReference(IOperation instance, ISymbol member)
    {
        if (instance.Type is not { IsValueType: true, TypeKind: not TypeKind.TypeParameter })
        {
            return false;
        }

        if (member.ContainingType?.ExtensionParameter is { } extended)
        {
            return extended.RefKind == RefKind.Ref && IsWritableVariable(instance);
        }

        // `base.Equals` is not here, since `base` has the type `ValueType`.
        var isBoxed = member.ContainingType is not { IsValueType: true } && member is not { IsVirtual: true } and not { IsOverride: true };
        return !isBoxed && (IsWritableVariable(instance) || (IsReadOnlyMember(member) && IsVariableOfFunction(instance)));
    }

    static bool IsReadOnlyMember(ISymbol member) => member.ContainingType is { IsReadOnly: true, IsValueType: true } || member switch
    {
        IMethodSymbol method => method.IsReadOnly,
        IPropertySymbol property => property.GetMethod is not { IsReadOnly: false } && property.SetMethod is not { IsReadOnly: false },
        _ => false,
    };

    /// <summary>
    /// True for a variable, or a part of a struct in one, that the compiler lets a member write.
    /// The variables of `foreach` and `using` can't be assigned, but are not copied. A readonly field is writable in a constructor only, which is not worth telling apart.
    /// </summary>
    static bool IsWritableVariable(IOperation operation) => operation switch
    {
        ILocalReferenceOperation { Local.IsRef: false } or IParameterReferenceOperation { Parameter.RefKind: RefKind.None } => true,
        IInstanceReferenceOperation => IsThis(operation) && operation.SemanticModel?.GetEnclosingSymbol(operation.Syntax.SpanStart) is IMethodSymbol { IsReadOnly: false, ContainingType.IsReadOnly: false },
        IFieldReferenceOperation { Field: { RefKind: RefKind.None, IsReadOnly: false }, Instance: { Type.IsValueType: true } instance } => IsWritableVariable(instance),
        _ => false,
    };

    static bool IsThis(IOperation operation) => operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance, Type.IsValueType: true };

    /// <summary>What finding the target of an assignment evaluates, which comes before the value. The check for null or the bounds, and the write, come after it.</summary>
    static IReadOnlyList<Step>? Location(IOperation target, IOperation moved) => target switch
    {
        IDiscardOperation => [],
        IDeclarationExpressionOperation declaration => Location(declaration.Expression, moved),
        ILocalReferenceOperation { Local.IsRef: false } or IParameterReferenceOperation { Parameter.RefKind: RefKind.None } => [],

        // The value goes to what the reference refers to, which only another `ref` assignment changes.
        ILocalReferenceOperation or IParameterReferenceOperation => OnlyIf(!moved.DescendantsAndSelf().Any(operation => operation is ISimpleAssignmentOperation { IsRef: true })),
        IInstanceReferenceOperation => [],
        IFieldReferenceOperation { Field.RefKind: not RefKind.None } => [new Step(target)],
        IFieldReferenceOperation field => field.Instance is null || (IsVariableOfFunction(field.Instance) && field.Instance.Type is { IsValueType: true }) ? [] : [new Step(field.Instance)],
        IPropertyReferenceOperation { Property.RefKind: not RefKind.None } => [new Step(target)],
        IPropertyReferenceOperation property => Join(Receiver(property.Instance, property.Property), ArgumentsBefore(property.Arguments, moved)),
        IArrayElementReferenceOperation element => [new Step(element.ArrayReference), .. element.Indices.Select(index => new Step(index))],
        IInvocationOperation => [new Step(target)],
        _ => null,
    };

    /// <summary>
    /// A deconstruction makes references to its targets before it evaluates the value, and so checks for null and the bounds first, unlike a simple assignment.
    /// Variables and members of <c>this</c> have no such check.
    /// </summary>
    static bool IsFoundWithoutFailing(IOperation target) => target switch
    {
        ITupleOperation tuple => tuple.Elements.All(IsFoundWithoutFailing),
        IDeclarationExpressionOperation { Expression: ITupleOperation tuple } => IsFoundWithoutFailing(tuple),
        IFieldReferenceOperation { Field.RefKind: RefKind.None, Instance: IInstanceReferenceOperation } => true,
        IPropertyReferenceOperation { Property: { RefKind: RefKind.None, IsIndexer: false }, Instance: IInstanceReferenceOperation } => true,
        _ => IsVariableOfFunction(target),
    };

    /// <summary>True for a variable, or a part of a struct in one, that is found without evaluating anything.</summary>
    static bool IsVariableOfFunction(IOperation operation) => operation switch
    {
        IDiscardOperation or ILocalReferenceOperation { Local.IsRef: false } or IParameterReferenceOperation { Parameter.RefKind: RefKind.None } => true,
        IDeclarationExpressionOperation declaration => IsVariableOfFunction(declaration.Expression),
        IInstanceReferenceOperation => IsThis(operation),
        IFieldReferenceOperation { Field.RefKind: RefKind.None, Instance: { Type.IsValueType: true } instance } => IsVariableOfFunction(instance),
        _ => false,
    };

    static IReadOnlyList<Step>? BeforeOperandOf(IBinaryOperation binary, IOperation operand)
    {
        if (binary.LeftOperand == operand)
        {
            return [];
        }

        if (binary.OperatorKind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr)
        {
            return null;
        }

        return OperationEffects.IsStringConcatenation(binary) ? Text(binary.LeftOperand) : [new Step(binary.LeftOperand)];
    }

    static IReadOnlyList<Step>? BeforeOperandOf(ICompoundAssignmentOperation assignment, IOperation operand)
    {
        if (assignment.Target == operand)
        {
            return [];
        }

        if (assignment.InConversion.IsUserDefined)
        {
            return null;
        }

        var isConcatenation = assignment is { OperatorKind: BinaryOperatorKind.Add, Target.Type.SpecialType: SpecialType.System_String } or { OperatorKind: BinaryOperatorKind.Add, Value.Type.SpecialType: SpecialType.System_String };
        return isConcatenation ? Text(assignment.Target) : [new Step(assignment.Target)];
    }

    /// <summary>
    /// True for a tuple whose elements are converted to those of another tuple type, or assigned to variables.
    /// Roslyn tells only that the tuple is, and not what is done to each element, nor when.
    /// </summary>
    static bool IsConvertedOrTakenApart(ITupleOperation tuple)
        => !SymbolEqualityComparer.Default.Equals(tuple.Type, tuple.NaturalType)
            || tuple.Parent is ITupleOperation or ITupleBinaryOperation or IDeconstructionAssignmentOperation
            || (tuple.Parent is IConversionOperation conversion && !(conversion.GetConversion().IsIdentity && conversion.Parent is not IDeconstructionAssignmentOperation));

    /// <summary>An array, a span or an interface is made without calling anything of the program: `CollectionBuilder` and constructors with `Add` are for other types.</summary>
    static bool IsMadeByCompiler(ICollectionExpressionOperation collection)
        => collection.ConstructMethod is null
            && (collection.Type is { TypeKind: TypeKind.Array }
                || (collection.Type is { TypeKind: TypeKind.Interface, ContainingNamespace: var home } && home.ToDisplayString() is "System.Collections.Generic" or "System.Collections")
                || (collection.Type is { IsRefLikeType: true, MetadataName: "Span`1" or "ReadOnlySpan`1" } span && span.ContainingNamespace.ToDisplayString() == "System"));

    /// <param name="Value">The operation that is evaluated.</param>
    /// <param name="What">What happens to its value.</param>
    public record Step(IOperation Value, Kind What = Kind.Evaluated);
}
