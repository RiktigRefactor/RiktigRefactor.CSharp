using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RemoveDeadAssignmentCaseTests
{
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    [Spec("C# spec §13.7 Expression statements")]
    public Task AssignmentLiteral()
        => RemoveDeadAssignmentCase.InDirectory("success/assignment-literal")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task Declaration()
        => RemoveDeadAssignmentCase.InDirectory("success/declaration")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.9.3 Unary minus operator")]
    public Task SignedLiteral()
        => RemoveDeadAssignmentCase.InDirectory("success/signed-literal")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ReadOfLocalAndParameter()
        => RemoveDeadAssignmentCase.InDirectory("success/read-of-local-and-parameter")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.3 Local constant declarations")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ConstValue()
        => RemoveDeadAssignmentCase.InDirectory("success/const-value")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleValue()
        => RemoveDeadAssignmentCase.InDirectory("success/tuple-value")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task ThisValue()
        => RemoveDeadAssignmentCase.InDirectory("success/this-value")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.18 The typeof operator")]
    public Task TypeofValue()
        => RemoveDeadAssignmentCase.InDirectory("success/typeof-value")
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    public Task AssignmentInNestedBlock()
        => RemoveDeadAssignmentCase.InDirectory("success/assignment-in-nested-block")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task EvaluationOrderTrace()
        => RemoveDeadAssignmentCase.InDirectory("success/evaluation-order-trace")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task NotALocal()
        => RemoveDeadAssignmentCase.InDirectory("refuse/not-a-local")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task DeclarationWithoutInitializer()
        => RemoveDeadAssignmentCase.InDirectory("refuse/declaration-without-initializer")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task VariableIsRead()
        => RemoveDeadAssignmentCase.InDirectory("refuse/variable-is-read")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task ReadInLambda()
        => RemoveDeadAssignmentCase.InDirectory("refuse/read-in-lambda")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task PassedByRef()
        => RemoveDeadAssignmentCase.InDirectory("refuse/passed-by-ref")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task Incremented()
        => RemoveDeadAssignmentCase.InDirectory("refuse/incremented")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task CompoundAssigned()
        => RemoveDeadAssignmentCase.InDirectory("refuse/compound-assigned")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task DeclarationWithOtherAssignments()
        => RemoveDeadAssignmentCase.InDirectory("refuse/declaration-with-other-assignments")
            .ExpectRefusal(RefusalCodes.VariableIsRead)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task MethodCallValue()
        => RemoveDeadAssignmentCase.InDirectory("refuse/method-call-value")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task PropertyRead()
        => RemoveDeadAssignmentCase.InDirectory("refuse/property-read")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.10.3 Division operator")]
    public Task Division()
        => RemoveDeadAssignmentCase.InDirectory("refuse/division")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task NewObject()
        => RemoveDeadAssignmentCase.InDirectory("refuse/new-object")
            .ExpectRefusal(RefusalCodes.ValueHasEffect)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.2 Statement lists")]
    public Task SharesLine()
        => RemoveDeadAssignmentCase.InDirectory("refuse/shares-line")
            .ExpectRefusal(RefusalCodes.UnsupportedLayout)
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.8.3 The if statement")]
    public Task NotDirectlyInBlock()
        => RemoveDeadAssignmentCase.InDirectory("refuse/not-directly-in-block")
            .ExpectRefusal(RefusalCodes.UnsupportedLayout)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.1 General (lexical analysis)")]
    public Task Comment()
        => RemoveDeadAssignmentCase.InDirectory("success/comment")
            .RunAsync();

    // The value is a literal, but converting it to the type of the variable runs code.
    [Fact]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task UserDefinedConversion()
        => RemoveDeadAssignmentCase.InDirectory("refuse/user-defined-conversion")
            .ExpectRefusal("value-has-effect")
            .NaiveShouldFail()
            .RunAsync();

    // Converting the tuple converts each of its elements.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task UserDefinedConversionInTuple()
        => RemoveDeadAssignmentCase.InDirectory("refuse/user-defined-conversion-in-tuple")
            .ExpectRefusal("value-has-effect")
            .NaiveShouldFail()
            .RunAsync();

    // The conversion happens at run time, and fails.
    [Fact]
    [Spec("C# spec §10.2.10 Implicit dynamic conversions")]
    public Task DynamicConversion()
        => RemoveDeadAssignmentCase.InDirectory("refuse/dynamic-conversion")
            .ExpectRefusal("value-has-effect")
            .NaiveShouldFail()
            .RunAsync();

    // Without the assignment, the lambda captures nothing, and every call would return an equal delegate.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task LastCaptureOfVariable()
        => RemoveDeadAssignmentCase.InDirectory("refuse/last-capture-of-variable")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Without the assignment, the lambda does not capture the object, and the delegates of two objects would be equal.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task LastCaptureOfThis()
        => RemoveDeadAssignmentCase.InDirectory("refuse/last-capture-of-this")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();
}
