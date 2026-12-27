using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalReorderParametersCaseTests
{
    // The elements of a `params` array can't be named, and neither can what is before them. Every such call is reported, and none is changed.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task ParamsElements()
        => ReorderParametersCase.InDirectory("refuse/params-elements")
            .WithOrder("level", "name", "values")
            .ExpectRefusal("evaluation-order")
            .RefusedAt("Program.cs:12", "Program.cs:14")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler keeps named arguments in temporary variables, and can't keep a reference in one while another argument waits.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.9.8 Await expressions")]
    public Task ReferenceAndAwait()
        => ReorderParametersCase.InDirectory("refuse/reference-and-await")
            .WithOrder("right", "left")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The delegate would pass its arguments to the wrong parameters, and still compile.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => ReorderParametersCase.InDirectory("refuse/method-group")
            .WithOrder("right", "left")
            .ExpectRefusal("method-group-reference")
            .NaiveShouldFail()
            .RunAsync();

    // The override would keep the old order, and still override.
    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task VirtualMethod()
        => ReorderParametersCase.InDirectory("refuse/virtual-method")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // A call through the base class would pass the arguments to the wrong parameters.
    [Fact]
    [Spec("C# spec §15.6.5 Override methods")]
    public Task Override()
        => ReorderParametersCase.InDirectory("refuse/override")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-dispatch")
            .RunAsync();

    // The implementation would keep the old order, and still implement the member.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task InterfaceMember()
        => ReorderParametersCase.InDirectory("refuse/interface-member")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // A method that implements an interface member explicitly.
    [Fact]
    [Spec("C# spec §18.6.2 Explicit interface member implementations")]
    public Task ExplicitImplementation()
        => ReorderParametersCase.InDirectory("refuse/explicit-implementation")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-dispatch")
            .RunAsync();

    // The method implements an interface member only for a derived class.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task ImplementationThroughDerivedClass()
        => ReorderParametersCase.InDirectory("refuse/implementation-through-derived-class")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-dispatch")
            .RunAsync();

    // With the new order, the method would fill a slot that a default implementation fills now.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task BecomesInterfaceImplementation()
        => ReorderParametersCase.InDirectory("refuse/becomes-interface-implementation")
            .WithOrder("count", "text")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Both declarations would have to change.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task PartialMethod()
        => ReorderParametersCase.InDirectory("refuse/partial-method")
            .WithOrder("right", "left")
            .ExpectRefusal("unsupported-function")
            .RunAsync();

    // The order of a record's parameters is also that of its deconstruction.
    [Fact]
    [Spec("C# spec §15.16.3 Positional records")]
    public Task PrimaryConstructor()
        => ReorderParametersCase.InDirectory("refuse/primary-constructor")
            .WithOrder("Y", "X")
            .ExpectRefusal("unsupported-function")
            .RunAsync();

    // The language calls an operator by the position of its operands.
    [Fact]
    [Spec("C# spec §15.10.3 Binary operators")]
    public Task Operator()
        => ReorderParametersCase.InDirectory("refuse/operator")
            .WithOrder("right", "left")
            .ExpectRefusal("unsupported-function")
            .RunAsync();

    // The compiler also makes a static method of a member of an `extension` block.
    [Fact]
    [Spec("C# 14 feature spec: Extensions")]
    public Task ExtensionBlock()
        => ReorderParametersCase.InDirectory("refuse/extension-block")
            .WithOrder("suffix", "prefix")
            .ExpectRefusal("unsupported-function")
            .RunAsync();

    // The method is not in the workspace.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task LibraryMethod()
        => ReorderParametersCase.InDirectory("refuse/library-method")
            .WithOrder("length", "startIndex")
            .ExpectRefusal("unsupported-function")
            .RunAsync();

    // A deconstruction calls `Deconstruct` without naming it.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task Deconstruct()
        => ReorderParametersCase.InDirectory("refuse/deconstruct")
            .WithOrder("y", "x")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // A collection initializer calls `Add` without naming it.
    [Fact]
    [Spec("C# spec §12.8.17.4 Collection initializers")]
    public Task CollectionInitializer()
        => ReorderParametersCase.InDirectory("refuse/collection-initializer")
            .WithOrder("text", "number")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // A query over a type calls its static methods.
    [Fact]
    [Spec("C# spec §12.20.3.1 General")]
    public Task QueryOnType()
        => ReorderParametersCase.InDirectory("refuse/query-on-type")
            .WithOrder("unused", "selector")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler creates the handler, with its arguments by position.
    [Fact]
    [Spec("C# 10 feature spec: Improved interpolated strings")]
    public Task InterpolatedStringHandler()
        => ReorderParametersCase.InDirectory("refuse/interpolated-string-handler")
            .WithOrder("count", "length")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // Code that reads the attribute passes its values by position.
    [Fact]
    [Spec("C# spec §23.1 General")]
    public Task UnknownAttribute()
        => ReorderParametersCase.InDirectory("refuse/unknown-attribute")
            .WithOrder("right", "left")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute passes an earlier argument to the handler of a later one.
    [Fact]
    [Spec("C# 10 feature spec: Improved interpolated strings")]
    public Task InterpolatedStringHandlerArgument()
        => ReorderParametersCase.InDirectory("refuse/interpolated-string-handler-argument")
            .WithOrder("text", "enabled")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // A library finds the method by the name in the attribute, as test frameworks do.
    [Fact]
    [Spec("C# spec §23.1 General")]
    public Task AttributeNamesMethod()
        => ReorderParametersCase.InDirectory("refuse/attribute-names-method")
            .WithOrder("right", "left")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime matches the types of the parameters, which are the same in the new order.
    [Fact]
    [Spec(".NET API: UnsafeAccessorAttribute")]
    public Task UnsafeAccessor()
        => ReorderParametersCase.InDirectory("refuse/unsafe-accessor")
            .WithOrder("right", "left")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // An accessor for a constructor names no member.
    [Fact]
    [Spec(".NET API: UnsafeAccessorAttribute")]
    public Task UnsafeAccessorOfConstructor()
        => ReorderParametersCase.InDirectory("refuse/unsafe-accessor-of-constructor")
            .WithOrder("y", "x")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Code can read the arguments of an attribute by their position.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeConstructor()
        => ReorderParametersCase.InDirectory("refuse/attribute-constructor")
            .WithOrder("last", "first")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The runtime binds the call, which still finds the method.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCall()
        => ReorderParametersCase.InDirectory("refuse/dynamic-call")
            .WithOrder("right", "left")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime chooses the constructor, because an argument is dynamic.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicArgumentOfConstructor()
        => ReorderParametersCase.InDirectory("refuse/dynamic-argument-of-constructor")
            .WithOrder("y", "x")
            .ExpectRefusal("dynamic-access-possible")
            .RunAsync();

    // Code that reads the tree sees the arguments by position.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTree()
        => ReorderParametersCase.InDirectory("refuse/expression-tree")
            .WithOrder("right", "left")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has a call that is not seen here.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DisabledCall()
        => ReorderParametersCase.InDirectory("refuse/disabled-call")
            .WithOrder("right", "left")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A constructor can be called without its name.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DisabledConstructorInitializer()
        => ReorderParametersCase.InDirectory("refuse/disabled-constructor-initializer")
            .WithOrder("y", "x")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Without the overload in the `#if`, the second call means the changed method.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task OverloadInConditionalCode()
        => ReorderParametersCase.InDirectory("refuse/overload-in-conditional-code")
            .WithOrder("right", "left")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // One of the arguments depends on the configuration.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveBetweenArguments()
        => ReorderParametersCase.InDirectory("refuse/directive-between-arguments")
            .WithOrder("right", "left")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // An overload has the new signature.
    [Fact]
    [Spec("C# spec §7.6 Signatures and overloading")]
    public Task CollidingOverload()
        => ReorderParametersCase.InDirectory("refuse/colliding-overload")
            .WithOrder("count", "text")
            .ExpectRefusal("conflicting-declaration")
            .NaiveShouldFail()
            .RunAsync();

    // `Show(1, "a")` calls the other overload, and would fit the changed one better.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OtherCallCaptured()
        => ReorderParametersCase.InDirectory("refuse/other-call-captured")
            .WithOrder("count", "text")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The same for constructors, where no name shows which one is called.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OtherConstructorCallCaptured()
        => ReorderParametersCase.InDirectory("refuse/other-constructor-call-captured")
            .WithOrder("count", "text")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // With its arguments swapped, the call would fit the other overload better.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task RewrittenCallSelectsOverload()
        => ReorderParametersCase.InDirectory("refuse/rewritten-call-selects-overload")
            .WithOrder("right", "left")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // `Show` receives the text of its argument, which would change.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerInfo()
        => ReorderParametersCase.InDirectory("refuse/caller-info")
            .WithOrder("right", "left")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The file would be generated again.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task GeneratedFile()
        => ReorderParametersCase.InDirectory("refuse/generated-file")
            .WithOrder("right", "left")
            .ExpectRefusal("generated-code")
            .RunAsync();

    // A parameter is missing.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task MissingName()
        => ReorderParametersCase.InDirectory("refuse/missing-name")
            .WithOrder("sku", "qty")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // A name is not that of a parameter.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task UnknownName()
        => ReorderParametersCase.InDirectory("refuse/unknown-name")
            .WithOrder("sku", "qty", "cost")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // A name is given twice.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task RepeatedName()
        => ReorderParametersCase.InDirectory("refuse/repeated-name")
            .WithOrder("sku", "qty", "qty")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // Nothing would change.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task UnchangedOrder()
        => ReorderParametersCase.InDirectory("refuse/unchanged-order")
            .WithOrder("sku", "price", "qty")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // A `params` parameter must be the last one.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task ParamsNotLast()
        => ReorderParametersCase.InDirectory("refuse/params-not-last")
            .WithOrder("values", "name")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // A parameter without a default value can't follow one that has it.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task RequiredAfterOptional()
        => ReorderParametersCase.InDirectory("refuse/required-after-optional")
            .WithOrder("count", "item")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // The receiver of an extension method stays first.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ReceiverListed()
        => ReorderParametersCase.InDirectory("refuse/receiver-listed")
            .WithOrder("prefix", "text")
            .ExpectRefusal("invalid-order")
            .RunAsync();

    // The cursor is on a parameter.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task NotAFunction()
        => ReorderParametersCase.InDirectory("refuse/not-a-function")
            .WithOrder("right", "left")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // `with(...)` in a collection expression calls the constructor, which it does not name.
    [Fact]
    [Spec("C# 15 feature spec: Collection expression arguments")]
    public Task CollectionExpressionArguments()
        => ReorderParametersCase.InDirectory("refuse/collection-expression-arguments")
            .WithOrder("end", "start")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds the method by its name and passes the arguments by position.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbolReflection()
        => ReorderParametersCase.InDirectory("refuse/string-names-symbol-reflection")
            .WithOrder("second", "first")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has another parameter.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInParameters()
        => ReorderParametersCase.InDirectory("refuse/directive-in-parameters")
            .WithOrder("right", "left")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // One string has the full name of the type, and another one the name of the method, and reflection gets them later.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameAndTypeKeptApart()
        => ReorderParametersCase.InDirectory("refuse/name-and-type-kept-apart")
            .WithOrder("second", "first")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}
