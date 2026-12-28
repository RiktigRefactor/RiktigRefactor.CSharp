using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalInlineVariableCaseTests
{
    // The compiler passes the argument's text, which would change from the variable's name to its value.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfo()
        => InlineVariableCase.InDirectory("refuse/caller-info")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The cursor is on a method, not a local.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task CursorOnMethod()
        => InlineVariableCase.InDirectory("refuse/no-symbol-cursor-on-method")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A clause of the query, which runs before the use, assigns the local that the initializer reads.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task LocalAssignedByQuery()
        => InlineVariableCase.InDirectory("refuse/local-assigned-by-query")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // With no use there is nothing to inline, and deleting the declaration would lose the call.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NeverUsed()
        => InlineVariableCase.InDirectory("refuse/never-used")
            .ExpectRefusal("no-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // A value assigned later would be lost.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task AssignedAgain()
        => InlineVariableCase.InDirectory("refuse/assigned-again")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // A compound assignment writes the variable.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task CompoundAssigned()
        => InlineVariableCase.InDirectory("refuse/compound-assigned")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // An increment writes the variable.
    [Fact]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task Incremented()
        => InlineVariableCase.InDirectory("refuse/incremented")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // A reference parameter lets the callee write the variable.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task PassedByRef()
        => InlineVariableCase.InDirectory("refuse/passed-by-ref")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // A declaration with no initializer has no value to paste.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NoInitializer()
        => InlineVariableCase.InDirectory("refuse/no-initializer")
            .ExpectRefusal("not-assigned-once")
            .RunAsync();

    // A name in nameof can't be replaced by a value.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task InNameof()
        => InlineVariableCase.InDirectory("refuse/in-nameof")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // The initializer is converted to the variable's type, so its own type would divide as an integer.
    [Fact]
    [Spec("C# spec §10.2 Implicit conversions")]
    public Task Conversion()
        => InlineVariableCase.InDirectory("refuse/conversion")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A struct local is a copy that a call can change, and each pasted initializer would be a new one.
    [Fact]
    [Spec("C# spec §16.4.4 Struct constructors")]
    public Task StructVariable()
        => InlineVariableCase.InDirectory("refuse/struct-variable")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // Without its target type the default literal does not compile.
    [Fact]
    [Spec("C# spec §12.8.21 Default value expressions")]
    public Task DefaultLiteral()
        => InlineVariableCase.InDirectory("refuse/default-literal")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // Pasting a call into two uses would run it twice.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task CallUsedTwice()
        => InlineVariableCase.InDirectory("refuse/call-used-twice")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // Another statement runs between the declaration and the use.
    [Fact]
    [Spec("C# spec §13.1 Statements")]
    public Task CallNotInNextStatement()
        => InlineVariableCase.InDirectory("refuse/call-not-in-next-statement")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The copied local changes before the use.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task LocalWrittenLater()
        => InlineVariableCase.InDirectory("refuse/local-written-later")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // A call earlier in the statement would run before the moved one.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EarlierCallInStatement()
        => InlineVariableCase.InDirectory("refuse/earlier-call-in-statement")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The right operand might not run.
    [Fact]
    [Spec("C# spec §12.15 Conditional logical operators")]
    public Task ShortCircuit()
        => InlineVariableCase.InDirectory("refuse/short-circuit")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A branch might not run.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task ConditionalBranch()
        => InlineVariableCase.InDirectory("refuse/conditional-branch")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda would run the call at each invocation.
    [Fact]
    [Spec("C# spec §12.19 Anonymous function expressions")]
    public Task LambdaBody()
        => InlineVariableCase.InDirectory("refuse/lambda-body")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The condition runs at each iteration.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task WhileCondition()
        => InlineVariableCase.InDirectory("refuse/while-condition")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // A captured variable in an expression tree becomes a constant.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTree()
        => InlineVariableCase.InDirectory("refuse/expression-tree")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // A name in a query clause is not inlined.
    [Fact]
    [Spec("C# spec §12.20 Query expressions")]
    public Task QueryExpression()
        => InlineVariableCase.InDirectory("refuse/query-expression")
            .ExpectRefusal("expression-tree-or-query")
            .RunAsync();

    // Deleting the line would delete the other statement.
    [Fact]
    [Spec("C# spec §6.3.1 General")]
    public Task DeclarationSharesLine()
        => InlineVariableCase.InDirectory("refuse/declaration-shares-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // A lambda parameter of the same name would capture the pasted name.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    public Task BindingWouldChange()
        => InlineVariableCase.InDirectory("refuse/binding-would-change")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // `Next` is called in the declaration; inlined into the argument of a call that is left out, it would not be.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallArgument()
        => InlineVariableCase.InDirectory("refuse/conditional-call-argument")
            .ExpectRefusal("conditional-call")
            .NaiveShouldFail()
            .RunAsync();

    // With DEBUG, `Numbers.Big` returns an int, which the declaration converted to long before multiplying; inlined, the product would be an int.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalTypeElsewhere()
        => InlineVariableCase.InDirectory("refuse/conditional-type-elsewhere")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The initializer would take the place of the variable that the reference changes.
    [Fact]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task AliasedInParentheses()
        => InlineVariableCase.InDirectory("refuse/aliased-in-parentheses")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern makes a span over the variable that the initializer reads, and it changes before the use.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task ReferenceKeptByPositionalPattern()
        => InlineVariableCase.InDirectory("refuse/reference-kept-by-positional-pattern")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // Parentheses do not make the variable a value.
    [Fact]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task IncrementedInParentheses()
        => InlineVariableCase.InDirectory("refuse/incremented-in-parentheses")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // The reference changes the variable that the initializer reads before the use.
    [Fact]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task InitializerAliasedInParentheses()
        => InlineVariableCase.InDirectory("refuse/initializer-aliased-in-parentheses")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // A literal zero converts to any enum, so `new Foo(0)` picks another constructor than `new Foo(zero)`.
    [Fact]
    [Spec("C# spec §10.2.4 Implicit enumeration conversions")]
    public Task LiteralConvertsToEnum()
        => InlineVariableCase.InDirectory("refuse/literal-converts-to-enum")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler would join the two literals, and the runtime keeps one object for each constant string.
    [Fact]
    [Spec("C# spec §12.25 Constant expressions")]
    public Task StringBecomesConstant()
        => InlineVariableCase.InDirectory("refuse/string-becomes-constant")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime converts the constant to `byte`, but not a variable of type `int`.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task ConstantArgumentOfDynamicCall()
        => InlineVariableCase.InDirectory("refuse/constant-argument-of-dynamic-call")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The property that the pattern reads has a `ref` receiver, so it changes the variable.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task ChangedByPattern()
        => InlineVariableCase.InDirectory("refuse/changed-by-pattern")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // The handler says that it does not want the holes, so the call would not run.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task UsedInInterpolatedStringHandler()
        => InlineVariableCase.InDirectory("refuse/used-in-interpolated-string-handler")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter would refer to the field, which the method changes, instead of the copy.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task FieldPassedByIn()
        => InlineVariableCase.InDirectory("refuse/field-passed-by-in")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The extension takes its receiver by reference, so it would change the other variable.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task ReceiverOfRefExtension()
        => InlineVariableCase.InDirectory("refuse/receiver-of-ref-extension")
            .ExpectRefusal("not-assigned-once")
            .NaiveShouldFail()
            .RunAsync();

    // Each call makes a new object for the captured variable, so its lambdas are not equal; without the variable, they would be.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task CapturedByComparedLambda()
        => InlineVariableCase.InDirectory("refuse/captured-by-compared-lambda")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The delegates of a local function that captures the variable of its block are not equal either.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task CapturedByComparedLocalFunction()
        => InlineVariableCase.InDirectory("refuse/captured-by-compared-local-function")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The condition changes what the initializer reads, and would run before it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BranchAfterConditionWithEffect()
        => InlineVariableCase.InDirectory("refuse/branch-after-condition-with-effect")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The initializer would not run when the condition is false.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BranchThatMayNotRun()
        => InlineVariableCase.InDirectory("refuse/branch-that-may-not-run")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The initializer would run once for each round of the loop.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task LoopBody()
        => InlineVariableCase.InDirectory("refuse/loop-body")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The resource is acquired before the body runs, so its effect would come before that of the initializer.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingBody()
        => InlineVariableCase.InDirectory("refuse/using-body")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter is a reference to the caller's variable, here a field, which the method changes under another name.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task InParameterChangedByMethod()
        => InlineVariableCase.InDirectory("refuse/in-parameter-changed-by-method")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter of a primary constructor is shared by all members, so a call can change it.
    [Fact]
    [Spec("C# spec §15.2.8 Primary constructors")]
    public Task PrimaryConstructorParameterChangedByCall()
        => InlineVariableCase.InDirectory("refuse/primary-constructor-parameter-changed-by-call")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The first statement of the block would run before the call.
    [Fact]
    [Spec("C# spec §13.3.1 Blocks")]
    public Task SecondStatementOfBlock()
        => InlineVariableCase.InDirectory("refuse/second-statement-of-block")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // The `try` would catch the exception of the call.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task TryBody()
        => InlineVariableCase.InDirectory("refuse/try-body")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // In the `checked` block, the sum would throw instead of wrapping around.
    [Fact]
    [Spec("C# spec §13.12 The checked and unchecked statements")]
    public Task CheckedBody()
        => InlineVariableCase.InDirectory("refuse/checked-body")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration uses the variable once more, and would not compile without its declaration.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task UsedInOtherConfiguration()
        => InlineVariableCase.InDirectory("refuse/used-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The right side of `??=` is evaluated only when the variable is null.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task EvaluationOrderCoalesceAssignment()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-coalesce-assignment")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The first argument is a literal, but converting it runs code before the second is evaluated.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task EvaluationOrderConvertedArgument()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-converted-argument")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The left operand is converted by the program before the right one is evaluated.
    [Fact]
    [Spec("C# spec §12.4.1 General")]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task EvaluationOrderConvertedOperand()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-converted-operand")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A tuple literal converts its first element before it evaluates the second.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task EvaluationOrderConvertedTupleElement()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-converted-tuple-element")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Making the delegate fails for a null object before the second argument is evaluated.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task EvaluationOrderMethodGroupOfNull()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-method-group-of-null")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // No part of the class gives the method a body, so its call is left out with its argument.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task PartialMethodArgument()
        => InlineVariableCase.InDirectory("refuse/partial-method-argument")
            .ExpectRefusal("conditional-call")
            .NaiveShouldFail()
            .RunAsync();

    // The type parameter is a struct here, so the variable is a copy that the call changes.
    [Fact]
    [Spec("C# spec §8.5 Type parameters")]
    public Task VariableOfTypeParameter()
        => InlineVariableCase.InDirectory("refuse/variable-of-type-parameter")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The sizes of an array are evaluated from left to right, and both read the same input.
    [Fact]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task EvaluationOrderEarlierArraySize()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-earlier-array-size")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The left operand of a concatenation is made into text before the right one is evaluated.
    [Fact]
    [Spec("C# spec §12.10.5 Addition operator")]
    public Task EvaluationOrderEarlierOperandMadeIntoText()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-earlier-operand-made-into-text")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The collection for the `params` parameter is made before its elements are evaluated.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task EvaluationOrderParamsCollectionMade()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-params-collection-made")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The conversion of the tuple converts an element with an operator of the program, before the next argument.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task EvaluationOrderConvertedTupleVariable()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-converted-tuple-variable")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The type parameter is a struct, and the call changes the variable, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task EvaluationOrderTypeParameterChangedByMember()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-type-parameter-changed-by-member")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The span refers to the inline array, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §10.2.8 Implicit reference conversions")]
    public Task EvaluationOrderInlineArrayChangedThroughSpan()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-inline-array-changed-through-span")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a getter that changes the struct, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task EvaluationOrderStructChangedByPattern()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-struct-changed-by-pattern")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The query runs after the block, when the variable that the initializer reads has another value.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task VariableWrittenAfterTheBlock()
        => InlineVariableCase.InDirectory("refuse/variable-written-after-the-block")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The method could change the readonly field, so it gets a copy, which is made before the argument is evaluated.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task EvaluationOrderCopiedStructReceiver()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-copied-struct-receiver")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The object initializer waits for the task that the call completes, and only then writes the property.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task EvaluationOrderInitializerThatWaits()
        => InlineVariableCase.InDirectory("refuse/evaluation-order-initializer-that-waits")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The SDK does not define `LINUX`, so the project does, and may do it in one configuration only.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ArgumentOnAnotherPlatform()
        => InlineVariableCase.InDirectory("refuse/argument-on-another-platform")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Nothing in the target of an assignment is inlined, also when it is only read.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task IndexOfAssignedElement()
        => InlineVariableCase.InDirectory("refuse/index-of-assigned-element")
            .ExpectRefusal("not-assigned-once")
            .RunAsync();

    // The clauses would run the call for each number.
    [Fact]
    [Spec("C# spec §12.20 Query expressions")]
    public Task CallUsedTwiceInQuery()
        => InlineVariableCase.InDirectory("refuse/call-used-twice-in-query")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // The statement in between, and the other call in the statement of the use, would run before the call.
    [Fact]
    [Spec("C# spec §13.1 Statements")]
    public Task CallUsedAfterAnotherInLaterStatement()
        => InlineVariableCase.InDirectory("refuse/call-used-after-another-in-later-statement")
            .ExpectRefusal("value-not-stable")
            .NaiveShouldFail()
            .RunAsync();
}
