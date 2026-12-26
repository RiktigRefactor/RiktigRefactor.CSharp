using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Selections that return from the function around them, and are not its end.</summary>
public class ReturnAnywhereExtractIifeCaseTests
{
    // Nothing goes on after the selection, so the call is returned from where it is.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BranchBeforeOtherCode()
        => ExtractIifeCase.InDirectory("return-anywhere/branch-before-other-code")
            .RunAsync();

    // A function that returns no value can't return the call, so a `return;` follows it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task VoidBeforeOtherCode()
        => ExtractIifeCase.InDirectory("return-anywhere/void-before-other-code")
            .RunAsync();

    // The `finally` clause runs after the `return`, and would read the old value.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.11 The try statement")]
    public Task ReturnWithWriteThatFinallyReads()
        => ExtractIifeCase.InDirectory("refuse/return-with-write-that-finally-reads")
            .ExpectRefusal("writes-lost-on-exception")
            .RunAsync();
}
