using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalIntroduceGuardClauseCaseTests
{
    // An accessor is not one of the functions with a guard form.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task Accessor()
        => IntroduceGuardClauseCase.InDirectory("refuse/accessor")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // A method returning Task<int> needs a value for return.
    [Fact]
    [Spec("C# spec §15.15 Async functions")]
    public Task AsyncTaskOfValue()
        => IntroduceGuardClauseCase.InDirectory("refuse/async-task-of-value")
            .ExpectRefusal("no-guard-form")
            .NaiveShouldFail()
            .RunAsync();

    // The body declares a local function with the name the condition calls, so after un-nesting the call would bind to the local function.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task BindingWouldChange()
        => IntroduceGuardClauseCase.InDirectory("refuse/binding-would-change")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A statement shares its line with the closing brace.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task BodyOnBraceLine()
        => IntroduceGuardClauseCase.InDirectory("refuse/body-on-brace-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // The opening brace shares the line with the if.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task BraceOnIfLine()
        => IntroduceGuardClauseCase.InDirectory("refuse/brace-on-if-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // Dedenting the continuation line changes the text a CallerArgumentExpression parameter receives.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => IntroduceGuardClauseCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The cursor is not on an if statement at all.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task CursorOffIf()
        => IntroduceGuardClauseCase.InDirectory("refuse/cursor-off-if")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // The if is the statement of an else clause, not in a block.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task ElseIf()
        => IntroduceGuardClauseCase.InDirectory("refuse/else-if")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // There is no body to un-nest.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task EmptyBody()
        => IntroduceGuardClauseCase.InDirectory("refuse/empty-body")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // An if with an else is not in the guard form.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task HasElse()
        => IntroduceGuardClauseCase.InDirectory("refuse/has-else")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // The if does not start its line, so the rewrite can't keep the layout.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task IfSharesLine()
        => IntroduceGuardClauseCase.InDirectory("refuse/if-shares-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // The block is the body of a try, so a return would also run the finally.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task InsideTry()
        => IntroduceGuardClauseCase.InDirectory("refuse/inside-try")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // A bare return in an iterator would end the iteration, but the form is not supported.
    [Fact]
    [Spec("C# spec §15.14 Iterators")]
    public Task Iterator()
        => IntroduceGuardClauseCase.InDirectory("refuse/iterator")
            .ExpectRefusal("no-guard-form")
            .NaiveShouldFail()
            .RunAsync();

    // An anonymous function is not one of the functions with a guard form.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task Lambda()
        => IntroduceGuardClauseCase.InDirectory("refuse/lambda")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // Another configuration names the field before the `if`, where the name would mean the local from the body.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §7.7 Scopes")]
    public Task LocalNamedInOtherConfiguration()
        => IntroduceGuardClauseCase.InDirectory("refuse/local-named-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The body is a single statement without braces.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task NoBraces()
        => IntroduceGuardClauseCase.InDirectory("refuse/no-braces")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // A return in a method returning a value needs a value to give.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task NonVoidMethod()
        => IntroduceGuardClauseCase.InDirectory("refuse/non-void-method")
            .ExpectRefusal("no-guard-form")
            .NaiveShouldFail()
            .RunAsync();

    // Statements after the if would also have to be skipped, so it is refused.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task NotLastStatement()
        => IntroduceGuardClauseCase.InDirectory("refuse/not-last-statement")
            .ExpectRefusal("no-guard-form")
            .RunAsync();

    // The out variable of the condition would join the block's scope, where an earlier loop variable of the same name is nested.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    public Task OuterVariableConflict()
        => IntroduceGuardClauseCase.InDirectory("refuse/outer-variable-conflict")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, the `if` is not the last statement, and the guard would skip the one after it.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task StatementAfterIfInOtherConfiguration()
        => IntroduceGuardClauseCase.InDirectory("refuse/statement-after-if-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The value has an operator `true`, but no `!` for the inverted condition to call.
    [Fact]
    [Spec("C# spec §12.27 Boolean expressions")]
    public Task DynamicCondition()
        => IntroduceGuardClauseCase.InDirectory("refuse/dynamic-condition")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The type defines its own `!`, which does not give the opposite of its conversion to `bool`.
    [Fact]
    [Spec("C# spec §12.9.4 Logical negation operator")]
    public Task UserDefinedNegation()
        => IntroduceGuardClauseCase.InDirectory("refuse/user-defined-negation")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The condition is converted to `bool`, but a `!` in front of it would call the operator of its own type.
    [Fact]
    [Spec("C# spec §12.27 Boolean expressions")]
    public Task ConditionConvertedToBool()
        => IntroduceGuardClauseCase.InDirectory("refuse/condition-converted-to-bool")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // A `goto` that stays in the block would go on with the same captured variable.
    [Fact]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task GotoBackWithCapturedVariable()
        => IntroduceGuardClauseCase.InDirectory("refuse/goto-back-with-captured-variable")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();
}
