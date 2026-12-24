using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ConvertToInstanceMethodCaseTests
{
    // `count` is read before the query in the receiver assigns it today, and would be read after it.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderLocalAssignedByQuery()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order-local-assigned-by-query")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The specification's example; `Discount` is found through `Pricing`, so it is qualified.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    [Spec("C# spec §12.8.14 This access")]
    public Task SpecExample()
        => ConvertToInstanceMethodCase.InDirectory("basic/spec-example")
            .WithReceiver("order")
            .RunAsync();

    // The receiver is the second parameter, and named arguments are written in either order; every argument before the receiver is independent of it.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task ReceiverSecondAndNamed()
        => ConvertToInstanceMethodCase.InDirectory("basic/receiver-second-and-named")
            .WithReceiver("order")
            .RunAsync();

    // `Repeat(node, times - 1)` in the body becomes `this.Repeat(times - 1)`.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task RecursiveCall()
        => ConvertToInstanceMethodCase.InDirectory("basic/recursive-call")
            .WithReceiver("node")
            .RunAsync();

    // The method moves to a type in another file; `nameof` and the cref now name it through `Order`.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    [Spec("C# spec §D.4.2 ID string format")]
    public Task NameofAndOtherFile()
        => ConvertToInstanceMethodCase.InDirectory("basic/nameof-and-other-file")
            .WithReceiver("order")
            .RunAsync();

    // `Quantity()` runs before `new Order(...)` today, and would run after it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrder()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // `this` in a struct is a value, which the receiver changes by calling another method.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderOfStructThis()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order-struct-this")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A parameter of a primary constructor is a field, which another method changes.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderOfPrimaryConstructorParameter()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order-primary-constructor-parameter")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The receiver writes the variable by another name.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderOfVariableBehindReference()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order-variable-behind-reference")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // An extension method with a `ref` receiver writes the variable, without a `ref` at the call.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderOfVariableThatExtensionChanges()
        => ConvertToInstanceMethodCase.InDirectory("refuse/evaluation-order-extension-changes-receiver")
            .WithReceiver("order")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The body never uses `order`, so a null argument works today; an instance call would throw.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task NullReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/null-receiver")
            .WithReceiver("order")
            .ExpectRefusal("receiver-may-be-null")
            .NaiveShouldFail()
            .RunAsync();

    // `special.Label()` would bind to the subclass's method instead of the moved one.
    [Fact]
    [Spec("C# spec §7.7.2.3 Hiding through inheritance")]
    public Task SubclassHasMember()
        => ConvertToInstanceMethodCase.InDirectory("refuse/subclass-has-member")
            .WithReceiver("order")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.7.2.3 Hiding through inheritance")]
    public Task BaseHasMember()
        => ConvertToInstanceMethodCase.InDirectory("refuse/base-has-member")
            .WithReceiver("order")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => ConvertToInstanceMethodCase.InDirectory("refuse/method-group")
            .WithReceiver("order")
            .ExpectRefusal("method-group-reference")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task ReceiverAssigned()
        => ConvertToInstanceMethodCase.InDirectory("refuse/receiver-assigned")
            .WithReceiver("order")
            .ExpectRefusal("receiver-written")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter is a copy; `this` in a struct would be the caller's variable.
    [Fact]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/struct-receiver")
            .WithReceiver("counter")
            .ExpectRefusal("unsupported-receiver")
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.7.3 Evaluation of lambda expression conversions to expression tree types")]
    public Task ExpressionTree()
        => ConvertToInstanceMethodCase.InDirectory("refuse/expression-tree")
            .WithReceiver("order")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task UnknownParameter()
        => ConvertToInstanceMethodCase.InDirectory("refuse/unknown-parameter")
            .WithReceiver("customer")
            .ExpectRefusal("invalid-receiver")
            .RunAsync();

    // The method moves to `Order.cs`, so `[CallerFilePath]` would pass another file.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    public Task CallerFilePath()
        => ConvertToInstanceMethodCase.InDirectory("refuse/caller-file-path")
            .WithReceiver("order")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // `order.Quantity` becomes `this.Quantity`, which changes the argument's text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/caller-argument-expression-receiver")
            .WithReceiver("order")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // With the option, the file path and argument text in the body, and the text around a rewritten call, are each reported.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoChangesAllowed()
        => ConvertToInstanceMethodCase.InDirectory("basic/caller-info-changes-allowed")
            .WithReceiver("order")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Pricing.cs:5", "Pricing.cs:6", "Program.cs:7")
            .RunAsync();

    // The method moves within its file and keeps its name; arguments that don't use the receiver keep their text, and the line is not compared.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerInfoUnchanged()
        => ConvertToInstanceMethodCase.InDirectory("basic/caller-info-unchanged")
            .WithReceiver("order")
            .RunAsync();

    // The new instance method would implement the interface member that has a default.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task InterfaceMemberWithDefault()
        => ConvertToInstanceMethodCase.InDirectory("refuse/interface-member-with-default")
            .WithReceiver("order")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The call of the static method runs the static constructor of its type; a call on the order would not.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticConstructor()
        => ConvertToInstanceMethodCase.InDirectory("refuse/static-constructor")
            .WithReceiver("order")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The method locks its type; an instance method would lock the order.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task Synchronized()
        => ConvertToInstanceMethodCase.InDirectory("refuse/synchronized")
            .WithReceiver("order")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds the static method by its name and passes the receiver.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => ConvertToInstanceMethodCase.InDirectory("refuse/string-names-symbol")
            .WithReceiver("program")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Each delegate has a target of its own, which holds the parameter; those that capture `this` would have the same one.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task LambdaCapturesOnlyTheReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/lambda-captures-only-the-receiver")
            .WithReceiver("program")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute makes something else call the method, as those of a test framework do.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeThatMayCall()
        => ConvertToInstanceMethodCase.InDirectory("refuse/attribute-that-may-call")
            .WithReceiver("program")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // A local variable is not a method.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NoSymbolCursorOnLocal()
        => ConvertToInstanceMethodCase.InDirectory("refuse/no-symbol-cursor-on-local")
            .WithReceiver("order")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A generic method is not supported.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task NotStaticMethodGeneric()
        => ConvertToInstanceMethodCase.InDirectory("refuse/not-static-method-generic")
            .WithReceiver("order")
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // Each constructed type has a method of its own.
    [Fact]
    [Spec("C# spec §15.5.2 Static and instance fields")]
    public Task GenericTypeOfMethod()
        => ConvertToInstanceMethodCase.InDirectory("refuse/generic-type-of-method")
            .WithReceiver("order")
            .ExpectRefusal("generic-type")
            .RunAsync();

    // The method works for one constructed type, and would be in all of them.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task GenericTypeOfReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/generic-type-of-receiver")
            .WithReceiver("order")
            .ExpectRefusal("generic-type")
            .RunAsync();

    // `this` is not the variable of the caller.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task InvalidReceiverByReference()
        => ConvertToInstanceMethodCase.InDirectory("refuse/invalid-receiver-by-reference")
            .WithReceiver("order")
            .ExpectRefusal("invalid-receiver")
            .RunAsync();

    // The compiler would find an instance method named `Add` for a collection initializer.
    [Fact]
    [Spec("C# spec §12.8.17.4 Collection initializers")]
    public Task ImplicitReferenceAdd()
        => ConvertToInstanceMethodCase.InDirectory("refuse/implicit-reference-add")
            .WithReceiver("order")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // The compiler keeps one delegate of a static method for all the code of a type, and the method would go to another one.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodIdentityObservableSharedDelegate()
        => ConvertToInstanceMethodCase.InDirectory("refuse/method-identity-observable-shared-delegate")
            .WithReceiver("order")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // A game engine calls methods such as `Update` on types that derive from its own, by name, and the tool does not know all the names.
    [Fact]
    [Spec("C# spec §15.6.1 General (methods)")]
    public Task EngineCallsByName()
        => ConvertToInstanceMethodCase.InDirectory("refuse/engine-calls-by-name")
            .WithReceiver("player")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // The argument is converted to the class, and a receiver would not be.
    [Fact]
    [Spec("C# spec §10.5 User-defined conversions")]
    public Task UserDefinedConversionOfReceiver()
        => ConvertToInstanceMethodCase.InDirectory("refuse/user-defined-conversion-of-receiver")
            .WithReceiver("order")
            .ExpectRefusal("unsupported-receiver")
            .NaiveShouldFail()
            .RunAsync();

    // The name in `nameof` is that of the member, which is the same through `this`.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameofMemberOfReceiver()
        => ConvertToInstanceMethodCase.InDirectory("basic/nameof-member-of-receiver")
            .WithReceiver("order")
            .RunAsync();
}
