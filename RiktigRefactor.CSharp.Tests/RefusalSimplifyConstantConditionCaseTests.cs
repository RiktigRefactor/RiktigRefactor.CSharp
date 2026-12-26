using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalSimplifyConstantConditionCaseTests
{
    // The argument spans lines, and its text has their indentation.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => SimplifyConstantConditionCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The value of a named constant can depend on the configuration.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task NamedConstant()
        => SimplifyConstantConditionCase.InDirectory("refuse/named-constant")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // Only literals are compared, with at most a sign.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task Arithmetic()
        => SimplifyConstantConditionCase.InDirectory("refuse/arithmetic")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // One operand would decide, but the other has a name.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task NameInOneOperand()
        => SimplifyConstantConditionCase.InDirectory("refuse/name-in-one-operand")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // Comparing objects is not decided by the compiler.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task IdentityOfObjects()
        => SimplifyConstantConditionCase.InDirectory("refuse/identity-of-objects")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // The cursor is on another statement.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorOffIf()
        => SimplifyConstantConditionCase.InDirectory("refuse/cursor-off-if")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Without the `yield`, the method would throw when it is called, and not when its result is read.
    [Fact]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    public Task OnlyYield()
        => SimplifyConstantConditionCase.InDirectory("refuse/only-yield")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // The other `yield` is left out in another configuration.
    [Fact]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task OnlyYieldInOtherConfiguration()
        => SimplifyConstantConditionCase.InDirectory("refuse/only-yield-in-other-configuration")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The compiler infers `long` from the `return` that never runs.
    [Fact]
    [Spec("C# spec §12.21 Anonymous function expressions")]
    [Spec("C# spec §12.6.3.14 Inferred return type")]
    public Task ReturnThatGivesALambdaItsType()
        => SimplifyConstantConditionCase.InDirectory("refuse/return-that-gives-a-lambda-its-type")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // Code that never runs makes the lambda fit only one overload.
    [Fact]
    [Spec("C# spec §12.21 Anonymous function expressions")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadChosenByDroppedCode()
        => SimplifyConstantConditionCase.InDirectory("refuse/overload-chosen-by-dropped-code")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The only `return` with a value makes the program return an exit code.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task TopLevelReturn()
        => SimplifyConstantConditionCase.InDirectory("refuse/top-level-return")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Without it, the program would begin with `Main`.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task OnlyTopLevelStatement()
        => SimplifyConstantConditionCase.InDirectory("refuse/only-top-level-statement")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // Without the captured variable, the delegates of both rounds would be equal.
    [Fact]
    [Spec("C# spec §12.14.9 Delegate equality operators")]
    [Spec("C# spec §12.21.6.3 Instantiation of local variables")]
    public Task LambdaLosesItsCapture()
        => SimplifyConstantConditionCase.InDirectory("refuse/lambda-loses-its-capture")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Because of the lambda that never runs, `this` is in the object that holds the variable, and the other lambda is a method of that object.
    [Fact]
    [Spec("C# spec §12.21.6 Evaluation of anonymous function expressions")]
    public Task LambdaSharesThisWithDroppedOne()
        => SimplifyConstantConditionCase.InDirectory("refuse/lambda-shares-this-with-dropped-one")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The struct has a field for the parameter only because of the code that never runs, and is compared by its fields.
    [Fact]
    [Spec("C# feature: primary constructors")]
    [Spec("C# spec §16.4.2 Value semantics")]
    public Task OnlyUseOfPrimaryConstructorParameter()
        => SimplifyConstantConditionCase.InDirectory("refuse/only-use-of-primary-constructor-parameter")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `nameof` does not make a field for the parameter.
    [Fact]
    [Spec("C# feature: primary constructors")]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task PrimaryConstructorParameterOnlyNamed()
        => SimplifyConstantConditionCase.InDirectory("refuse/primary-constructor-parameter-only-named")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The property has a field only because of the code that never runs.
    [Fact]
    [Spec("C# feature: field keyword")]
    public Task OnlyFieldKeyword()
        => SimplifyConstantConditionCase.InDirectory("refuse/only-field-keyword")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // A directive has an effect where it is.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInBranch()
        => SimplifyConstantConditionCase.InDirectory("refuse/directive-in-branch")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration, an `else` follows.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ElseInOtherConfiguration()
        => SimplifyConstantConditionCase.InDirectory("refuse/else-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}
