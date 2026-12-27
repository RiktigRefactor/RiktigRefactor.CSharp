using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessRemoveUnusedReturnedValueCaseTests
{
    // The specification's example: the value that is left is returned by itself, and the caller gets it in a variable of its own.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task FirstOfTwo()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/first-of-two")
            .RunAsync();

    // The last value goes away with the comma before it.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task SecondOfTwo()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/second-of-two")
            .RunAsync();

    // With three values, the others stay a tuple, and keep their names.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task MiddleOfThree()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/middle-of-three")
            .RunAsync();

    // Variables with types, a discard, a variable that exists already, and a call that uses no value.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    [Spec("C# spec §9.2.9.2 Discards")]
    public Task SeveralFormsOfACall()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/several-forms-of-a-call")
            .RunAsync();

    // No caller reads either value; the call stays an assignment to a discard.
    [Fact]
    [Spec("C# spec §9.2.9.2 Discards")]
    public Task ValueThatIsLeftIsDiscarded()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/value-that-is-left-is-discarded")
            .RunAsync();

    // The value is converted to the return type, and then to the type of the variable, as in the tuple.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task ConversionOfWhatIsLeft()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/conversion-of-what-is-left")
            .RunAsync();

    // The value is a literal in one `return` and a parameter in another, and the method is called on an object.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task LiteralAndInstanceMethod()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/literal-and-instance-method")
            .RunAsync();

    // A local function whose own call has the unread variable.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task RecursiveLocalFunction()
        => RemoveUnusedReturnedValueCase.InDirectory("basic/recursive-local-function")
            .RunAsync();
}
