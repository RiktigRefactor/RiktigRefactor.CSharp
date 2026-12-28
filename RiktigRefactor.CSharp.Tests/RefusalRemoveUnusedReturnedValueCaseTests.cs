using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalRemoveUnusedReturnedValueCaseTests
{
    // A caller reads the value.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task ValueIsRead()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/value-is-read")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .RunAsync();

    // A lambda of the caller reads the value.
    [Fact]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task ValueIsReadInALambda()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/value-is-read-in-a-lambda")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .RunAsync();

    // The value goes to a field, which other code reads.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task FieldReceivesIt()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/field-receives-it")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    // A caller keeps the tuple.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleAsAWhole()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/tuple-as-a-whole")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    // A caller reads one element of the tuple.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task ElementOfTheCall()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/element-of-the-call")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .RunAsync();

    // The assignment has the tuple as its value.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task DeconstructionThatIsAValue()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/deconstruction-that-is-a-value")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    // The value is a call, which would no longer run.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ValueWithAnEffect()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/value-with-an-effect")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    // An operator of the program converts the value, and counts.
    [Fact]
    [Spec("C# spec §10.5 User-defined conversions")]
    public Task ValueThatIsConverted()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/value-that-is-converted")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    // The variable may be there to hold the object.
    [Fact]
    [Spec("C# spec §7.9 Automatic memory management")]
    public Task ObjectThatMayDoSomethingWhenFreed()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/object-that-may-do-something-when-freed")
            .ExpectRefusal(RefusalCodes.ValueEndMayMatter)
            .RunAsync();

    // The variable of the caller held something else before, which the assignment lets go of.
    [Fact]
    [Spec("C# spec §7.9 Automatic memory management")]
    public Task VariableThatMayHoldAnotherObject()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/variable-that-may-hold-another-object")
            .ExpectRefusal(RefusalCodes.ValueEndMayMatter)
            .RunAsync();

    // One `return` gives a tuple that is not written out.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnOfAnotherTuple()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/return-of-another-tuple")
            .ExpectRefusal(RefusalCodes.UnsupportedBody)
            .RunAsync();

    // The type of the function is a task of the tuple.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task Async()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/async")
            .ExpectRefusal(RefusalCodes.UnsupportedFunction)
            .RunAsync();

    // An override would have to change too.
    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task Virtual()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/virtual")
            .ExpectRefusal(RefusalCodes.DynamicDispatch)
            .RunAsync();

    // The function is a delegate, whose caller reads both values.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/method-group")
            .ExpectRefusal(RefusalCodes.MethodGroupReference)
            .NaiveShouldFail()
            .RunAsync();

    // A deconstruction evaluates the object of the property at another time than an assignment.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task PropertyReceivesWhatIsLeft()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/property-receives-what-is-left")
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .RunAsync();

    // The cursor is on a value that no `return` gives.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NotAReturnedValue()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/not-a-returned-value")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    // Reflection finds the method by its name, and gets the tuple.
    [Fact]
    [Spec("C# spec §15.6 Methods")]
    public Task NameInReflection()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/name-in-reflection")
            .ExpectRefusal(RefusalCodes.StringNamesSymbol)
            .RunAsync();

    // A dynamic call looks the method up when it runs, and gets the tuple.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCall()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/dynamic-call")
            .ExpectRefusal(RefusalCodes.DynamicAccessPossible)
            .NaiveShouldFail()
            .RunAsync();

    // Code of the program can look for the attribute, and call the method.
    [Fact]
    [Spec("C# spec §23.2 Attribute classes")]
    public Task AttributeOfTheProgram()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/attribute-of-the-program")
            .ExpectRefusal(RefusalCodes.UnsupportedAttributeOrModifier)
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration reads the value.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task OtherConfiguration()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/other-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // The directive is in code that would go away.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task DirectiveBetweenTargets()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/directive-between-targets")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // The function has no `return` with a tuple.
    [Fact]
    [Spec("C# spec §15.6.11 Method body")]
    public Task NoBlockBody()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/no-block-body")
            .ExpectRefusal(RefusalCodes.UnsupportedBody)
            .RunAsync();

    // No variable of the caller holds the object, but the returned tuple does.
    [Fact]
    [Spec("C# spec §7.9 Automatic memory management")]
    public Task DiscardedObjectThatMayDoSomethingWhenFreed()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/discarded-object-that-may-do-something-when-freed")
            .ExpectRefusal(RefusalCodes.ValueEndMayMatter)
            .RunAsync();

    // With one value less, the method has the signature of a member of the interface, whose own body would no longer run.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task BecomesImplementationOfInterface()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/becomes-implementation-of-interface")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // A tool wrote the caller, and would write it again.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task GeneratedCaller()
        => RemoveUnusedReturnedValueCase.InDirectory("refuse/generated-caller")
            .ExpectRefusal(RefusalCodes.GeneratedCode)
            .RunAsync();
}
