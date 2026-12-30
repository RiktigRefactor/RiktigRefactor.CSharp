using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Selections that await, which become an async function.</summary>
public class AwaitExtractMethodCaseTests
{
    // The new function is async, and its call is awaited where the selection was.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §15.14 Async functions")]
    public Task Expression()
        => ExtractMethodCase.InDirectory("await/expression")
            .RunAsync();

    // `await` binds less tightly than a member access.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task OperandInParentheses()
        => ExtractMethodCase.InDirectory("await/operand-in-parentheses")
            .RunAsync();

    // The variables come back in the task.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §15.14 Async functions")]
    public Task StatementsWithResults()
        => ExtractMethodCase.InDirectory("await/statements-with-results")
            .RunAsync();

    // `await foreach` and `await using` await too.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.9.5.3 Await foreach")]
    public Task LoopThatAwaits()
        => ExtractMethodCase.InDirectory("await/loop-that-awaits")
            .RunAsync();

    // The call is awaited and then returned.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturningBranch()
        => ExtractMethodCase.InDirectory("await/returning-branch")
            .RunAsync();

    // A task without a value is awaited, and a `return;` follows.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturningBranchWithoutValue()
        => ExtractMethodCase.InDirectory("await/returning-branch-without-value")
            .RunAsync();

    // With `ConfigureAwait(false)` the code after the selection runs outside the context, and so it must after the call.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task GoesOnAnywhere()
        => ExtractMethodCase.InDirectory("await/goes-on-anywhere")
            .RunAsync();

    // Without `ConfigureAwait`, the code after the selection runs in the context.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task GoesOnInContext()
        => ExtractMethodCase.InDirectory("await/goes-on-in-context")
            .RunAsync();

    // Nothing in the function runs after the selection, and callers never saw what an async function changes.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AmbientValueChangedAtTheEnd()
        => ExtractMethodCase.InDirectory("await/ambient-value-changed-at-the-end")
            .RunAsync();

    // A `using` in the selection begins and ends a scope; what it puts back is up to its `Dispose`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §13.14 The using statement")]
    public Task ScopeOfTheSelection()
        => ExtractMethodCase.InDirectory("refuse/await-in-scope-of-the-selection")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // After the last `await` the code runs outside the context only if the first one had to wait.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitWithAndWithoutContext()
        => ExtractMethodCase.InDirectory("refuse/await-with-and-without-context")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The awaitable leaves the context, and the `await` of a task would go back to it.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitOfOwnAwaitable()
        => ExtractMethodCase.InDirectory("refuse/await-of-own-awaitable")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The builder of the method runs code at each `await`, and an extracted function would have the builder of `Task`.
    [Fact]
    [Spec("C# spec §15.14.3 Evaluation of an async function")]
    public Task AwaitWithOwnMethodBuilder()
        => ExtractMethodCase.InDirectory("refuse/await-with-own-method-builder")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The filter runs before the `finally` inside, and after it once a task holds the exception.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitUnderExceptionFilter()
        => ExtractMethodCase.InDirectory("refuse/await-under-exception-filter")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The async method puts the value back when it returns.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AwaitWithAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-ambient-value")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // `Login` changes the value for its caller, and for the caller of that one.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AwaitWithAmbientValueChangedInACall()
        => ExtractMethodCase.InDirectory("refuse/await-with-ambient-value-changed-in-a-call")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // An async method of a struct changes its own copy of `this`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §16.4.4 Assignment")]
    public Task AwaitInStruct()
        => ExtractMethodCase.InDirectory("refuse/await-in-struct")
            .ExpectRefusal("struct-this")
            .RunAsync();

    // `++` is no assignment, but writes the property.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task IncrementOfAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-increment-of-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // The property is an element of the target.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task DeconstructionIntoAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-deconstruction-into-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // The compiler calls `Dispose`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §13.14 The using statement")]
    public Task DisposeThatChangesAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-dispose-that-changes-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // The compiler calls `GetEnumerator`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task EnumeratorThatChangesAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-enumerator-that-changes-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // Making the hole into text calls `ToString`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task HoleThatChangesAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-hole-that-changes-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // The compiler calls `Deconstruct`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task DeconstructThatChangesAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-deconstruct-that-changes-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // Reading the field initializes its type.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task StaticInitializerThatChangesAmbientValue()
        => ExtractMethodCase.InDirectory("refuse/await-with-static-initializer-that-changes-ambient-value")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // What the delegate runs is not known, and the program has a write.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §21.6 Delegate invocation")]
    public Task Delegate()
        => ExtractMethodCase.InDirectory("refuse/await-with-delegate")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // A change that the selection can't run is no reason to refuse.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task BesideUnreachableAmbientValue()
        => ExtractMethodCase.InDirectory("await/beside-unreachable-ambient-value")
            .RunAsync();

    // The resources are disposed before the task of the new method completes, and so before the caller goes on.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationToEndOfMethod()
        => ExtractMethodCase.InDirectory("await/using-declaration-to-end-of-method").RunAsync();
}
