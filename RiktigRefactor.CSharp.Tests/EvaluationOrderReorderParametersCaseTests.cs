using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class EvaluationOrderReorderParametersCaseTests
{
    // The specification's example: each argument has an effect, so the order stays and the moved ones are named.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task SideEffectsSwapped()
        => ReorderParametersCase.InDirectory("order/side-effects-swapped")
            .WithOrder("sku", "qty", "price")
            .NaiveShouldFail()
            .RunAsync();

    // The arguments of `base(...)` and `new` keep their order too.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task SideEffectsSwappedInConstructor()
        => ReorderParametersCase.InDirectory("order/side-effects-swapped-in-constructor")
            .WithOrder("qty", "price")
            .NaiveShouldFail()
            .RunAsync();

    // `c` moves past two others, and changes its order with each.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task MovedPastTwoOthers()
        => ReorderParametersCase.InDirectory("order/moved-past-two-others")
            .WithOrder("c", "a", "b")
            .NaiveShouldFail()
            .RunAsync();

    // The option changes nothing when the arguments can be named, and gives no warning.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AllowedButNotNeeded()
        => ReorderParametersCase.InDirectory("order/allowed-but-not-needed")
            .WithOrder("sku", "qty", "price")
            .AllowingEvaluationOrderChanges()
            .NaiveShouldFail()
            .RunAsync();

    // Which of two exceptions is thrown depends on the order.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.10.3 Division operator")]
    public Task BothCanThrow()
        => ReorderParametersCase.InDirectory("order/both-can-throw")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // Two arguments that would throw the same are still named, not reordered.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task BothThrowTheSame()
        => ReorderParametersCase.InDirectory("order/both-throw-the-same")
            .WithOrder("right", "left")
            .RunAsync();

    // A literal, or a variable, and one that can throw are independent.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task OneCanThrow()
        => ReorderParametersCase.InDirectory("order/one-can-throw")
            .WithOrder("right", "left")
            .RunAsync();

    // One argument writes the variable that the other reads.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task IncrementAndRead()
        => ReorderParametersCase.InDirectory("order/increment-and-read")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A variable that an argument declares can be used only after it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §7.7.1 General")]
    public Task VariableDeclaredByArgument()
        => ReorderParametersCase.InDirectory("order/variable-declared-by-argument")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // `out var` declares a variable that the other argument does not mention.
    [Fact]
    [Spec("C# spec §12.17 Declaration expressions")]
    public Task OutVariableOfTheCall()
        => ReorderParametersCase.InDirectory("order/out-variable-of-the-call")
            .WithOrder("value", "parsed")
            .RunAsync();

    // Other code can change the field while the argument waits.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.9.8 Await expressions")]
    public Task AwaitAndField()
        => ReorderParametersCase.InDirectory("order/await-and-field")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // Nothing else can change the local while the argument waits.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.9.8 Await expressions")]
    public Task AwaitAndLocal()
        => ReorderParametersCase.InDirectory("order/await-and-local")
            .WithOrder("right", "left")
            .RunAsync();

    // The implicit conversion of an argument runs with it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §10.5 User-defined conversions")]
    public Task ConversionWithEffect()
        => ReorderParametersCase.InDirectory("order/conversion-with-effect")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A conversion that throws, and an argument with an effect.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §10.5 User-defined conversions")]
    public Task ConversionThatThrows()
        => ReorderParametersCase.InDirectory("order/conversion-that-throws")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda that the other argument runs writes the variable.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task CapturedVariable()
        => ReorderParametersCase.InDirectory("order/captured-variable")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A query's clause is a lambda too.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.20 Query expressions")]
    public Task CapturedByQuery()
        => ReorderParametersCase.InDirectory("order/captured-by-query")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A variable that a lambda only reads can't change.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task CapturedButNeverWritten()
        => ReorderParametersCase.InDirectory("order/captured-but-never-written")
            .WithOrder("right", "left")
            .RunAsync();

    // The other argument writes the variable through a reference.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task VariableBehindRefLocal()
        => ReorderParametersCase.InDirectory("order/variable-behind-ref-local")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // The other argument writes the variable through a span, made by a call that takes a reference.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task VariableBehindSpan()
        => ReorderParametersCase.InDirectory("order/variable-behind-span")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // An argument makes a `ref` local refer to something else.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.21.3 Ref assignment")]
    public Task RefVariableRedirected()
        => ReorderParametersCase.InDirectory("order/ref-variable-redirected")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A parameter of a primary constructor is a field that other members can write.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.2.8 Primary constructors")]
    public Task PrimaryConstructorParameter()
        => ReorderParametersCase.InDirectory("order/primary-constructor-parameter")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // In a struct, `this` is a variable that a call can change.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.14 This access")]
    public Task StructThis()
        => ReorderParametersCase.InDirectory("order/struct-this")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // Reading two fields has no effect, but a call can write one.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task FieldsOfThis()
        => ReorderParametersCase.InDirectory("order/fields-of-this")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A method of a struct changes the variable it is called on, though the code does not assign it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task StructVariableChangedByItsMethod()
        => ReorderParametersCase.InDirectory("order/struct-variable-changed-by-its-method")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // Arithmetic can overflow in a `checked` context, and that of `decimal` in any.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedArithmetic()
        => ReorderParametersCase.InDirectory("order/checked-arithmetic")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // Finding the element that a reference is to can throw, and reads variables.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task ReferenceToArrayElement()
        => ReorderParametersCase.InDirectory("order/reference-to-array-element")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // The elements of a `params` array can't be named, so the order changes, with a warning, because the caller allowed it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task ParamsElementsAllowed()
        => ReorderParametersCase.InDirectory("order/params-elements-allowed")
            .WithOrder("level", "name", "values")
            .AllowingEvaluationOrderChanges()
            .ExpectEvaluationOrderWarningsAt("Program.cs:12")
            .RunAsync();

    // Parentheses around an argument change nothing.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.5 Parenthesized expressions")]
    public Task ParenthesizedArguments()
        => ReorderParametersCase.InDirectory("order/parenthesized-arguments")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A member of an `extension` block with a `ref` receiver writes the variable it is called on.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# 14 feature spec: Extensions")]
    public Task ExtensionBlockChangesReceiver()
        => ReorderParametersCase.InDirectory("order/extension-block-changes-receiver")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();
}
