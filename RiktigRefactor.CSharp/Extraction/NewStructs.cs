using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Finds the expressions whose value may be a new struct that has kept a reference to itself.
/// The compiler often makes such a struct where its value goes, so the reference is one to the variable in `P p = new P(1)`, or to what a method gets by `in`.
/// </summary>
/// <param name="membersMayKeepReceiver">Whether a member of a struct type, or of one that it holds, may keep a reference to the struct that it is called on.</param>
/// <param name="mayUseUnsafeCode">Whether any code that this code can call may keep a reference that it gets.</param>
/// <param name="mayBeReferenced">Whether code may keep a reference to the new struct because of this use of it, an implicit one in an initializer.</param>
public class NewStructs(Func<ITypeSymbol, bool> membersMayKeepReceiver, bool mayUseUnsafeCode, Func<IInstanceReferenceOperation, bool> mayBeReferenced)
{
    public bool MayReferToItself(IOperation value)
        => value.Type is { IsReferenceType: false } type && value switch
        {
            IObjectCreationOperation { Initializer: null, Constructor: { } constructor } => membersMayKeepReceiver(type) && !constructor.IsImplicitlyDeclared && !UnsafeCodeReach.IsTrusted(constructor.ContainingAssembly),
            IObjectCreationOperation { Initializer: { } initializer } => membersMayKeepReceiver(type) || MayGiveReference(initializer),
            IWithOperation { Initializer: { } initializer } => membersMayKeepReceiver(type) || MayGiveReference(initializer),
            IConditionalOperation choice => MayReferToItself(choice.WhenTrue) || (choice.WhenFalse is { } other && MayReferToItself(other)),
            ISwitchExpressionOperation choice => choice.Arms.Any(arm => MayReferToItself(arm.Value)),
            ICoalesceOperation coalesce => MayReferToItself(coalesce.Value) || MayReferToItself(coalesce.WhenNull),
            IConversionOperation { OperatorMethod: null } conversion => MayReferToItself(conversion.Operand),
            ITupleOperation tuple => tuple.Elements.Any(MayReferToItself),
            ISimpleAssignmentOperation assignment => MayReferToItself(assignment.Value),
            ICollectionExpressionOperation collection when IsFilledInPlace(collection) => membersMayKeepReceiver(type) || mayUseUnsafeCode,
            _ => membersMayKeepReceiver(type) && !IsOldOrReturned(value),
        };

    /// <summary>The compiler does not say which `Add` fills the new struct, so it may be an extension that takes the struct by `ref`. A builder method returns a copy instead.</summary>
    public static bool IsFilledInPlace(ICollectionExpressionOperation collection)
        => collection is { Type: { IsReferenceType: false, IsRefLikeType: false }, ConstructMethod: not { MethodKind: MethodKind.Ordinary } };

    /// <summary>An initializer can set an extension property, or call an extension `Add`, that takes the new struct by `ref`.</summary>
    bool MayGiveReference(IOperation initializer)
        => initializer.Descendants().OfType<IInstanceReferenceOperation>().Any(use => use.ReferenceKind == InstanceReferenceKind.ImplicitReceiver && mayUseUnsafeCode && mayBeReferenced(use));

    /// <summary>True if the function that makes the struct returns a copy of it at once: what the reference is to ends then, in this function as in an extracted one.</summary>
    public static bool IsReturnedAtOnce(IOperation value) => value.Parent switch
    {
        IReturnOperation => !RunsCodeAfterReturn(value),
        IConversionOperation { OperatorMethod: null } or IConditionalOperation or ICoalesceOperation or ISwitchExpressionArmOperation or ISwitchExpressionOperation => IsReturnedAtOnce(value.Parent),
        _ => false,
    };

    /// <summary>What an async function returns can run the code that waits for it, and a loop can dispose its enumerator.</summary>
    static bool RunsCodeAfterReturn(IOperation returned)
        => returned.SemanticModel!.GetEnclosingSymbol(returned.Syntax.SpanStart) is not IMethodSymbol { IsAsync: false }
            || returned.Syntax.Ancestors().First(ExtractionPreconditions.IsFunction).DescendantNodes().Any(node => node is TryStatementSyntax or UsingStatementSyntax or LocalDeclarationStatementSyntax { UsingKeyword.RawKind: not 0 } or LockStatementSyntax or CommonForEachStatementSyntax);

    /// <summary>A variable, a default value, or what a member returned, which is a copy of anything that the member made.</summary>
    static bool IsOldOrReturned(IOperation value)
        => value is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation or IArrayElementReferenceOperation or IInlineArrayAccessOperation or IInstanceReferenceOperation or IConditionalAccessInstanceOperation
            or IDefaultValueOperation or ILiteralOperation or ITypeParameterObjectCreationOperation { Initializer: null }
            or IInvocationOperation or IFunctionPointerInvocationOperation or IPropertyReferenceOperation or IImplicitIndexerReferenceOperation or IConditionalAccessOperation or IAwaitOperation or IConversionOperation
            or IBinaryOperation or IUnaryOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation or IThrowOperation
            or IDynamicInvocationOperation or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation;
}
