using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ScopeExtractMethodCaseTests
{
    // A local constant exists only in the method that declares it, and as a parameter it would no longer be a constant.
    [Fact]
    [Spec("C# spec §13.6.3 Local constant declarations")]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantLocal()
        => ExtractMethodCase.InDirectory("scope/constant-local")
            .ExpectRefusal("uses-local-declaration")
            .RunAsync();

    // `field` means the backing field only in the property's accessors.
    [Fact]
    [Spec("C# feature: field-backed properties")]
    public Task FieldKeyword()
        => ExtractMethodCase.InDirectory("scope/field-keyword")
            .ExpectRefusal("uses-local-declaration")
            .RunAsync();

    // Only a constructor may assign a property that has no setter.
    [Fact]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task GetterOnlyPropertyInConstructor()
        => ExtractMethodCase.InDirectory("scope/getter-only-property-in-constructor")
            .ExpectRefusal("assigns-readonly-member")
            .RunAsync();

    // Only a constructor or an `init` accessor may assign an `init`-only property of `this`.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task InitOnlyPropertyInConstructor()
        => ExtractMethodCase.InDirectory("scope/init-only-property-in-constructor")
            .ExpectRefusal("assigns-readonly-member")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task LocalFunctionAsDelegate()
        => ExtractMethodCase.InDirectory("scope/local-function-as-delegate")
            .ExpectRefusal("uses-local-declaration")
            .RunAsync();

    // A local function exists only in the method that declares it.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionCalled()
        => ExtractMethodCase.InDirectory("scope/local-function-called")
            .ExpectRefusal("uses-local-declaration")
            .RunAsync();

    // A local function the selection declares and nothing else uses moves with it.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionDeclaredInside()
        => ExtractMethodCase.InDirectory("scope/local-function-declared-inside").RunAsync();

    // `nameof` names the local without reading it, so it is not a parameter, and the method has nothing with that name.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameofOnly()
        => ExtractMethodCase.InDirectory("scope/nameof-only")
            .ExpectRefusal("uses-local-declaration")
            .RunAsync();

    // The local is read too, so it is a parameter, and `nameof` names the parameter, which has the same name.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameofPassedVariable()
        => ExtractMethodCase.InDirectory("scope/nameof-passed-variable").RunAsync();

    // The method is in the same nested type, so a private member of the enclosing type is still accessible.
    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    [Spec("C# spec §15.3.9 Nested types")]
    public Task PrivateMemberOfEnclosingType()
        => ExtractMethodCase.InDirectory("scope/private-member-of-enclosing-type").RunAsync();

    // Only a constructor may assign a readonly field.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ReadonlyFieldInConstructor()
        => ExtractMethodCase.InDirectory("scope/readonly-field-in-constructor")
            .ExpectRefusal("assigns-readonly-member")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task ReadonlyFieldIncrement()
        => ExtractMethodCase.InDirectory("scope/readonly-field-increment")
            .ExpectRefusal("assigns-readonly-member")
            .RunAsync();

    // Reading a readonly field is allowed anywhere.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ReadonlyFieldReadInConstructor()
        => ExtractMethodCase.InDirectory("scope/readonly-field-read-in-constructor").RunAsync();

    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticReadonlyFieldInStaticConstructor()
        => ExtractMethodCase.InDirectory("scope/static-readonly-field-in-static-constructor")
            .ExpectRefusal("assigns-readonly-member")
            .RunAsync();
}
