using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessRemoveUnusedUsingCaseTests
{
    // A namespace directive that nothing in the file uses is deleted with its line.
    [Fact]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task UnusedNamespace()
        => RemoveUnusedUsingCase.InDirectory("success/unused-namespace")
            .RunAsync();

    // An alias that nothing refers to is deleted.
    [Fact]
    [Spec("C# spec §14.5.2 Using alias directives")]
    public Task UnusedAlias()
        => RemoveUnusedUsingCase.InDirectory("success/unused-alias")
            .RunAsync();

    // A using static directive whose members are never called by simple name is deleted.
    [Fact]
    [Spec("C# spec §14.5.4 Using static directives")]
    public Task UnusedStatic()
        => RemoveUnusedUsingCase.InDirectory("success/unused-static")
            .RunAsync();

    // Only the directive at the cursor goes; the used directives around it stay.
    [Fact]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task NeighborsStay()
        => RemoveUnusedUsingCase.InDirectory("success/neighbors-stay")
            .RunAsync();

    // The second of two identical directives is unnecessary, and the type still binds through the first.
    [Fact]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task DuplicateUsing()
        => RemoveUnusedUsingCase.InDirectory("success/duplicate-using")
            .RunAsync();

    // A directive inside a namespace declaration is handled the same way.
    [Fact]
    [Spec("C# spec §14.5.1 General")]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task InsideNamespace()
        => RemoveUnusedUsingCase.InDirectory("success/inside-namespace")
            .RunAsync();

    // A using directive runs no code, so the trace of the calls is the same without it.
    [Fact]
    [Spec("C# spec §14.5.1 General")]
    [Spec("C# spec §15.6.1 General")]
    public Task EvaluationOrder()
        => RemoveUnusedUsingCase.InDirectory("success/evaluation-order")
            .RunAsync();

    // Only the unused alias is deleted; the alias the program uses stays.
    [Fact]
    [Spec("C# spec §14.5.2 Using alias directives")]
    public Task UnusedAliasBesideUsedAlias()
        => RemoveUnusedUsingCase.InDirectory("success/alias-of-used-type-neighbor")
            .RunAsync();

    // The comment goes away with the line of the directive, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task TrailingComment()
        => RemoveUnusedUsingCase.InDirectory("success/trailing-comment")
            .RunAsync();
}
