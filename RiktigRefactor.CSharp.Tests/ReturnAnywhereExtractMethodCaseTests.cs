using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Selections that return from the function around them, and are not its end.</summary>
public class ReturnAnywhereExtractMethodCaseTests
{
    // Nothing goes on after the selection, so the call is returned from where it is.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BranchBeforeOtherCode()
        => ExtractMethodCase.InDirectory("return-anywhere/branch-before-other-code")
            .RunAsync();

    // The loop ends with the function, as before.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task LoopBody()
        => ExtractMethodCase.InDirectory("return-anywhere/loop-body")
            .RunAsync();

    // The value is worked out in the `try`, so its handler and its `finally` run as before.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.11 The try statement")]
    public Task TryWithFinally()
        => ExtractMethodCase.InDirectory("return-anywhere/try-with-finally")
            .RunAsync();

    // A function that returns no value can't return the call, so a `return;` follows it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task VoidBeforeOtherCode()
        => ExtractMethodCase.InDirectory("return-anywhere/void-before-other-code")
            .RunAsync();

    // A path goes on after the selection, but only to the end of the function.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task VoidBranchThatEndsTheFunction()
        => ExtractMethodCase.InDirectory("return-anywhere/void-branch-that-ends-the-function")
            .RunAsync();

    // The `switch` section still ends without reaching the next one.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task SwitchSection()
        => ExtractMethodCase.InDirectory("return-anywhere/switch-section")
            .RunAsync();

    // The `return;` stays on the line that the section is on.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task VoidSwitchSectionOnOneLine()
        => ExtractMethodCase.InDirectory("return-anywhere/void-switch-section-on-one-line")
            .RunAsync();

    // Nothing after the `return` can read `total`, though code after the selection does on another path.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task WrittenVariableNotReadAgain()
        => ExtractMethodCase.InDirectory("return-anywhere/written-variable-not-read-again")
            .RunAsync();

    // The new method returns what the task holds.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §15.14 Async functions")]
    public Task AsyncBranch()
        => ExtractMethodCase.InDirectory("return-anywhere/async-branch")
            .RunAsync();

    // The `finally` clause runs after the `return`, and would read the old value.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.11 The try statement")]
    public Task ReturnWithWriteThatFinallyReads()
        => ExtractMethodCase.InDirectory("refuse/return-with-write-that-finally-reads")
            .ExpectRefusal("writes-lost-on-exception")
            .RunAsync();

    // An exception after the assignment goes on after the `try`, which reads the new value.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.11 The try statement")]
    public Task ReturnWithWriteThatIsReadAfterCatch()
        => ExtractMethodCase.InDirectory("refuse/return-with-write-that-is-read-after-catch")
            .ExpectRefusal("writes-lost-on-exception")
            .RunAsync();

    // The call needs a `return;` after it, and the `if` has room for one statement.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task VoidReturnWithoutBraces()
        => ExtractMethodCase.InDirectory("refuse/void-return-without-braces")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    // The loop goes on after the selection, unless it returned.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task VoidReturnInLoopThatGoesOn()
        => ExtractMethodCase.InDirectory("refuse/void-return-in-loop-that-goes-on")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();
}
