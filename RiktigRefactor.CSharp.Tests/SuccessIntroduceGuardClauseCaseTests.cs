using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessIntroduceGuardClauseCaseTests
{
    // The body of an async method returning Task can use a bare return.
    [Fact]
    [Spec("C# spec §15.15 Async functions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task AsyncTask()
        => IntroduceGuardClauseCase.InDirectory("basic/async-task")
            .RunAsync();

    // With the option, the changed argument text is reported at the call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => IntroduceGuardClauseCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:16")
            .RunAsync();

    // A comment on its own line inside the body moves with the body.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInBody()
        => IntroduceGuardClauseCase.InDirectory("basic/comment-in-body")
            .RunAsync();

    // Comparisons are wrapped, not flipped, because !(NaN < 1) is true while NaN >= 1 is false.
    [Fact]
    [Spec("C# spec §12.12.2 Floating-point comparison operators")]
    public Task ComparisonNotInverted()
        => IntroduceGuardClauseCase.InDirectory("basic/comparison-not-inverted")
            .NaiveShouldFail()
            .RunAsync();

    // Conditional code before the `if` and in its body stays where it is.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalCodeThatStays()
        => IntroduceGuardClauseCase.InDirectory("basic/conditional-code-that-stays")
            .RunAsync();

    // A constructor body is left with return.
    [Fact]
    [Spec("C# spec §15.11 Instance constructors")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task Constructor()
        => IntroduceGuardClauseCase.InDirectory("basic/constructor")
            .RunAsync();

    // Lines of a nested loop and switch keep their relative indentation.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task DeeperNesting()
        => IntroduceGuardClauseCase.InDirectory("basic/deeper-nesting")
            .RunAsync();

    // The continue of a do loop goes to its condition, as reaching the end of the body does.
    [Fact]
    [Spec("C# spec §13.9.3 The do statement")]
    [Spec("C# spec §13.10.4 The continue statement")]
    public Task DoWhileContinue()
        => IntroduceGuardClauseCase.InDirectory("basic/do-while-continue")
            .RunAsync();

    // The trace shows the condition's operands still run in the same order, and the second one is still skipped when the first is false.
    [Fact]
    [Spec("C# spec §12.15 Conditional logical operators")]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task EvaluationOrder()
        => IntroduceGuardClauseCase.InDirectory("basic/evaluation-order")
            .RunAsync();

    // The continue of a for loop still runs the iterator before the next check.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §13.10.4 The continue statement")]
    public Task ForContinue()
        => IntroduceGuardClauseCase.InDirectory("basic/for-continue")
            .RunAsync();

    // Inside a foreach body the guard is continue.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §13.10.4 The continue statement")]
    public Task ForeachContinue()
        => IntroduceGuardClauseCase.InDirectory("basic/foreach-continue")
            .RunAsync();

    // An invocation is simple, so it just gets a leading !.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §12.9.4 Logical negation operator")]
    public Task InvocationCondition()
        => IntroduceGuardClauseCase.InDirectory("basic/invocation-condition")
            .RunAsync();

    // A void local function is left with return, which leaves only the local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task LocalFunction()
        => IntroduceGuardClauseCase.InDirectory("basic/local-function")
            .RunAsync();

    // The example from the refactoring: the body of the if follows an inverted guard that returns, one level less nested.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task Method()
        => IntroduceGuardClauseCase.InDirectory("basic/method")
            .RunAsync();

    // Lines that start inside a verbatim string, a raw string or a block comment are left alone, since dedenting them would change the string.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §6.3.3 Comments")]
    public Task MultilineString()
        => IntroduceGuardClauseCase.InDirectory("basic/multiline-string")
            .NaiveShouldFail()
            .RunAsync();

    // A negated condition loses its negation instead of getting a second one.
    [Fact]
    [Spec("C# spec §12.9.4 Logical negation operator")]
    public Task NegatedCondition()
        => IntroduceGuardClauseCase.InDirectory("basic/negated-condition")
            .RunAsync();

    // A condition that is not simple gets !(...), because ! binds tighter than ||.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    [Spec("C# spec §12.15 Conditional logical operators")]
    public Task OrCondition()
        => IntroduceGuardClauseCase.InDirectory("basic/or-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The out variable of an if condition is in scope after the if, so the un-nested body still sees it.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task OutVariable()
        => IntroduceGuardClauseCase.InDirectory("basic/out-variable")
            .RunAsync();

    // The pattern variable of an if condition is in scope after the if, so the un-nested body still sees it, and the guard's return only happens when it is unassigned.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    [Spec("C# spec §11.4 Pattern matching")]
    public Task PatternVariable()
        => IntroduceGuardClauseCase.InDirectory("basic/pattern-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Inside a while body the guard is continue.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    [Spec("C# spec §13.10.4 The continue statement")]
    public Task WhileContinue()
        => IntroduceGuardClauseCase.InDirectory("basic/while-continue")
            .RunAsync();

    // The comment stays after the last statement.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAfterCloseBrace()
        => IntroduceGuardClauseCase.InDirectory("basic/comment-after-close-brace")
            .RunAsync();

    // A comment after the condition is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInHeader()
        => IntroduceGuardClauseCase.InDirectory("basic/comment-in-header")
            .RunAsync();

    // The comment goes away with the brace, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentOnOpenBrace()
        => IntroduceGuardClauseCase.InDirectory("basic/comment-on-open-brace")
            .RunAsync();
}
