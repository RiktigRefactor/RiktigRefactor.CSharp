using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>
/// Tells the operations that can't change a field, an element or an object.
/// Listing the ways to change an object never becomes complete, so this lists the few operations that are known not to: reads, computations with the types of the language, control flow, and assignments of local variables.
/// Every call is left out, and so is every write of a member or an element, since another name can lead to the same one.
/// </summary>
public static class HarmlessOperations
{
    /// <param name="operation">What the operation does itself counts, and not what its operands do.</param>
    public static bool Contain(IOperation operation, OperationEffects effects) => operation switch
    {
        IBlockOperation or IExpressionStatementOperation or IReturnOperation { Kind: OperationKind.Return } or IThrowOperation or IEmptyOperation or IBranchOperation or ILabeledOperation => true,
        IVariableDeclarationGroupOperation or IVariableDeclarationOperation or IVariableInitializerOperation => true,
        IVariableDeclaratorOperation declarator => !declarator.Symbol.IsRef,
        IForLoopOperation or IWhileLoopOperation or ITryOperation => true,
        IForEachLoopOperation { Syntax: ForEachStatementSyntax { AwaitKeyword.RawKind: 0 } } loop => IsPlainEnumeration(loop),
        ISwitchOperation choice => IsOfLanguage(choice.Value.Type),
        ISwitchCaseOperation or IDefaultCaseClauseOperation or ISingleValueCaseClauseOperation or IPatternCaseClauseOperation => true,
        IAnonymousFunctionOperation or ILocalFunctionOperation => true,
        ISimpleAssignmentOperation { IsRef: false } assignment => IsLocalVariable(assignment.Target),
        ICompoundAssignmentOperation assignment => IsLocalVariable(assignment.Target) && IsOfLanguage(assignment),
        IIncrementOrDecrementOperation increment => IsLocalVariable(increment.Target) && increment.OperatorMethod is null && IsOfLanguage(increment.Type),
        IConditionalOperation { IsRef: false } => true,
        _ => (effects.WithoutOperands(operation, operation.Syntax) & (Effects.RunsCode | Effects.Unknown)) == 0,
    };

    static bool IsLocalVariable(IOperation target)
        => target is ILocalReferenceOperation { Local.IsRef: false }
            or IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol { MethodKind: not MethodKind.Constructor } } };

    static bool IsOfLanguage(ICompoundAssignmentOperation assignment)
        => assignment is { InConversion.IsUserDefined: false, OutConversion.IsUserDefined: false }
            && OperationEffects.IsOfLanguage(assignment.OperatorMethod)
            && IsOfLanguage(assignment.Target.Type)
            && IsOfLanguage(assignment.Value.Type);

    /// <summary>True for a type whose values nothing can change, and whose operators and conversions run no code of the program.</summary>
    public static bool IsOfLanguage(ITypeSymbol? type)
        => (NullableTypes.ValueTypeIn(type) ?? type) is { } value && (value.TypeKind == TypeKind.Enum || value.SpecialType is >= SpecialType.System_Boolean and <= SpecialType.System_String);

    /// <summary>The compiler goes through an array and a string by index.</summary>
    static bool IsPlainEnumeration(IForEachLoopOperation loop)
    {
        var collection = loop.Collection;
        while (collection is IConversionOperation { IsImplicit: true, OperatorMethod: null } conversion)
        {
            collection = conversion.Operand;
        }

        return collection.Type is { SpecialType: SpecialType.System_String }
            || (collection.Type is IArrayTypeSymbol array && loop.LoopControlVariable is IVariableDeclaratorOperation { Symbol: { IsRef: false, Type: var type } } && SymbolEqualityComparer.Default.Equals(type, array.ElementType));
    }
}
