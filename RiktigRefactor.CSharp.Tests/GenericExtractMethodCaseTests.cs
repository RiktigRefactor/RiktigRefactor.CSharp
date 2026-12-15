using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class GenericExtractMethodCaseTests
{
    // The tool does not write the `allows ref struct` anti-constraint.
    [Fact]
    [Spec("C# feature: allows ref struct")]
    public Task AllowsRefStruct()
        => ExtractMethodCase.InDirectory("generic/allows-ref-struct")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // A type parameter of the class is in scope in the new method as it is.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task ClassTypeParameter()
        => ExtractMethodCase.InDirectory("generic/class-type-parameter").RunAsync();

    // A constraint mentions a type parameter the selection does not, so that one is declared again too.
    [Fact]
    [Spec("C# spec §15.2.5 Type parameter constraints")]
    public Task ConstraintNamesAnotherTypeParameter()
        => ExtractMethodCase.InDirectory("generic/constraint-names-another-type-parameter").RunAsync();

    // Each kind of constraint is written again.
    [Fact]
    [Spec("C# spec §15.2.5 Type parameter constraints")]
    public Task Constraints()
        => ExtractMethodCase.InDirectory("generic/constraints").RunAsync();

    // The compiler keeps one delegate for a lambda for each set of type arguments of the method it is in.
    // The selection mentions no type parameter, but the method takes it, so there is still one delegate for each.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaTakesEveryTypeParameter()
        => ExtractMethodCase.InDirectory("generic/lambda-takes-every-type-parameter").RunAsync();

    // No other place in the method converts `Make<T>`, so the delegate that the new method keeps for each type argument is shared with nothing.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroupAloneInGenericMethod()
        => ExtractMethodCase.InDirectory("generic/method-group-alone-in-generic-method").RunAsync();

    // The type parameters are declared outermost first, each with its constraint.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §15.2.5 Type parameter constraints")]
    public Task LocalFunctionAndMethodTypeParameters()
        => ExtractMethodCase.InDirectory("generic/local-function-and-method-type-parameters").RunAsync();

    // A type parameter of a local function is declared again like one of the method.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionTypeParameter()
        => ExtractMethodCase.InDirectory("generic/local-function-type-parameter").RunAsync();

    // The method declares the type parameter again, and the call names it.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task MethodTypeParameter()
        => ExtractMethodCase.InDirectory("generic/method-type-parameter").RunAsync();

    // The method's `T` hides the class's, and the new method's `T` hides it in the same way.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    [Spec("C# spec §7.7 Scopes")]
    public Task MethodTypeParameterHidesClassTypeParameter()
        => ExtractMethodCase.InDirectory("generic/method-type-parameter-hides-class-type-parameter").RunAsync();

    // The lambda needs every type parameter around it, but the local function's `T` hides the method's, and one method can't declare both.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §7.7 Scopes")]
    public Task TypeParameterNamedLikeOuter()
        => ExtractMethodCase.InDirectory("generic/type-parameter-named-like-outer")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // No argument has the type parameter, so the call could not infer it: it names it.
    [Fact]
    [Spec("C# spec §12.8.18 The typeof operator")]
    [Spec("C# spec §12.6.3 Type inference")]
    public Task TypeParameterOnlyInBody()
        => ExtractMethodCase.InDirectory("generic/type-parameter-only-in-body").RunAsync();

    // Only the type parameter the selection mentions is declared again.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task UnusedTypeParameterLeftOut()
        => ExtractMethodCase.InDirectory("generic/unused-type-parameter-left-out").RunAsync();
}
