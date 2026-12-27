using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessReplaceConditionWithKnownValueCaseTests
{
    // The specification's example: the first operand is false in this branch, so the second never runs.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task FalseOperandFirst()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/false-operand-first")
            .RunAsync();

    // In the `else`, the condition was false, so its negation is true.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.12 Relational and type-testing operators")]
    public Task NegationInTheElse()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/negation-in-the-else")
            .RunAsync();

    // A variable that has one value does not have another, also when the types of the constants differ.
    [Fact]
    [Spec("C# spec §12.12 Relational and type-testing operators")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task AnotherConstant()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/another-constant")
            .RunAsync();

    // After a true `&&` both operands are true, and after a false `||` both are false; `!` turns them around.
    [Fact]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task OperandsOfTheOuterCondition()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/operands-of-the-outer-condition")
            .RunAsync();

    // The loop around the outer `if` changes the variable, and the `if` tests it again in each round.
    [Fact]
    [Spec("C# spec §13.9 Iteration statements")]
    public Task InALoopAroundTheOuterIf()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/in-a-loop-around-the-outer-if")
            .RunAsync();

    // The value goes to a variable of another type, and into a text.
    [Fact]
    [Spec("C# spec §10.2.9 Boxing conversions")]
    public Task ValueThatIsUsed()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/value-that-is-used")
            .RunAsync();

    // The constant must not run into the keyword before it.
    [Fact]
    [Spec("C# spec §6.4 Tokens")]
    public Task KeywordBefore()
        => ReplaceConditionWithKnownValueCase.InDirectory("known/keyword-before")
            .RunAsync();
}
