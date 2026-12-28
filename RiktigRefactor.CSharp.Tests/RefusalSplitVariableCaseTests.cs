using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalSplitVariableCaseTests
{
    // The branch may not run.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ReadThatCanGetEitherValue()
        => SplitVariableCase.InDirectory("refuse/read-that-can-get-either-value")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The next round of the loop reads the value before it assigns another.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task NextRoundReadsIt()
        => SplitVariableCase.InDirectory("refuse/next-round-reads-it")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The condition is outside the block.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task LoopConditionReadsIt()
        => SplitVariableCase.InDirectory("refuse/loop-condition-reads-it")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // An exception skips the next assignment.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task CatchReadsIt()
        => SplitVariableCase.InDirectory("refuse/catch-reads-it")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The filter runs before the inner `finally`.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task FilterReadsIt()
        => SplitVariableCase.InDirectory("refuse/filter-reads-it")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The filter assigns the variable, is false, and leaves the exception to the next clause.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task NextCatchReadsIt()
        => SplitVariableCase.InDirectory("refuse/next-catch-reads-it")
            .ExpectRefusal("value-may-reach-other-uses")
            .RunAsync();

    // The filter runs before the inner `finally`, which so reads its value.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task FilterAssignsBeforeInnerFinally()
        => SplitVariableCase.InDirectory("refuse/filter-assigns-before-inner-finally")
            .ExpectRefusal("value-may-reach-other-uses")
            .RunAsync();

    // The compiler leaves out the call, with the assignment in its argument.
    [Fact]
    [Spec("C# spec §23.5.3 The Conditional attribute")]
    public Task AssignmentInOmittedCall()
        => SplitVariableCase.InDirectory("refuse/assignment-in-omitted-call")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The method has no body, so the call is left out.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task AssignmentInOmittedPartialMethod()
        => SplitVariableCase.InDirectory("refuse/assignment-in-omitted-partial-method")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The handler of the string skips its holes.
    [Fact]
    [Spec("C# feature: interpolated string handlers")]
    public Task AssignmentInSkippedHole()
        => SplitVariableCase.InDirectory("refuse/assignment-in-skipped-hole")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The call gets a reference to the number, and reads it after its argument has assigned it.
    [Fact]
    [Spec("C# spec §12.6.6.1 Function member invocation")]
    public Task ReceiverAssignedInArgument()
        => SplitVariableCase.InDirectory("refuse/receiver-assigned-in-argument")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The pointer still refers to the old variable.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    public Task PointerFromReference()
        => SplitVariableCase.InDirectory("refuse/pointer-from-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The loop leaves the iterator at a `yield`, and only the `finally` runs.
    [Fact]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    [Spec("C# spec §13.11 The try statement")]
    public Task FinallyReadsItWhenIteratorStops()
        => SplitVariableCase.InDirectory("refuse/finally-reads-it-when-iterator-stops")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The jump back reads the value.
    [Fact]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task GotoBack()
        => SplitVariableCase.InDirectory("refuse/goto-back")
            .ExpectRefusal("value-may-reach-other-uses")
            .RunAsync();

    // The `break` skips the next assignment.
    [Fact]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakOutOfSwitch()
        => SplitVariableCase.InDirectory("refuse/break-out-of-switch")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // The variable gets another value from its own.
    [Fact]
    [Spec("C# spec §12.23.4 Compound assignment")]
    public Task CompoundAssignment()
        => SplitVariableCase.InDirectory("refuse/compound-assignment")
            .ExpectRefusal("variable-may-change")
            .RunAsync();

    // The call assigns the variable.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task OutArgument()
        => SplitVariableCase.InDirectory("refuse/out-argument")
            .ExpectRefusal("variable-may-change")
            .RunAsync();

    // The deconstruction assigns the variable.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task Deconstruction()
        => SplitVariableCase.InDirectory("refuse/deconstruction")
            .ExpectRefusal("variable-may-change")
            .RunAsync();

    // The lambda reads the variable when it runs.
    [Fact]
    [Spec("C# spec §12.21.6.2 Captured outer variables")]
    public Task CapturedByLambda()
        => SplitVariableCase.InDirectory("refuse/captured-by-lambda")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The local function changes the variable.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task CapturedByLocalFunction()
        => SplitVariableCase.InDirectory("refuse/captured-by-local-function")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // The reference reads the old variable.
    [Fact]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task RefLocal()
        => SplitVariableCase.InDirectory("refuse/ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The string has the name of the variable.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task Nameof()
        => SplitVariableCase.InDirectory("refuse/nameof")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // The member is named after the variable.
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task AnonymousTypeMember()
        => SplitVariableCase.InDirectory("refuse/anonymous-type-member")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // The element is named after the variable.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleElement()
        => SplitVariableCase.InDirectory("refuse/tuple-element")
            .ExpectRefusal("name-spelled-by-code")
            .RunAsync();

    // The call gets the text of its argument.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => SplitVariableCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // Other code sees a field.
    [Fact]
    [Spec("C# spec §9.2.3 Instance variables in classes")]
    public Task Field()
        => SplitVariableCase.InDirectory("refuse/field")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The caller sees the assignment.
    [Fact]
    [Spec("C# spec §9.2.6 Reference parameters")]
    public Task RefParameter()
        => SplitVariableCase.InDirectory("refuse/ref-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The other members of the type see the assignment.
    [Fact]
    [Spec("C# feature: primary constructors")]
    public Task PrimaryConstructorParameter()
        => SplitVariableCase.InDirectory("refuse/primary-constructor-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The new variable would hide a field that the block reads.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task NewNameHidesMember()
        => SplitVariableCase.InDirectory("refuse/new-name-hides-member")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A block can use a name for one thing only.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task NewNameUsedBefore()
        => SplitVariableCase.InDirectory("refuse/new-name-used-before")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // A declaration can't be the body of a statement.
    [Fact]
    [Spec("C# spec §13.6.1 General")]
    public Task BodyOfIf()
        => SplitVariableCase.InDirectory("refuse/body-of-if")
            .ExpectRefusal("unsupported-place")
            .NaiveShouldFail()
            .RunAsync();

    // The declaration already is a variable of its own.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task CursorOnDeclaration()
        => SplitVariableCase.InDirectory("refuse/cursor-on-declaration")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // In another configuration, the variable changes in between.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task CodeOfOtherConfiguration()
        => SplitVariableCase.InDirectory("refuse/code-of-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A keyword is no name.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task NewNameIsKeyword()
        => SplitVariableCase.InDirectory("refuse/new-name-is-keyword", "class")
            .ExpectRefusal("invalid-identifier")
            .NaiveShouldFail()
            .RunAsync();

    // The new variable ends with the block.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task ReadAfterTheBlock()
        => SplitVariableCase.InDirectory("refuse/read-after-the-block")
            .ExpectRefusal("value-may-reach-other-uses")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, a comment hides the start of the method, and the assignment is the body of a loop.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task LoopBodyInOtherConfiguration()
        => SplitVariableCase.InDirectory("refuse/loop-body-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // An interceptor names the call it replaces by its position, which the edit changes.
    [Fact]
    [Spec("C# feature: interceptors")]
    public Task Interceptor()
        => SplitVariableCase.InDirectory("refuse/interceptor")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // `Item3` can't name an element, and the new name can, so the compiler converts a tuple of another type.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleElementGetsNameFromNewVariable()
        => SplitVariableCase.InDirectory("refuse/tuple-element-gets-name-from-new-variable")
            .ExpectRefusal("binding-would-change")
            .RunAsync();
}
