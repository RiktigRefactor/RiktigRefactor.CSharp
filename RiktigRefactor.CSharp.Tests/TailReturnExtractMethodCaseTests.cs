using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Selections that return from the function around them: accepted when they are the end of its body, and a call can return, or end it, in their place.</summary>
public class TailReturnExtractMethodCaseTests
{
    // Every path through the selection returns, so the call is returned; the earlier `return` stays where it is.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task GuardThenReturn()
        => ExtractMethodCase.InDirectory("tail-return/guard-then-return").RunAsync();

    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task WholeBody()
        => ExtractMethodCase.InDirectory("tail-return/whole-body").RunAsync();

    // The new method returns what the function around it returns, not what the returned expressions are: `int` and `char` are converted to `long` and boxed as `long`.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §10.2 Implicit conversions")]
    public Task ConvertedToReturnType()
        => ExtractMethodCase.InDirectory("tail-return/converted-to-return-type").RunAsync();

    // `default`, `new()` and an interpolated string take their types from the function that returns them.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task TargetTypedValues()
        => ExtractMethodCase.InDirectory("tail-return/target-typed-values").RunAsync();

    // A function that returns no value can't `return` a call, so the call is the last statement.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task VoidReturn()
        => ExtractMethodCase.InDirectory("tail-return/void-return").RunAsync();

    // The end of the lambda can't be reached before, and can after; returning there is the same.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §10.7.1 Anonymous function conversions")]
    public Task VoidLambdaThatEndsWithReturn()
        => ExtractMethodCase.InDirectory("tail-return/void-lambda-that-ends-with-return").RunAsync();

    // The `return` belongs to the lambda, whose value has the type its delegate returns.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §10.7.1 Anonymous function conversions")]
    public Task LambdaWithValue()
        => ExtractMethodCase.InDirectory("tail-return/lambda-with-value").RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => ExtractMethodCase.InDirectory("tail-return/local-function").RunAsync();

    // The new method is not async: it returns the value that the task holds.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.14 Async functions")]
    public Task AsyncValue()
        => ExtractMethodCase.InDirectory("tail-return/async-value").RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.14 Async functions")]
    public Task AsyncWithoutValue()
        => ExtractMethodCase.InDirectory("tail-return/async-without-value").RunAsync();

    // A `return` inside a loop, a `switch` and a `try` runs the same `finally` before it leaves, and a `break` that stays inside is no jump out.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.11 The try statement")]
    public Task ReturnsFromLoopSwitchAndTry()
        => ExtractMethodCase.InDirectory("tail-return/returns-from-loop-switch-and-try").RunAsync();

    // The compiler does not ask for a `return` after a loop that never ends, and the call is still returned.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task EndNotReachableWithoutFinalReturn()
        => ExtractMethodCase.InDirectory("tail-return/end-not-reachable-without-final-return").RunAsync();

    // Nothing after the call can read `total` or `rate`, so the new method returns only the value.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task VariableWrittenAndNotReturned()
        => ExtractMethodCase.InDirectory("tail-return/variable-written-and-not-returned").RunAsync();

    // The value is worked out while the resource is open, and the resource is disposed when the function around the call ends, as before.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.14 The using statement")]
    public Task ResourceDisposedAfterCall()
        => ExtractMethodCase.InDirectory("tail-return/resource-disposed-after-call").RunAsync();

    // The type is written as the function around it writes it, with its nullable parts and element names.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NullableAndTupleNames()
        => ExtractMethodCase.InDirectory("tail-return/nullable-and-tuple-names").RunAsync();

    // The lambda returns an `int` constant, which fits both overloads; it returns the call's `int` after, and the same overload is chosen.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.6.4.5 Better conversion from expression")]
    public Task ChosenOverloadKept()
        => ExtractMethodCase.InDirectory("tail-return/chosen-overload-kept").RunAsync();

    // An `out` parameter that the selection leaves alone was assigned before it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.2.8 Output parameters")]
    public Task UnassignedOutParameterOfCaller()
        => ExtractMethodCase.InDirectory("tail-return/unassigned-out-parameter-of-caller").RunAsync();

