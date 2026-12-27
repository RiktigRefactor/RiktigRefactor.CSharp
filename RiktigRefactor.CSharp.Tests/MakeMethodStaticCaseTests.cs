using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class MakeMethodStaticCaseTests
{
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task ExpressionBodied()
        => MakeMethodStaticCase.InDirectory("basic/expression-bodied")
            .RunAsync();

    // Unqualified fields, properties and calls, `this` as a value, and uses inside a lambda and a local function all go through the receiver.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ImplicitReceiverUses()
        => MakeMethodStaticCase.InDirectory("basic/implicit-receiver-uses")
            .RunAsync();

    // Unqualified calls, including the method's recursive call to itself, pass `this` or the receiver parameter.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task CallsInsideType()
        => MakeMethodStaticCase.InDirectory("basic/calls-inside-type")
            .RunAsync();

    // `base.Greet(...)` from a subclass calls the same non-virtual method, so it becomes `Animal.Greet(this, ...)`.
    [Fact]
    [Spec("C# spec §12.8.15 Base access")]
    public Task CallsFromSubclass()
        => MakeMethodStaticCase.InDirectory("basic/calls-from-subclass")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task ReceiverName()
        => MakeMethodStaticCase.InDirectory("basic/receiver-name")
            .WithReceiverName("self")
            .RunAsync();

    // The call site names the constructed type `Box<int>`, and the method's type argument is still inferred or written.
    [Fact]
    [Spec("C# spec §12.6.3 Type inference")]
    public Task GenericTypeAndMethod()
        => MakeMethodStaticCase.InDirectory("basic/generic-type-and-method")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    [Spec("C# spec §D.4.2 ID string format")]
    public Task NameofAndCref()
        => MakeMethodStaticCase.InDirectory("basic/nameof-and-cref")
            .RunAsync();

    // A mutating struct method takes its receiver by `ref`, so calls on locals, array elements and `this` still mutate them.
    [Fact]
    [Spec("C# spec §16.4.5 This access")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task StructMutatingLocal()
        => MakeMethodStaticCase.InDirectory("struct/mutating-local")
            .RunAsync();

    // A readonly method takes its receiver by `in`, so readonly fields and temporaries are still allowed.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task StructReadonlyMethod()
        => MakeMethodStaticCase.InDirectory("struct/readonly-method")
            .RunAsync();

    // `order.Total(Quantity())` evaluates the argument and then throws; a static method would run the body first.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task NullReceiverSideEffect()
        => MakeMethodStaticCase.InDirectory("refuse/null-receiver-side-effect")
            .ExpectRefusal("receiver-may-be-null")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.8 Null conditional member access")]
    public Task NullConditional()
        => MakeMethodStaticCase.InDirectory("refuse/null-conditional")
            .ExpectRefusal("receiver-may-be-null")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task Virtual()
        => MakeMethodStaticCase.InDirectory("refuse/virtual")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // `Base.Name` implements `INamed.Name` for `Derived`, which declares nothing itself.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task InterfaceImplementedBySubclass()
        => MakeMethodStaticCase.InDirectory("refuse/interface-implemented-by-subclass")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => MakeMethodStaticCase.InDirectory("refuse/method-group")
            .ExpectRefusal("method-group-reference")
            .NaiveShouldFail()
            .RunAsync();

    // The call ran on a copy of the readonly field; `ref` would not compile, and would mutate the field if it did.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task StructReadonlyField()
        => MakeMethodStaticCase.InDirectory("refuse/struct-readonly-field")
            .ExpectRefusal("receiver-not-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task StructTemporary()
        => MakeMethodStaticCase.InDirectory("refuse/struct-temporary")
            .ExpectRefusal("receiver-not-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `Order.Total(order, 3)` binds to `Total(object, int)` today, and would bind to the new static overload.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCaptured()
        => MakeMethodStaticCase.InDirectory("refuse/overload-captured")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Only `Order.cs` changes, but the call in `Program.cs` would bind to the new static overload.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCapturedInOtherFile()
        => MakeMethodStaticCase.InDirectory("refuse/overload-captured-in-other-file")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.1 General")]
    public Task ConflictingOverload()
        => MakeMethodStaticCase.InDirectory("refuse/conflicting-overload")
            .ExpectRefusal("conflicting-declaration")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.15 Base access")]
    public Task BaseInBody()
        => MakeMethodStaticCase.InDirectory("refuse/base-in-body")
            .ExpectRefusal("base-access")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.7.3 Evaluation of lambda expression conversions to expression tree types")]
    public Task ExpressionTree()
        => MakeMethodStaticCase.InDirectory("refuse/expression-tree")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.17.2.4 Collection initializers")]
    public Task CollectionInitializerAdd()
        => MakeMethodStaticCase.InDirectory("refuse/collection-initializer-add")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task Preprocessor()
        => MakeMethodStaticCase.InDirectory("refuse/preprocessor")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task AlreadyStatic()
        => MakeMethodStaticCase.InDirectory("refuse/already-static")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // The compiler passes the argument's text, and the call becomes `Order.Total(order, 3)`.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionCall()
        => MakeMethodStaticCase.InDirectory("refuse/caller-argument-expression-call")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // `price` in the body becomes `order.price`, which changes the argument's text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionInBody()
        => MakeMethodStaticCase.InDirectory("refuse/caller-argument-expression-in-body")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // With the option, both calls whose argument text changes are reported: one in the body, one around a rewritten call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoChangesAllowed()
        => MakeMethodStaticCase.InDirectory("basic/caller-info-changes-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:5", "Program.cs:14")
            .RunAsync();

    // The method keeps its name and file, and arguments that don't use the receiver keep their text.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoUnchanged()
        => MakeMethodStaticCase.InDirectory("basic/caller-info-unchanged")
            .RunAsync();

    // The new static method would implement the interface member that has a default.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task StaticVirtualInterfaceMember()
        => MakeMethodStaticCase.InDirectory("refuse/static-virtual-interface-member")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The call finds the method at run time, with no argument for the new parameter.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicReceiver()
        => MakeMethodStaticCase.InDirectory("refuse/dynamic-receiver")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The method locks the order; a static method would lock the type.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task Synchronized()
        => MakeMethodStaticCase.InDirectory("refuse/synchronized")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // C# does not say that a call on a `default` value runs the static constructor of a struct, though .NET does, and a call of a static method must.
    [Fact]
    [Spec("C# spec §16.4.10 Static constructors")]
    public Task StructStaticConstructor()
        => MakeMethodStaticCase.InDirectory("struct/static-constructor")
            .ExpectRefusal("initialization-order")
            .RunAsync();

    // Reflection finds the method by its name and calls it without an argument.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => MakeMethodStaticCase.InDirectory("refuse/string-names-symbol")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Both delegates have the object as their target; those that capture a parameter each have a target of their own.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task LambdaCapturesOnlyThis()
        => MakeMethodStaticCase.InDirectory("refuse/lambda-captures-only-this")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute makes something else call the method, as those of a test framework do.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeThatMayCall()
        => MakeMethodStaticCase.InDirectory("refuse/attribute-that-may-call")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // A local variable is not a method.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NoSymbolCursorOnLocal()
        => MakeMethodStaticCase.InDirectory("refuse/no-symbol-cursor-on-local")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A keyword is not a name for the new parameter.
    [Fact]
    [Spec("C# spec §6.4.4 Identifiers")]
    public Task InvalidReceiverName()
        => MakeMethodStaticCase.InDirectory("refuse/invalid-receiver-name")
            .WithReceiverName("class")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The method has no receiver.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task NotInstanceMethodAlreadyStatic()
        => MakeMethodStaticCase.InDirectory("refuse/not-instance-method-already-static")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // The compiler finds the method by its name for a deconstruction.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task ImplicitReferenceDeconstruct()
        => MakeMethodStaticCase.InDirectory("refuse/implicit-reference-deconstruct")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // In a `readonly` member, a call of another member runs on a copy of the struct.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task ReceiverNotVariableInReadonlyMember()
        => MakeMethodStaticCase.InDirectory("refuse/receiver-not-variable-in-readonly-member")
            .ExpectRefusal("receiver-not-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The receiver has the type of a type parameter, which would be converted to the class.
    [Fact]
    [Spec("C# spec §15.2.5 Type parameter constraints")]
    public Task UnsupportedReceiverTypeParameter()
        => MakeMethodStaticCase.InDirectory("refuse/unsupported-receiver-type-parameter")
            .ExpectRefusal("unsupported-receiver")
            .RunAsync();

    // An abstract method has no body that could be static.
    [Fact]
    [Spec("C# spec §15.6.7 Abstract methods")]
    public Task AbstractMethod()
        => MakeMethodStaticCase.InDirectory("refuse/abstract-method")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // A game engine calls methods such as `Update` on types that derive from its own, by name, which the tool does not account for.
    [Fact]
    [Spec("C# spec §15.6.1 General (methods)")]
    public Task EngineCallsByName()
        => MakeMethodStaticCase.InDirectory("framework/engine-calls-by-name")
            .RunAsync();

    // The accessor finds the instance method by its name when it runs.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task UnsafeAccessor()
        => MakeMethodStaticCase.InDirectory("refuse/unsafe-accessor")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // One string has the full name of the type, and another one the name of the method, and reflection gets them later.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameAndTypeKeptApart()
        => MakeMethodStaticCase.InDirectory("refuse/name-and-type-kept-apart")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}
