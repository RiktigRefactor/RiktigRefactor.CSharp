using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class OtherFormsIntroduceGuardClauseCaseTests
{
    // The guard gets a copy of the statement that follows, which stays.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnFollows()
        => IntroduceGuardClauseCase.InDirectory("basic/return-follows")
            .RunAsync();

    // A `throw` leaves too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.6 The throw statement")]
    public Task ThrowFollows()
        => IntroduceGuardClauseCase.InDirectory("basic/throw-follows")
            .RunAsync();

    // The `break` leaves the same loop from both places.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakFollows()
        => IntroduceGuardClauseCase.InDirectory("basic/break-follows")
            .RunAsync();

    // The `continue` goes on with the same loop.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.3 The continue statement")]
    public Task ContinueFollows()
        => IntroduceGuardClauseCase.InDirectory("basic/continue-follows")
            .RunAsync();

    // A section ends with a jump, and the guard gets a copy of it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task BreakOfSwitchSection()
        => IntroduceGuardClauseCase.InDirectory("basic/break-of-switch-section")
            .RunAsync();

    // An iterator leaves with `yield break`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.15 The yield statement")]
    public Task YieldBreakFollows()
        => IntroduceGuardClauseCase.InDirectory("basic/yield-break-follows")
            .RunAsync();

    // The branches change places, and what was the body follows.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ElseLeaves()
        => IntroduceGuardClauseCase.InDirectory("basic/else-leaves")
            .RunAsync();

    // What the `else` holds follows, and the condition stays.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BodyLeaves()
        => IntroduceGuardClauseCase.InDirectory("basic/body-leaves")
            .RunAsync();

    // The `else if` becomes an `if` of its own.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BodyLeavesBeforeElseIf()
        => IntroduceGuardClauseCase.InDirectory("basic/body-leaves-before-else-if")
            .RunAsync();

    // The `else` still goes, as nothing after the body runs.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BothBranchesLeave()
        => IntroduceGuardClauseCase.InDirectory("basic/both-branches-leave")
            .RunAsync();

    // A single statement needs none.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BranchesWithoutBraces()
        => IntroduceGuardClauseCase.InDirectory("basic/branches-without-braces")
            .RunAsync();

    // The guard keeps the braces where they were.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BracesOnHeaderLine()
        => IntroduceGuardClauseCase.InDirectory("basic/braces-on-header-line")
            .RunAsync();

    // A comment stays with its code; one on a brace of the body is lost.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsOfBranches()
        => IntroduceGuardClauseCase.InDirectory("basic/comments-of-branches")
            .RunAsync();

    // The variable of the condition is assigned after the guard.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task PatternVariableOfGuard()
        => IntroduceGuardClauseCase.InDirectory("basic/pattern-variable-of-guard")
            .RunAsync();

    // Nothing comes after the `if` in the block, so the disposal stays last.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationAtEndOfBlock()
        => IntroduceGuardClauseCase.InDirectory("basic/using-declaration-at-end-of-block")
            .RunAsync();

    // The value is awaited in one of the two places.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §15.14 Async functions")]
    public Task AsyncMethodWithValue()
        => IntroduceGuardClauseCase.InDirectory("basic/async-method-with-value")
            .RunAsync();

    // The object would be disposed after the returned value is computed.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationBeforeReturn()
        => IntroduceGuardClauseCase.InDirectory("refuse/using-declaration-before-return")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The variable would hide a field in the rest of the block.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task ElseVariableHidesMember()
        => IntroduceGuardClauseCase.InDirectory("refuse/else-variable-hides-member")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // Each jump back makes a new variable for the lambda, which it would not in the block around the `if`.
    [Fact]
    [Spec("C# spec §12.21.6.3 Instantiation of local variables")]
    public Task GotoSharesCapturedVariable()
        => IntroduceGuardClauseCase.InDirectory("refuse/goto-shares-captured-variable")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    // Two copies of a lambda make delegates that are not equal.
    [Fact]
    [Spec("C# spec §12.14.9 Delegate equality operators")]
    public Task LambdaInCopiedStatement()
        => IntroduceGuardClauseCase.InDirectory("refuse/lambda-in-copied-statement")
            .ExpectRefusal("method-identity-observable")
            .RunAsync();

    // The copy would declare the variable again, in the block that has it already.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task VariableInCopiedStatement()
        => IntroduceGuardClauseCase.InDirectory("refuse/variable-in-copied-statement")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // The copy has another indentation, which the call gets as text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionInCopy()
        => IntroduceGuardClauseCase.InDirectory("refuse/caller-argument-expression-in-copy")
            .ExpectRefusal("caller-info")
            .RunAsync();

    // In another configuration, the statement that follows is another one.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveBeforeReturn()
        => IntroduceGuardClauseCase.InDirectory("refuse/directive-before-return")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Something else runs before the jump.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task StatementBetween()
        => IntroduceGuardClauseCase.InDirectory("refuse/statement-between")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // No function is around the `if` but the one that the compiler makes.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task InTopLevelStatements()
        => IntroduceGuardClauseCase.InDirectory("basic/in-top-level-statements")
            .RunAsync();

    // `number` is the field there, and would be the variable that the branch declares.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task BranchWithoutBracesDeclaresNameOfOtherConfiguration()
        => IntroduceGuardClauseCase.InDirectory("refuse/branch-without-braces-declares-name-of-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The scope of the variable would be all sections of the `switch`, and `total` is the field there.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task OtherSwitchSectionNamesVariableInOtherConfiguration()
        => IntroduceGuardClauseCase.InDirectory("refuse/other-switch-section-names-variable-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Each run of the branch makes the variable anew that the lambda captures; the block around it, which the `goto` stays in, would not.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task GotoInOtherConfiguration()
        => IntroduceGuardClauseCase.InDirectory("refuse/goto-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The condition is converted to `bool`, but a `!` in front of it would call the operator of its own type.
    [Fact]
    [Spec("C# spec §12.27 Boolean expressions")]
    public Task ElseLeavesAfterConditionConvertedToBool()
        => IntroduceGuardClauseCase.InDirectory("refuse/else-leaves-after-condition-converted-to-bool")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // There is nothing in the `else` to un-nest.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task EmptyElse()
        => IntroduceGuardClauseCase.InDirectory("refuse/empty-else")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // Other code is before the `if` on its line.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task IfWithElseSharesLine()
        => IntroduceGuardClauseCase.InDirectory("refuse/if-with-else-shares-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();
}
