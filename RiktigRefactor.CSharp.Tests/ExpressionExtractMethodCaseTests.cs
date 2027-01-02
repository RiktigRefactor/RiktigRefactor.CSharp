using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ExpressionExtractMethodCaseTests
{
    // The example from the specification: locals become parameters of the new method.
    [Fact]
    [Spec("C# spec §12.13.2 Multiplication operator")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task Arithmetic()
        => ExtractMethodCase.InDirectory("expression/arithmetic").RunAsync();

    // With the option, the changed argument text is reported at the call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => ExtractMethodCase.InDirectory("expression/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:6")
            .RunAsync();

    // The trace shows the extracted operands still run between the ones before and after them.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrder()
        => ExtractMethodCase.InDirectory("expression/evaluation-order").RunAsync();

    // The method returns int, and the int-to-long conversion still happens after it.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task ImplicitNumericConversion()
        => ExtractMethodCase.InDirectory("expression/implicit-numeric-conversion").RunAsync();

    // A property, through implicit `this`, and a field, through explicit `this`, are both reached through the `this` of the instance method.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task InstanceMembers()
        => ExtractMethodCase.InDirectory("expression/instance-members").RunAsync();

    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NoVariables()
        => ExtractMethodCase.InDirectory("expression/no-variables").RunAsync();

    // The call replaces the right operand, so it still runs only when the left operand is true.
    [Fact]
    [Spec("C# spec §12.17.2 Boolean conditional logical operators")]
    public Task ShortCircuit()
        => ExtractMethodCase.InDirectory("expression/short-circuit").RunAsync();

    // The selection is a whole argument, which has the same span as the argument itself.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task WholeArgument()
        => ExtractMethodCase.InDirectory("expression/whole-argument").RunAsync();

    // The expression has the type `StringBuilder?` of its `var` operands, but is not null, so the method returns `StringBuilder`.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NotNullNullableExpression()
        => ExtractMethodCase.InDirectory("expression/not-null-nullable-expression").RunAsync();

    // `var` binds to the tuple type, which the literal declares with its element names, so after extracting, the method's return type declares it instead.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task NamedTupleLiteral()
        => ExtractMethodCase.InDirectory("expression/named-tuple-literal").RunAsync();

    // An element name inferred from a variable is kept in the return type.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task InferredTupleName()
        => ExtractMethodCase.InDirectory("expression/inferred-tuple-name").RunAsync();

    // Of the two `Select` methods, only one takes a delegate with one parameter, so the lambda's parameter type can't choose another.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaArgumentOfOneOverload()
        => ExtractMethodCase.InDirectory("expression/lambda-argument-of-one-overload").RunAsync();

    // Only `Apply` gives the lambda's parameter its type, and it has one candidate; `Describe` chooses by the type of the call, which does not depend on the lambda's body.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task LambdaInOneOverloadInsideOverloadedCall()
        => ExtractMethodCase.InDirectory("expression/lambda-in-one-overload-inside-overloaded-call").RunAsync();

    // `limit` is assigned only where it is declared, so the lambda that captures it sees the same value as the method's copy.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedVariableNeverChanged()
        => ExtractMethodCase.InDirectory("expression/captured-variable-never-changed").RunAsync();

    // The deferred query captures the method's copy of `limit`, which has the value `limit` keeps.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedByLinqLambda()
        => ExtractMethodCase.InDirectory("expression/captured-by-linq-lambda").RunAsync();

    // The indexer of a string gives a value.
    [Fact]
    [Spec("C# spec §12.8.12 Element access")]
    public Task IndexFromEndOfString()
        => ExtractMethodCase.InDirectory("expression/index-from-end-of-string").RunAsync();

    // A range of an array is a new array, unlike an element, which is a variable.
    [Fact]
    [Spec("C# spec §12.8.12 Element access")]
    public Task RangeOfArray()
        => ExtractMethodCase.InDirectory("expression/range-of-array").RunAsync();

    // The compiler calls `Substring`, which gives a value.
    [Fact]
    [Spec("C# spec §12.8.12 Element access")]
    public Task RangeOfString()
        => ExtractMethodCase.InDirectory("expression/range-of-string").RunAsync();

    // The method returns a copy, and the struct that the constructor keeps a pointer to ends with the method, as before.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task ReturnedStructWhoseConstructorKeepsAddress()
        => ExtractMethodCase.InDirectory("expression/returned-struct-whose-constructor-keeps-address")
            .RunAsync();

    // The constructor only assigns the fields of the new struct.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task NewStructWithCodeBesideUnsafeCode()
        => ExtractMethodCase.InDirectory("expression/new-struct-with-code-beside-unsafe-code")
            .RunAsync();
}
