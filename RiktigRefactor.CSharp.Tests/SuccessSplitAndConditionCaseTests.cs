using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessSplitAndConditionCaseTests
{
    // The `&&` in the argument is not the one that splits.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task AndInArgument()
        => SplitAndConditionCase.InDirectory("basic/and-in-argument")
            .NaiveShouldFail()
            .RunAsync();

    // An `await` in the second operand still runs only when the first is true.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    public Task AwaitInOperand()
        => SplitAndConditionCase.InDirectory("basic/await-in-operand")
            .RunAsync();

    // The `if` is itself the body of a loop, without braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task BodyOfLoop()
        => SplitAndConditionCase.InDirectory("basic/body-of-loop")
            .RunAsync();

    // New braces go where the braces of the body are.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BracesOnHeaderLine()
        => SplitAndConditionCase.InDirectory("basic/braces-on-header-line")
            .RunAsync();

    // With the option, the call whose argument text changes gets a warning.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => SplitAndConditionCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:12")
            .RunAsync();

    // A comment after the header stays right before the body, and the one after the closing brace stays there.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsAroundBody()
        => SplitAndConditionCase.InDirectory("basic/comments-around-body")
            .RunAsync();

    // The operands keep their text and their line breaks.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    public Task ConditionOfSeveralLines()
        => SplitAndConditionCase.InDirectory("basic/condition-of-several-lines")
            .RunAsync();

    // The `if` is the same statement in every configuration.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalCodeAround()
        => SplitAndConditionCase.InDirectory("basic/conditional-code-around")
            .RunAsync();

    // The last `else if` of a chain without `else` splits inside its clause.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIf()
        => SplitAndConditionCase.InDirectory("basic/else-if")
            .RunAsync();

    // A lambda captures a variable of the first operand, whose scope does not change, so a jump back still reuses it.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task FirstOperandVariableCaptured()
        => SplitAndConditionCase.InDirectory("basic/first-operand-variable-captured")
            .RunAsync();

    // A variable of the first operand stays in the outer header, so it is still in scope after the `if`.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task FirstOperandVariableUsedAfter()
        => SplitAndConditionCase.InDirectory("basic/first-operand-variable-used-after")
            .RunAsync();

    // Parentheses inside the condition keep a group of operands together.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task GroupedFirstOperand()
        => SplitAndConditionCase.InDirectory("basic/grouped-first-operand")
            .RunAsync();

    // A group after the first `&&` keeps its parentheses in the inner condition.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task GroupedRest()
        => SplitAndConditionCase.InDirectory("basic/grouped-rest")
            .RunAsync();

    // The `else` of the `if` around it still belongs to that one.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task InsideIfWithElse()
        => SplitAndConditionCase.InDirectory("basic/inside-if-with-else")
            .RunAsync();

    // The `if` is in a lambda in the base arguments of a primary constructor.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task LambdaInBaseArguments()
        => SplitAndConditionCase.InDirectory("basic/lambda-in-base-arguments")
            .RunAsync();

    // Lines that begin inside a string are not indented, so its value stays the same.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task MultilineStrings()
        => SplitAndConditionCase.InDirectory("basic/multiline-strings")
            .NaiveShouldFail()
            .RunAsync();

    // An `out var` of the second operand is used only in the body.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task OutVariableInBody()
        => SplitAndConditionCase.InDirectory("basic/out-variable-in-body")
            .RunAsync();

    // Parentheses around the whole condition are dropped.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ParenthesesAroundCondition()
        => SplitAndConditionCase.InDirectory("basic/parentheses-around-condition")
            .NaiveShouldFail()
            .RunAsync();

    // A variable that the second operand declares is used only in the body, so its smaller scope is enough.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task PatternVariableInBody()
        => SplitAndConditionCase.InDirectory("basic/pattern-variable-in-body")
            .RunAsync();

    // Another block declares a variable with the same name, which has nothing to do with this one.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task SameNameInAnotherBlock()
        => SplitAndConditionCase.InDirectory("basic/same-name-in-another-block")
            .RunAsync();

    // The `if` is in a `switch` section, whose variables the whole `switch` shares.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §7.6 Scopes")]
    public Task SwitchSection()
        => SplitAndConditionCase.InDirectory("basic/switch-section")
            .RunAsync();

    // The new lines use the tabs and the line breaks of the file.
    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task TabsAndCrlf()
        => SplitAndConditionCase.InDirectory("basic/tabs-and-crlf")
            .RunAsync();

    // The first operand and the rest: every operand is still evaluated in order, and only as far as before.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ThreeOperands()
        => SplitAndConditionCase.InDirectory("basic/three-operands")
            .RunAsync();

    // A variable of the second operand is not mentioned in the other top-level statements.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    [Spec("C# spec §7.6 Scopes")]
    public Task TopLevelStatement()
        => SplitAndConditionCase.InDirectory("basic/top-level-statement")
            .RunAsync();

    // The trace shows that the second operand is still evaluated only when the first is true.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task TwoOperands()
        => SplitAndConditionCase.InDirectory("basic/two-operands")
            .RunAsync();

    // A body without braces stays that way, in a new block.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.3 Blocks")]
    public Task UnbracedBody()
        => SplitAndConditionCase.InDirectory("basic/unbraced-body")
            .RunAsync();

    // A comment between the operands has no place, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInCondition()
        => SplitAndConditionCase.InDirectory("basic/comment-in-condition")
            .RunAsync();

    // Only the comments outside the operands are dropped.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsInsideOperands()
        => SplitAndConditionCase.InDirectory("basic/comments-inside-operands")
            .RunAsync();
}
