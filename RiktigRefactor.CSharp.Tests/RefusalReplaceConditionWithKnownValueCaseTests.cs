using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalReplaceConditionWithKnownValueCaseTests
{
    // That `a && b` was false says nothing about `a`.
    [Fact]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task OtherOperandOfAFalseAnd()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/other-operand-of-a-false-and")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(false)
            .RunAsync();

    // That a variable does not have one value says nothing about another.
    [Fact]
    [Spec("C# spec §12.12 Relational and type-testing operators")]
    public Task OtherConstantInTheElse()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/other-constant-in-the-else")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(false)
            .RunAsync();

    // A nullable `bool` that is not true can be null.
    [Fact]
    [Spec("C# spec §12.12.10 Equality operators and null")]
    public Task NullableFlag()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/nullable-flag")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // The branch assigns the variable before the repeat.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task AssignedInBetween()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/assigned-in-between")
            .ExpectRefusal(RefusalCodes.VariableMayChange)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // A loop inside the branch assigns the variable after the repeat, which the next round tests.
    [Fact]
    [Spec("C# spec §13.9 Iteration statements")]
    public Task AssignedLaterInALoop()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/assigned-later-in-a-loop")
            .ExpectRefusal(RefusalCodes.VariableMayChange)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // The rest of the outer condition assigns the variable.
    [Fact]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task AssignedByTheOuterCondition()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/assigned-by-the-outer-condition")
            .ExpectRefusal(RefusalCodes.VariableMayChange)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // A lambda that is called in between assigns the variable.
    [Fact]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task AssignedInALambda()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/assigned-in-a-lambda")
            .ExpectRefusal(RefusalCodes.VariableMayChange)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // The lambda runs after the branch, when the variable has changed.
    [Fact]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task InALambda()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/in-a-lambda")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // A call in between assigns the field.
    [Fact]
    [Spec("C# spec §15.5 Fields")]
    public Task Field()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/field")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // The `==` and `!=` of the type are both true.
    [Fact]
    [Spec("C# spec §12.12.8 User-defined comparison operators")]
    public Task OperatorOfTheProgram()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/operator-of-the-program")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(false)
            .RunAsync();

    // The operand before the known one runs, and counts.
    [Fact]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task OperandWithAnEffectBeforeIt()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/operand-with-an-effect-before-it")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .NaiveShouldFailWith(false)
            .RunAsync();

    // The operand that never runs declares a variable, which the branch uses.
    [Fact]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task OperandThatDeclaresAVariable()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/operand-that-declares-a-variable")
            .ExpectRefusal(RefusalCodes.ConditionNotKnown)
            .RunAsync();

    // Another configuration assigns the variable in between.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task OtherConfiguration()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/other-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // The compiler passes the text of the condition to a method.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task TextOfTheCondition()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/text-of-the-condition")
            .ExpectRefusal(RefusalCodes.CallerInfo)
            .NaiveShouldFailWith(true)
            .RunAsync();

    // The selection is not a condition.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NotACondition()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/not-a-condition")
            .ExpectRefusal(RefusalCodes.InvalidSelection)
            .RunAsync();

    // A dynamic call converts a constant in more ways than a value.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task ValueInADynamicCall()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/value-in-a-dynamic-call")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .RunAsync();

    // In another configuration, the two constants have the same value.
    [Fact]
    [Spec("C# spec §15.4 Constants")]
    public Task ConstantOfAnotherConfiguration()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/constant-of-another-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // In another configuration there is no `else`, so the code runs in both cases.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task ElseOfAnotherConfiguration()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/else-of-another-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // The constant would take the directive away.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task DirectiveInTheSelection()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/directive-in-the-selection")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // `false ? 1 : 2` is a constant, which converts to `byte`, so the compiler would choose another operator.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task OperatorThatTakesAConstant()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/operator-that-takes-a-constant")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFailWith(false)
            .RunAsync();

    // The tool that wrote the file would write the condition again.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task GeneratedFile()
        => ReplaceConditionWithKnownValueCase.InDirectory("refuse/generated-file")
            .ExpectRefusal(RefusalCodes.GeneratedCode)
            .RunAsync();
}
