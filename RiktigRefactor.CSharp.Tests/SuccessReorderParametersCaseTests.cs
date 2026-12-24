using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessReorderParametersCaseTests
{
    static readonly Dictionary<string, IReadOnlyList<string>> LibraryAndApp = new(StringComparer.Ordinal) { ["Library"] = [], ["App"] = ["Library"] };

    // The specification's example: a literal and a variable change places.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task IndependentArguments()
        => ReorderParametersCase.InDirectory("basic/independent-arguments")
            .WithOrder("sku", "qty", "price")
            .RunAsync();

    // Calls in other files change too, and the cursor can be on one of them.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task MultipleFiles()
        => ReorderParametersCase.InDirectory("basic/multiple-files")
            .WithOrder("qty", "price")
            .RunAsync();

    // The receiver is evaluated first, before and after.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task InstanceMethod()
        => ReorderParametersCase.InDirectory("basic/instance-method")
            .WithOrder("to", "from")
            .RunAsync();

    // Arguments that have names already reach the same parameters, in or out of order; only those without one move.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task NamedArguments()
        => ReorderParametersCase.InDirectory("basic/named-arguments")
            .WithOrder("sku", "qty", "price")
            .RunAsync();

    // `Pack("b", 2)` leaves out `note`, which now comes before `count`, so `count` needs its name.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task OmittedOptional()
        => ReorderParametersCase.InDirectory("basic/omitted-optional")
            .WithOrder("item", "note", "count")
            .NaiveShouldFail()
            .RunAsync();

    // With parameters of the same type, a call that is left alone still compiles.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task OmittedOptionalOfSameType()
        => ReorderParametersCase.InDirectory("basic/omitted-optional-of-same-type")
            .WithOrder("item", "height", "width")
            .NaiveShouldFail()
            .RunAsync();

    // Every way to call a constructor: `new`, `new()` with a target type, `this(...)`, `base(...)` and the base arguments of a primary constructor.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task Constructors()
        => ReorderParametersCase.InDirectory("basic/constructors")
            .WithOrder("y", "x")
            .RunAsync();

    // The cursor is on a creation, which names the type or nothing.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task CursorOnNew()
        => ReorderParametersCase.InDirectory("basic/cursor-on-new")
            .WithOrder("y", "x")
            .RunAsync();

    // A creation with a target type has only the keyword to put the cursor on.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task CursorOnTargetTypedNew()
        => ReorderParametersCase.InDirectory("basic/cursor-on-target-typed-new")
            .WithOrder("y", "x")
            .RunAsync();

    // The cursor is on `base`.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task CursorOnConstructorInitializer()
        => ReorderParametersCase.InDirectory("basic/cursor-on-constructor-initializer")
            .WithOrder("y", "x")
            .RunAsync();

    // A variable passed by `ref`, `out` or `in` can change places with a value, and a new variable is still declared by the call.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task ReferenceParameters()
        => ReorderParametersCase.InDirectory("basic/reference-parameters")
            .WithOrder("last", "first", "rest")
            .RunAsync();

    // Two variables of the same type passed by reference.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task SwappedReferenceParameters()
        => ReorderParametersCase.InDirectory("basic/swapped-reference-parameters")
            .WithOrder("second", "first")
            .RunAsync();

    // The receiver is not listed and stays first, whether the call writes it before the dot or as an argument.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ExtensionMethod()
        => ReorderParametersCase.InDirectory("basic/extension-method")
            .WithOrder("suffix", "prefix")
            .NaiveShouldFail()
            .RunAsync();

    // The elements of a `params` array stay last; so does an array passed as one argument.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task Params()
        => ReorderParametersCase.InDirectory("basic/params")
            .WithOrder("level", "name", "values")
            .NaiveShouldFail()
            .RunAsync();

    // A comment moves with the argument or parameter it is next to.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task Comments()
        => ReorderParametersCase.InDirectory("basic/comments")
            .WithOrder("sku", "qty", "price")
            .RunAsync();

    // A documentation comment that spells the types of the parameters changes with them.
    [Fact]
    [Spec("C# spec §D.3.13 <see>")]
    public Task Documentation()
        => ReorderParametersCase.InDirectory("basic/documentation")
            .WithOrder("sku", "qty", "price")
            .RunAsync();

    // The recursive call is in the body of the changed method.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task Recursive()
        => ReorderParametersCase.InDirectory("basic/recursive")
            .WithOrder("total", "count")
            .RunAsync();

    // A call in an argument of another call to the same method changes too, whether the outer call moves the argument or names it.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task NestedCalls()
        => ReorderParametersCase.InDirectory("basic/nested-calls")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A local function, called before and after its declaration.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => ReorderParametersCase.InDirectory("basic/local-function")
            .WithOrder("right", "left")
            .RunAsync();

    // The type arguments are inferred from the same arguments.
    [Fact]
    [Spec("C# spec §12.6.3 Type inference")]
    public Task GenericMethod()
        => ReorderParametersCase.InDirectory("basic/generic-method")
            .WithOrder("second", "first")
            .RunAsync();

    // A parameter named like a keyword is written with `@` before the argument, and may be given without it.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task KeywordName()
        => ReorderParametersCase.InDirectory("basic/keyword-name")
            .WithOrder("name", "class")
            .NaiveShouldFail()
            .RunAsync();

    // `nameof` does not depend on the parameters.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameOf()
        => ReorderParametersCase.InDirectory("basic/name-of")
            .WithOrder("qty", "price")
            .RunAsync();

    // A static method is called only by its name, so it may be named like one that a collection initializer calls.
    [Fact]
    [Spec("C# spec §12.8.17.4 Collection initializers")]
    public Task StaticMethodNamedAdd()
        => ReorderParametersCase.InDirectory("basic/static-method-named-add")
            .WithOrder("right", "left")
            .RunAsync();

    // The compiler fills in the same caller information for the parameters that a call leaves out.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerInfoParameter()
        => ReorderParametersCase.InDirectory("basic/caller-info-parameter")
            .WithOrder("x", "text", "member")
            .RunAsync();

    // `Show` receives the text of its argument, which changes; the caller allowed that.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerInfoAllowed()
        => ReorderParametersCase.InDirectory("basic/caller-info-allowed")
            .WithOrder("right", "left")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:12")
            .RunAsync();

    // The other overload keeps its calls.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadWithOtherParameters()
        => ReorderParametersCase.InDirectory("basic/overload-with-other-parameters")
            .WithOrder("qty", "price")
            .RunAsync();

    // A call in another project of the solution.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task TwoProjects()
        => ReorderParametersCase.InDirectory("basic/two-projects")
            .InProjects(LibraryAndApp)
            .WithOrder("qty", "price")
            .RunAsync();

    // The constructor of a generic class, called with several type arguments.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task GenericClass()
        => ReorderParametersCase.InDirectory("basic/generic-class")
            .WithOrder("name", "value")
            .RunAsync();

    // A local function of top-level statements, whose variables are in no member.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task TopLevelStatements()
        => ReorderParametersCase.InDirectory("basic/top-level-statements")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // A call of a local function is bound when it is compiled, also with a dynamic argument.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicArgumentOfLocalFunction()
        => ReorderParametersCase.InDirectory("basic/dynamic-argument-of-local-function")
            .WithOrder("right", "left")
            .RunAsync();

    // A name before an argument is not read as the format of the interpolation around the call.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task InterpolatedString()
        => ReorderParametersCase.InDirectory("basic/interpolated-string")
            .WithOrder("right", "left")
            .NaiveShouldFail()
            .RunAsync();

    // The elements of a `params` span or list stay last too.
    [Fact]
    [Spec("C# 13 feature spec: Params collections")]
    public Task ParamsCollection()
        => ReorderParametersCase.InDirectory("basic/params-collection")
            .WithOrder("level", "name", "values")
            .NaiveShouldFail()
            .RunAsync();

    // A description for people can have a word that is also the name of the function.
    [Fact]
    [Spec("C# spec §23.1 General")]
    public Task NameInDescription()
        => ReorderParametersCase.InDirectory("basic/name-in-description")
            .WithOrder("right", "left")
            .RunAsync();

    // `await` is a keyword only in an async function, and is always written with `@` before the argument.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task ParameterNamedAwait()
        => ReorderParametersCase.InDirectory("basic/parameter-named-await")
            .WithOrder("name", "await")
            .NaiveShouldFail()
            .RunAsync();
}
