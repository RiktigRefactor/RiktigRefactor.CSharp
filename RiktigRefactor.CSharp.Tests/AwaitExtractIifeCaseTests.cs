using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Selections that await, which become an async function.</summary>
public class AwaitExtractIifeCaseTests
{
    // The new function is async, and its call is awaited where the selection was.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §15.14 Async functions")]
    public Task Expression()
        => ExtractIifeCase.InDirectory("await/expression")
            .RunAsync();

    // `await` binds less tightly than a member access.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task OperandInParentheses()
        => ExtractIifeCase.InDirectory("await/operand-in-parentheses")
            .RunAsync();

    // The variables come back in the task.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §15.14 Async functions")]
    public Task StatementsWithResults()
        => ExtractIifeCase.InDirectory("await/statements-with-results")
            .RunAsync();

    // `await foreach` and `await using` await too.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.9.5.3 Await foreach")]
    public Task LoopThatAwaits()
        => ExtractIifeCase.InDirectory("await/loop-that-awaits")
            .RunAsync();

    // The call is awaited and then returned.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturningBranch()
        => ExtractIifeCase.InDirectory("await/returning-branch")
            .RunAsync();

    // A task without a value is awaited, and a `return;` follows.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturningBranchWithoutValue()
        => ExtractIifeCase.InDirectory("await/returning-branch-without-value")
            .RunAsync();

    // With `ConfigureAwait(false)` the code after the selection runs outside the context, and so it must after the call.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task GoesOnAnywhere()
        => ExtractIifeCase.InDirectory("await/goes-on-anywhere")
            .RunAsync();

    // Without `ConfigureAwait`, the code after the selection runs in the context.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task GoesOnInContext()
        => ExtractIifeCase.InDirectory("await/goes-on-in-context")
            .RunAsync();

    // Nothing in the function runs after the selection, and callers never saw what an async function changes.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AmbientValueChangedAtTheEnd()
        => ExtractIifeCase.InDirectory("await/ambient-value-changed-at-the-end")
            .RunAsync();

    // A `using` in the selection begins and ends a scope; what it puts back is up to its `Dispose`.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    [Spec("C# spec §13.14 The using statement")]
    public Task ScopeOfTheSelection()
        => ExtractIifeCase.InDirectory("refuse/await-in-scope-of-the-selection")
            .ExpectRefusal("contains-await")
            .RunAsync();

    // After the last `await` the code runs outside the context only if the first one had to wait.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitWithAndWithoutContext()
        => ExtractIifeCase.InDirectory("refuse/await-with-and-without-context")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The awaitable leaves the context, and the `await` of a task would go back to it.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitOfOwnAwaitable()
        => ExtractIifeCase.InDirectory("refuse/await-of-own-awaitable")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The builder of the method runs code at each `await`, and an extracted function would have the builder of `Task`.
    [Fact]
    [Spec("C# spec §15.14.3 Evaluation of an async function")]
    public Task AwaitWithOwnMethodBuilder()
        => ExtractIifeCase.InDirectory("refuse/await-with-own-method-builder")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The filter runs before the `finally` inside, and after it once a task holds the exception.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitUnderExceptionFilter()
        => ExtractIifeCase.InDirectory("refuse/await-under-exception-filter")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // The async method puts the value back when it returns.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AwaitWithAmbientValue()
        => ExtractIifeCase.InDirectory("refuse/await-with-ambient-value")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();

    // `Login` changes the value for its caller, and for the caller of that one.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AwaitWithAmbientValueChangedInACall()
        => ExtractIifeCase.InDirectory("refuse/await-with-ambient-value-changed-in-a-call")
            .ExpectRefusal("contains-await")
            .NaiveShouldFail()
            .RunAsync();
}
