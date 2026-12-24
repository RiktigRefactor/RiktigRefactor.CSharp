using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessConsolidateConditionalFragmentsCaseTests
{
    // An `await` moves with its statement.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task Await()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/await")
            .RunAsync();

    // The first and the last branch have only the statement, and keep their empty blocks.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.3 Blocks")]
    public Task BranchLeftEmpty()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/branch-left-empty")
            .RunAsync();

    // A `return` in the branch skips the statement before and after the change.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BranchThatCanLeave()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/branch-that-can-leave")
            .RunAsync();

    // With the option, the call in each copy gets a warning.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:14", "Program.cs:19")
            .RunAsync();

    // An argument on one line keeps its text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionOnOneLine()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/caller-argument-expression-on-one-line")
            .RunAsync();

    // The copies differ only in white space, which no call passes on.
    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task CopiesSpacedDifferently()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/copies-spaced-differently")
            .RunAsync();

    // The statement has a discard, a `dynamic` member and an anonymous type.
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DiscardsAndAnonymousTypes()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/discards-and-anonymous-types")
            .RunAsync();

    // Every branch of the chain ends with the statement; the `else` holds another `if` before it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIfChain()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/else-if-chain")
            .RunAsync();

    // The trace shows that the statement still runs last.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task IfElse()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/if-else")
            .RunAsync();

    // The statement stays inside the `try` and the loop.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task InTryInLoop()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/in-try-in-loop")
            .RunAsync();

    // The `if` is in a lambda in the base arguments of a record.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task LambdaInBaseArgumentsOfRecord()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/lambda-in-base-arguments-of-record")
            .RunAsync();

    // The statement is a loop with strings of several lines, whose value stays the same; the branches are indented differently.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task MultilineStrings()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/multiline-strings")
            .RunAsync();

    // Variables that the statement declares for itself move with it.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task NestedDeclarations()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/nested-declarations")
            .RunAsync();

    // A statement that leaves can move too.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ReturnInEveryBranch()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/return-in-every-branch")
            .RunAsync();

    // Every copy has the same comments, which stay with the kept one.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task SameComments()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/same-comments")
            .RunAsync();

    // All branches of an `if` in a `switch` section end with `break`.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task SwitchSectionBreak()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/switch-section-break")
            .RunAsync();

    // A `using` statement, unlike a declaration, ends before the statement.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingStatementInBranch()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/using-statement-in-branch")
            .RunAsync();

    // Only the copy that goes away has the comment, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task DifferentComments()
        => ConsolidateConditionalFragmentsCase.InDirectory("basic/different-comments")
            .RunAsync();
}