    // The selection does not mention `T`, but the new method returns it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.6.3 Type parameters")]
    public Task TypeParameterOnlyInReturnType()
        => ExtractMethodCase.InDirectory("tail-return/type-parameter-only-in-return-type").RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.11 Instance constructors")]
    public Task Constructor()
        => ExtractMethodCase.InDirectory("tail-return/constructor").RunAsync();

    // A setter returns nothing, so the call is the last statement.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task Accessors()
        => ExtractMethodCase.InDirectory("tail-return/accessors").RunAsync();

    // The method runs on the same `this`, so what it writes before it returns is kept.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.8.14 This access")]
    public Task StructChangesThis()
        => ExtractMethodCase.InDirectory("tail-return/struct-changes-this").RunAsync();

    // The selection is not directly in the body of the function: after it, `return 3` would run when the call returned nothing to return.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnInNestedBlockAtEnd()
        => ExtractMethodCase.InDirectory("refuse/return-in-nested-block-at-end")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // The statement after the selection must still run when the selection does not return.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnBeforeOtherStatements()
        => ExtractMethodCase.InDirectory("refuse/return-before-other-statements")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // The `break` leaves the loop around the selection, and the `return` the function.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task ReturnAndBreakLeave()
        => ExtractMethodCase.InDirectory("refuse/return-and-break-leave")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // `yield break` ends the iterator, and makes the function that holds it one.
    [Fact]
    [Spec("C# spec §13.15 The yield statement")]
    public Task YieldBreakAtEnd()
        => ExtractMethodCase.InDirectory("refuse/yield-break-at-end")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // `report` runs when `guard` is disposed, after the call, and would not see the `total` that the new method changed.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task TailReturnWritesCapturedVariable()
        => ExtractMethodCase.InDirectory("refuse/tail-return-writes-captured-variable")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The caller reads the `ref` parameter after the function returns.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.2.7 Reference parameters")]
    public Task TailReturnWritesRefParameter()
        => ExtractMethodCase.InDirectory("refuse/tail-return-writes-ref-parameter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The caller reads the `out` parameter after the function returns.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.2.8 Output parameters")]
    public Task TailReturnAssignsOutParameter()
        => ExtractMethodCase.InDirectory("refuse/tail-return-assigns-out-parameter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The disposer reads the variable through a reference that an indexer's `in` parameter gave it, with no `in` at the call.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task WriteSeenThroughIndexer()
        => ExtractMethodCase.InDirectory("refuse/write-seen-through-indexer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // An implicit conversion takes the variable by `in`, with no syntax at all.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task WriteSeenThroughConversion()
        => ExtractMethodCase.InDirectory("refuse/write-seen-through-conversion")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A range calls `Slice` on the struct, which keeps a reference to it.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task WriteSeenThroughSliceOfStruct()
        => ExtractMethodCase.InDirectory("refuse/write-seen-through-indexer-of-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The function returns a reference to an element, and the new method would return its value.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.7.2 Ref safe contexts")]
    public Task TailReturnOfReference()
        => ExtractMethodCase.InDirectory("refuse/tail-return-of-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §16.2.3 Ref modifier")]
    public Task TailReturnOfRefStruct()
        => ExtractMethodCase.InDirectory("refuse/tail-return-of-ref-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .RunAsync();

    // The type the lambda returns has no name that the new method could return.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task TailReturnOfAnonymousType()
        => ExtractMethodCase.InDirectory("refuse/tail-return-of-anonymous-type")
            .ExpectRefusal("type-not-nameable")
            .NaiveShouldFail()
            .RunAsync();

    // The builder of the task type decides what the function returns, so the type of the value is not worked out.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.14.2 Task-type builder pattern")]
    public Task TailReturnFromAsyncFunctionWithOwnTaskType()
        => ExtractMethodCase.InDirectory("refuse/tail-return-from-async-function-with-own-task-type")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // A `using` declaration in the selection is refused wherever the selection ends.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.14 The using statement")]
    public Task TailReturnWithUsingDeclaration()
        => ExtractMethodCase.InDirectory("refuse/tail-return-with-using-declaration")
            .ExpectRefusal("disposal-would-move")
            .RunAsync();
}
