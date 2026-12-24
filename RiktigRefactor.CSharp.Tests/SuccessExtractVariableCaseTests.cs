using System.Runtime.CompilerServices;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessExtractVariableCaseTests
{
    // The selection is the awaited value, not the task.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task AwaitedCall()
        => ExtractVariableCase.InDirectory("success/awaited-call")
            .Named("loaded")
            .RunAsync();

    // With the option, the changed argument text is reported at the call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => ExtractVariableCase.InDirectory("success/caller-argument-expression-allowed")
            .Named("value")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:16")
            .RunAsync();

    // A literal and an unwritten local come before the selection, so nothing they evaluate can change; the trace shows b still runs before c.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task EvaluationOrderAfterStableOperands()
        => ExtractVariableCase.InDirectory("success/evaluation-order-after-stable-operands")
            .Named("second")
            .RunAsync();

    // The condition of an if statement in a block runs once, so its value can be computed on the line before.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task IfCondition()
        => ExtractVariableCase.InDirectory("success/if-condition")
            .Named("count")
            .RunAsync();

    // The first declarator of a local declaration can take a statement before it.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task LocalDeclaration()
        => ExtractVariableCase.InDirectory("success/local-declaration")
            .Named("twice")
            .RunAsync();

    // A comment and line breaks inside the selection move with it, and the new statement keeps the indentation.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task MultiLineWithComment()
        => ExtractVariableCase.InDirectory("success/multi-line-with-comment")
            .Named("description")
            .RunAsync();

    // A property read of a call result is a value, so it can be extracted even though the call alone is a reference.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    [Spec("C# spec §15.7 Properties")]
    public Task ReceiverOfMemberAccess()
        => ExtractVariableCase.InDirectory("success/receiver-of-member-access")
            .Named("count")
            .RunAsync();

    // A call returning a reference type, as the receiver of a member access.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task ReferenceTypeValue()
        => ExtractVariableCase.InDirectory("success/reference-type-value")
            .Named("items")
            .RunAsync();

    // The selection starts where its statement starts, so the declaration goes directly in front of the replaced text.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task SelectionAtStatementStart()
        => ExtractVariableCase.InDirectory("success/selection-at-statement-start")
            .Named("created")
            .RunAsync();

    // The example from the specification: the product moves into a local before the return.
    [Fact]
    [Spec("C# spec §12.13.2 Multiplication operator")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task Subtotal()
        => ExtractVariableCase.InDirectory("success/subtotal")
            .Named("subtotal")
            .RunAsync();

    // The receiver this and a constant argument come before the selection, and neither can be changed by it.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    [Spec("C# spec §15.4 Constants")]
    public Task ThisAndConstantBefore()
        => ExtractVariableCase.InDirectory("success/this-and-constant-before")
            .Named("next")
            .RunAsync();

    [Fact]
    public void EveryExtractVariableCaseDirectoryHasATest()
    {
        var testSource = string.Concat(Directory.EnumerateFiles(TestsDirectory(), "*ExtractVariableCaseTests.cs").Select(File.ReadAllText));

        var untested = TestCase.FindDirectories("ExtractVariable")
            .Where(directory => !testSource.Contains($"InDirectory(\"{directory}\")", StringComparison.Ordinal))
            .ToList();

        Assert.Empty(untested);
    }

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;

    // A `var` local takes the flow state of its value, so the new local is known not to be null, as the expression was.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NotNullNullableReference()
        => ExtractVariableCase.InDirectory("success/not-null-nullable-reference")
            .Named("picked")
            .RunAsync();

    // A `var` local takes the expression's type in every configuration, so code that another configuration compiles elsewhere changes nothing.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalTypeElsewhere()
        => ExtractVariableCase.InDirectory("success/conditional-type-elsewhere")
            .Named("big")
            .RunAsync();

    // The local's `var` takes the literal's tuple type with its element names, so `t.a` and `t.b` still bind.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task NamedTupleLiteral()
        => ExtractVariableCase.InDirectory("success/named-tuple-literal")
            .Named("pair")
            .RunAsync();

    // The local has the type of the call, and an int that is not a constant converts to long the same way from a variable.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task NumericConversion()
        => ExtractVariableCase.InDirectory("success/numeric-conversion")
            .Named("half")
            .RunAsync();

    // A reference conversion changes only the type that the compiler knows, wherever it is made.
    [Fact]
    [Spec("C# spec §10.2.8 Implicit reference conversions")]
    public Task ReferenceConversion()
        => ExtractVariableCase.InDirectory("success/reference-conversion")
            .Named("numbers")
            .RunAsync();

    // The collection of a `foreach` is evaluated once, before the loop.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachCollection()
        => ExtractVariableCase.InDirectory("success/foreach-collection")
            .Named("numbers")
            .RunAsync();

    // The value of a `switch` statement is evaluated once, before any section is chosen.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task SwitchValue()
        => ExtractVariableCase.InDirectory("success/switch-value")
            .Named("next")
            .RunAsync();

    // The arguments of a constructor are evaluated before it runs, and the one before the selection is a constant.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task ConstructorArgument()
        => ExtractVariableCase.InDirectory("success/constructor-argument")
            .Named("value")
            .RunAsync();

    // The first element is a parameter that nothing writes, so it can be read after the selection.
    [Fact]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task ArrayElement()
        => ExtractVariableCase.InDirectory("success/array-element")
            .Named("value")
            .RunAsync();

    // Making a delegate runs nothing, and the lambda reads the variable only when it is called.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaBefore()
        => ExtractVariableCase.InDirectory("success/lambda-before")
            .Named("value")
            .RunAsync();

    // The selection reads a variable that nothing can change, so it gives the same before the call.
    [Fact]
    [Spec("C# spec §12.10.2 Multiplication operator")]
    public Task ArithmeticAfterCall()
        => ExtractVariableCase.InDirectory("success/arithmetic-after-call")
            .Named("value")
            .RunAsync();

    // Nothing can write the readonly field after the constructor, whatever the selection runs.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ReadonlyFieldBefore()
        => ExtractVariableCase.InDirectory("success/readonly-field-before")
            .Named("value")
            .RunAsync();

    // The assignment writes the property after the value is evaluated, and `this` is never null.
    [Fact]
    [Spec("C# spec §12.24.2 Simple assignment")]
    public Task AssignedToMemberOfThis()
        => ExtractVariableCase.InDirectory("success/assigned-to-member-of-this")
            .Named("value")
            .RunAsync();
}
