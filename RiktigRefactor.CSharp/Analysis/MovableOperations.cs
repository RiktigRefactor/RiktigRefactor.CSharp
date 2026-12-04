using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// The operations that mean the same wherever their code is, as long as every name, type, constant and compiler choice in them stays the same, which the verifiers check.
/// Anything else, including what a later version of C# adds, is refused.
/// </summary>
public static class MovableOperations
{
    /// <summary>
    /// Left out on purpose:
    /// dynamic operations, which bind at run time from their context and treat constants specially;
    /// labels and raw pointer, `fixed` and `__arglist` code (which have no operation of their own), tied to the method's frame;
    /// inline array accesses, which are references into a variable.
    /// </summary>
    static readonly HashSet<OperationKind> Kinds =
    [
        // Statements run in the order they are written, and jumps and `yield` are checked by whoever moves the code.
        OperationKind.MethodBody, OperationKind.ConstructorBody, OperationKind.Block, OperationKind.Empty, OperationKind.ExpressionStatement, OperationKind.Return, OperationKind.Throw,
        OperationKind.Branch, OperationKind.Loop, OperationKind.Switch, OperationKind.SwitchCase, OperationKind.CaseClause, OperationKind.Conditional,
        OperationKind.Try, OperationKind.CatchClause, OperationKind.Using, OperationKind.UsingDeclaration, OperationKind.Lock,
        OperationKind.YieldReturn, OperationKind.YieldBreak, OperationKind.Await,
        OperationKind.VariableDeclarationGroup, OperationKind.VariableDeclaration, OperationKind.VariableDeclarator, OperationKind.VariableInitializer,
        OperationKind.FieldInitializer, OperationKind.PropertyInitializer, OperationKind.ParameterInitializer,

        // References evaluate to what they name.
        OperationKind.LocalReference, OperationKind.ParameterReference, OperationKind.FieldReference, OperationKind.PropertyReference, OperationKind.EventReference, OperationKind.MethodReference,
        OperationKind.ArrayElementReference, OperationKind.ImplicitIndexerReference, OperationKind.InstanceReference, OperationKind.DeclarationExpression, OperationKind.Discard,

        // Operators, conversions and calls use the method the compiler chose, which is compared.
        OperationKind.Literal, OperationKind.Utf8String, OperationKind.DefaultValue, OperationKind.TypeOf, OperationKind.SizeOf, OperationKind.NameOf,
        OperationKind.Unary, OperationKind.Binary, OperationKind.TupleBinaryOperator, OperationKind.Increment, OperationKind.Decrement, OperationKind.Conversion, OperationKind.IsType,
        OperationKind.Coalesce, OperationKind.ConditionalAccess, OperationKind.ConditionalAccessInstance, OperationKind.Range,
        OperationKind.Invocation, OperationKind.Argument,
        OperationKind.SimpleAssignment, OperationKind.CompoundAssignment, OperationKind.CoalesceAssignment, OperationKind.DeconstructionAssignment, OperationKind.EventAssignment,

        // Creations make a new object each time they run, and they run as often as before.
        OperationKind.ObjectCreation, OperationKind.TypeParameterObjectCreation, OperationKind.AnonymousObjectCreation, OperationKind.ArrayCreation, OperationKind.ArrayInitializer,
        OperationKind.ObjectOrCollectionInitializer, OperationKind.MemberInitializer, OperationKind.CollectionExpression, OperationKind.Spread, OperationKind.Tuple, OperationKind.With,
        OperationKind.InterpolatedString, OperationKind.InterpolatedStringText, OperationKind.Interpolation,
        OperationKind.InterpolatedStringHandlerCreation, OperationKind.InterpolatedStringAddition, OperationKind.InterpolatedStringAppendLiteral, OperationKind.InterpolatedStringAppendFormatted,
        OperationKind.InterpolatedStringAppendInvalid, OperationKind.InterpolatedStringHandlerArgumentPlaceholder,

        // Functions: the compiler caches the delegate of a lambda that captures nothing per lambda, wherever the lambda is.
        OperationKind.AnonymousFunction, OperationKind.DelegateCreation, OperationKind.LocalFunction, OperationKind.TranslatedQuery,

        // Patterns use the members the compiler chose, which are compared.
        OperationKind.IsPattern, OperationKind.SwitchExpression, OperationKind.SwitchExpressionArm, OperationKind.ConstantPattern, OperationKind.DeclarationPattern, OperationKind.DiscardPattern,
        OperationKind.RecursivePattern, OperationKind.PropertySubpattern, OperationKind.RelationalPattern, OperationKind.NegatedPattern, OperationKind.BinaryPattern, OperationKind.TypePattern,
        OperationKind.ListPattern, OperationKind.SlicePattern,
    ];

    /// <summary>These belong to the method they are in, so they can move only with all of it.</summary>
    static readonly HashSet<OperationKind> KindsInWholeMembers =
    [
        OperationKind.Attribute, OperationKind.Labeled, OperationKind.AddressOf, OperationKind.FunctionPointerInvocation, OperationKind.InlineArrayAccess,
    ];

    /// <returns>The first operation that may mean something else when only part of a method moves, or null.</returns>
    public static IOperation? FindUnmovable(IEnumerable<IOperation> operations)
        => operations.FirstOrDefault(operation => !Kinds.Contains(operation.Kind) || operation.Type is IDynamicTypeSymbol);

    /// <returns>The first operation that may mean something else when the whole member moves to another type, or null.</returns>
    public static IOperation? FindUnmovableWithMember(IEnumerable<IOperation> operations)
        => operations.FirstOrDefault(operation => !(Kinds.Contains(operation.Kind) || KindsInWholeMembers.Contains(operation.Kind)) || operation.Type is IDynamicTypeSymbol);
}
