using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessMoveStatementIntoBranchesCaseTests
{
    // A branch that returns gets no copy, and one without statements gets its first.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task BranchThatReturns()
        => MoveStatementIntoBranchesCase.InDirectory("basic/branch-that-returns")
            .RunAsync();

    // A `break` moves into the branches of an `if` in a `switch` section.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakInSwitchSection()
        => MoveStatementIntoBranchesCase.InDirectory("basic/break-in-switch-section")
            .RunAsync();

    // With the option, the call gets one warning, though every copy passes another text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => MoveStatementIntoBranchesCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:20")
            .RunAsync();

    // A `checked` statement keeps its arithmetic in every copy.
    [Fact]
    [Spec("C# spec §13.12 The checked and unchecked statements")]
    public Task CheckedStatement()
        => MoveStatementIntoBranchesCase.InDirectory("basic/checked-statement")
            .RunAsync();

    // The comments right above and after the statement go with every copy; the others stay.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task Comments()
        => MoveStatementIntoBranchesCase.InDirectory("basic/comments")
            .RunAsync();

    // The statement declares variables of many kinds for itself, and every copy declares its own.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task DeclarationsOfManyKinds()
        => MoveStatementIntoBranchesCase.InDirectory("basic/declarations-of-many-kinds")
            .RunAsync();

    // The end of a `while (true)` without a `break` is unreachable.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task EndlessLoop()
        => MoveStatementIntoBranchesCase.InDirectory("basic/endless-loop")
            .RunAsync();

    // A branch that ends with `goto` gets no copy.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task Goto()
        => MoveStatementIntoBranchesCase.InDirectory("basic/goto")
            .RunAsync();

    // The trace shows that the statement still runs last.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task IfElse()
        => MoveStatementIntoBranchesCase.InDirectory("basic/if-else")
            .RunAsync();

    // The copies stay inside the `try` and the loop; `continue` skips the statement before and after the change.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    [Spec("C# spec §13.10.3 The continue statement")]
    public Task InTryInLoop()
        => MoveStatementIntoBranchesCase.InDirectory("basic/in-try-in-loop")
            .RunAsync();

    // Only one branch gets a copy, so there is still one lambda, whose delegates are equal.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task LambdaInOnlyCopy()
        => MoveStatementIntoBranchesCase.InDirectory("basic/lambda-in-only-copy")
            .RunAsync();

    // The statement is a loop with strings of several lines, whose value stays the same in every copy; the branches are indented differently.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task MultilineStrings()
        => MoveStatementIntoBranchesCase.InDirectory("basic/multiline-strings")
            .NaiveShouldFail()
            .RunAsync();

    // `\u0076alue` and `@value` are the name `value`.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task NameWrittenWithEscape()
        => MoveStatementIntoBranchesCase.InDirectory("basic/name-written-with-escape")
            .RunAsync();

    // Named arguments, type arguments and local functions keep their meaning in every copy.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task NamedArgumentsAndGenerics()
        => MoveStatementIntoBranchesCase.InDirectory("basic/named-arguments-and-generics")
            .RunAsync();

    // The statement has a discard, `nameof` and a member of a `dynamic` value.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task NamesWithoutDeclaration()
        => MoveStatementIntoBranchesCase.InDirectory("basic/names-without-declaration")
            .RunAsync();

    // A nested `if` whose branches all leave makes the end of the branch unreachable.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NestedIfThatLeaves()
        => MoveStatementIntoBranchesCase.InDirectory("basic/nested-if-that-leaves")
            .RunAsync();

    // A `return` moves into the branches.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ReturnStatement()
        => MoveStatementIntoBranchesCase.InDirectory("basic/return-statement")
            .RunAsync();

    // The branch with the `using` declaration gets no copy.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task UsingDeclarationInBranchThatReturns()
        => MoveStatementIntoBranchesCase.InDirectory("basic/using-declaration-in-branch-that-returns")
            .RunAsync();

    // A branch that ends with `yield break` gets no copy.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.15 The yield statement")]
    public Task YieldBreak()
        => MoveStatementIntoBranchesCase.InDirectory("basic/yield-break")
            .RunAsync();
}
