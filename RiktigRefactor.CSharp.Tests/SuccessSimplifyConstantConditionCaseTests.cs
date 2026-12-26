using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessSimplifyConstantConditionCaseTests
{
    // The body takes the place of the statement, without its braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task TrueWithElse()
        => SimplifyConstantConditionCase.InDirectory("basic/true-with-else")
            .RunAsync();

    // The `else` block takes the place of the statement.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task FalseWithElse()
        => SimplifyConstantConditionCase.InDirectory("basic/false-with-else")
            .RunAsync();

    // Nothing runs, so nothing stays.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task FalseWithoutElse()
        => SimplifyConstantConditionCase.InDirectory("basic/false-without-else")
            .RunAsync();

    // The `else if` becomes the `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task FalseBeforeElseIf()
        => SimplifyConstantConditionCase.InDirectory("basic/false-before-else-if")
            .RunAsync();

    // The body becomes the `else` block, and the clauses after it go away.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIfTrue()
        => SimplifyConstantConditionCase.InDirectory("basic/else-if-true")
            .RunAsync();

    // The clause goes away, and the chain goes on with the next one.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIfFalse()
        => SimplifyConstantConditionCase.InDirectory("basic/else-if-false")
            .RunAsync();

    // Without a clause after it, the chain ends before it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task LastElseIfFalse()
        => SimplifyConstantConditionCase.InDirectory("basic/last-else-if-false")
            .RunAsync();

    // Each operand is made of literals: numbers, strings, characters and `null`.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    [Spec("C# spec §12.14 Relational and type-testing operators")]
    public Task ConditionsWithNotAndOr()
        => SimplifyConstantConditionCase.InDirectory("basic/conditions-with-not-and-or")
            .RunAsync();

    // A variable of the body keeps its scope, as another one after it has the same name.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §13.3.1 Blocks")]
    public Task VariableKeepsBraces()
        => SimplifyConstantConditionCase.InDirectory("basic/variable-keeps-braces")
            .NaiveShouldFail()
            .RunAsync();

    // Each jump back makes a new variable for the lambda, which it would not without the braces.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §12.21.6.3 Instantiation of local variables")]
    public Task CapturedVariableAfterLabel()
        => SimplifyConstantConditionCase.InDirectory("basic/captured-variable-after-label")
            .NaiveShouldFail()
            .RunAsync();

    // A body without braces has a scope too, so it gets braces.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task OutVariableGetsBraces()
        => SimplifyConstantConditionCase.InDirectory("basic/out-variable-gets-braces")
            .NaiveShouldFail()
            .RunAsync();

    // After a label, the statement is in the scope of the block around it.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledOutVariableGetsBraces()
        => SimplifyConstantConditionCase.InDirectory("basic/labeled-out-variable-gets-braces")
            .NaiveShouldFail()
            .RunAsync();

    // The object is disposed where it was.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationKeepsBraces()
        => SimplifyConstantConditionCase.InDirectory("basic/using-declaration-keeps-braces")
            .NaiveShouldFail()
            .RunAsync();

    // The local function hides the method only in the body.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionKeepsBraces()
        => SimplifyConstantConditionCase.InDirectory("basic/local-function-keeps-braces")
            .NaiveShouldFail()
            .RunAsync();

    // The `if` is the body of a loop, which keeps a block.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task BodyOfLoop()
        => SimplifyConstantConditionCase.InDirectory("basic/body-of-loop")
            .NaiveShouldFail()
            .RunAsync();

    // A loop needs a body.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task NothingLeftInLoop()
        => SimplifyConstantConditionCase.InDirectory("basic/nothing-left-in-loop")
            .NaiveShouldFail()
            .RunAsync();

    // The braces keep the `else` with the outer `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseAfterNestedIf()
        => SimplifyConstantConditionCase.InDirectory("basic/else-after-nested-if")
            .NaiveShouldFail()
            .RunAsync();

    // A section takes several statements, and still ends with a jump.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task SwitchSection()
        => SimplifyConstantConditionCase.InDirectory("basic/switch-section")
            .RunAsync();

    // Comments of the branch that runs stay, and the others are lost.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task Comments()
        => SimplifyConstantConditionCase.InDirectory("basic/comments")
            .RunAsync();

    // The lines of a string stay as they are.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# feature: raw string literals")]
    public Task StringsOfSeveralLines()
        => SimplifyConstantConditionCase.InDirectory("basic/strings-of-several-lines")
            .NaiveShouldFail()
            .RunAsync();

    // The other statements of the line stay.
    [Fact]
    [Spec("C# spec §13.3.1 Blocks")]
    public Task SeveralStatementsOnOneLine()
        => SimplifyConstantConditionCase.InDirectory("basic/several-statements-on-one-line")
            .RunAsync();

    // A comment to the end of the line must not take the code after the `if` with it.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentBeforeCodeOnTheLine()
        => SimplifyConstantConditionCase.InDirectory("basic/comment-before-code-on-the-line")
            .RunAsync();

    // Another `yield` still makes the method an iterator.
    [Fact]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    public Task YieldBesidesTheDroppedOne()
        => SimplifyConstantConditionCase.InDirectory("basic/yield-besides-the-dropped-one")
            .RunAsync();

    // An async method without an `await` still puts its exception in the task.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task DroppedAwait()
        => SimplifyConstantConditionCase.InDirectory("basic/dropped-await")
            .RunAsync();

    // The compiler knows that the condition is true, as it knows that the statement runs.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task DefiniteAssignment()
        => SimplifyConstantConditionCase.InDirectory("basic/definite-assignment")
            .RunAsync();

    // Statements that are not in a method are a list too.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task TopLevelStatements()
        => SimplifyConstantConditionCase.InDirectory("basic/top-level-statements")
            .RunAsync();

    // With the option, the call whose argument text changes gets a warning.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => SimplifyConstantConditionCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:13")
            .RunAsync();
}
