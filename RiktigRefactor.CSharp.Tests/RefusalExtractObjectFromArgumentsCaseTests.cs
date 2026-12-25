using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalExtractObjectFromArgumentsCaseTests
{
    // The cursor is on a local variable.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NotAMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/not-a-method", "Point", "x", "y")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A keyword is not a type name.
    [Fact]
    [Spec("C# spec §6.4.4 Identifiers")]
    public Task InvalidTypeName()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/invalid-type-name", "class", "x", "y")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // A partial method has two declarations.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task PartialMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/partial-method", "Point", "x", "y")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // An extension method may be called in either form.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ExtensionMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/extension-method", "Point", "x", "y")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // The method is not in a class, struct or record.
    [Fact]
    [Spec("C# spec §18.4 Interface members")]
    public Task InterfaceStaticMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/interface-static-method", "Point", "x", "y")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // The override would keep the old signature and no longer override.
    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    [Spec("C# spec §15.6.5 Override methods")]
    public Task VirtualMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/virtual-method", "Point", "x", "y")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // The method implements an interface member, so the interface would have to change too.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task InterfaceImplementation()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/interface-implementation", "Point", "x", "y")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // A collection initializer calls Add by pattern, with no call to update.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task PatternNamedMethod()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/pattern-named-method", "Pair", "first", "second")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // A delegate made from the method would no longer match.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/method-group", "Point", "x", "y")
            .ExpectRefusal("method-group-reference")
            .NaiveShouldFail()
            .RunAsync();

    // A use in nameof is not a call.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    public Task NameofReference()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/nameof-reference", "Point", "x", "y")
            .ExpectRefusal("method-group-reference")
            .RunAsync();

    // There is no parameter named z.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task UnknownParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/unknown-parameter", "Point", "x", "z")
            .ExpectRefusal("no-such-parameter")
            .RunAsync();

    // A parameter is named twice.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task DuplicateParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/duplicate-parameter", "Point", "x", "x")
            .ExpectRefusal("no-such-parameter")
            .RunAsync();

    // At least one parameter must be named.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task NoParameters()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/no-parameters", "Point")
            .ExpectRefusal("no-such-parameter")
            .RunAsync();

    // A record member can't be a reference to the caller's variable.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task RefParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/ref-parameter", "Point", "x", "y")
            .ExpectRefusal("not-ordinary-parameter")
            .NaiveShouldFail()
            .RunAsync();

    // Arguments of a parameter array are collected by the compiler.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task ParamsParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/params-parameter", "Point", "first", "rest")
            .ExpectRefusal("not-ordinary-parameter")
            .NaiveShouldFail()
            .RunAsync();

    // A default value would have to move to the record.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task OptionalParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/optional-parameter", "Point", "x", "y")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // A ref struct can't be a member of a record class.
    [Fact]
    [Spec("C# spec §16.2.3 Ref struct types")]
    public Task RefStructParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/ref-struct-parameter", "Point", "x", "items")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // An attribute on a parameter has nowhere to go.
    [Fact]
    [Spec("C# spec §22.3 Attribute specification")]
    public Task ParameterWithAttribute()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/parameter-with-attribute", "Point", "x", "y")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // The parameter between them would end up after the record, reordering what runs.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task NonContiguousDeclaration()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/non-contiguous-declaration", "Point", "x", "y")
            .ExpectRefusal("non-contiguous-parameters")
            .NaiveShouldFail()
            .RunAsync();

    // The call writes z between x and y, so the arguments can't be gathered without moving z's evaluation; the trace would change.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task NonContiguousCall()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/non-contiguous-call", "Point", "x", "y")
            .ExpectRefusal("non-contiguous-parameters")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime binds the call, so the tool can't update it.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCall()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/dynamic-call", "Point", "x", "y")
            .ExpectRefusal("dynamic-access-possible")
            .RunAsync();

    // The body changes the parameter, which a read-only member can't.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task ParameterAssigned()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/parameter-assigned", "Point", "x", "y")
            .ExpectRefusal("parameter-assigned")
            .NaiveShouldFail()
            .RunAsync();

    // The body passes the parameter by reference.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task ParameterPassedByRef()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/parameter-passed-by-ref", "Point", "x", "y")
            .ExpectRefusal("parameter-assigned")
            .NaiveShouldFail()
            .RunAsync();

    // nameof(x) would change to the new member's name.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    public Task NameofParameter()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/nameof-parameter", "Point", "x", "y")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // The anonymous object's member names are inferred from the parameters' names.
    [Fact]
    [Spec("C# spec §12.8.17.7 Anonymous object creation expressions")]
    public Task AnonymousObjectMemberName()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/anonymous-object-member-name", "Point", "x", "y")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // The tuple's element names are inferred from the parameters' names.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleElementName()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/tuple-element-name", "Point", "x", "y")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // A type named Point already exists, so the record would clash with it.
    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    [Spec("C# spec §7.8 Namespace and type names")]
    public Task TypeNameExists()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/type-name-exists", "Point", "x", "y")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // The new parameter would collide with a local of the same name.
    [Fact]
    [Spec("C# spec §7.7.1 Scopes")]
    public Task ParameterNameClashesWithLocal()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/parameter-name-clashes-with-local", "Point", "x", "y")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // Both parameters become the member X.
    [Fact]
    [Spec("C# spec §15.3.3 Signatures and overloading")]
    public Task MemberNamesClash()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/member-names-clash", "Point", "x", "X")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // After the change, Show(null) would bind to Show(Point) instead of Show(object).
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCaptured()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/overload-captured", "Point", "x", "y")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A public record can't have a member of a private nested type.
    [Fact]
    [Spec("C# spec §7.5.5 Accessibility constraints")]
    public Task InconsistentAccessibility()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/inconsistent-accessibility", "Point", "secret", "extra")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // The caller-argument-expression parameter names a grouped parameter.
    [Fact]
    [Spec("C# spec §22.5.6 Caller-info attributes")]
    public Task CallerInfo()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/caller-info", "Point", "x", "y")
            .ExpectRefusal("caller-info")
            .RunAsync();

    // The method changes the struct in the parameter; a property of the record would give it a copy to change.
    [Fact]
    [Spec("C# spec §16.4.4 Struct constructors")]
    public Task StructParameterChanged()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/struct-parameter-changed", "Arguments", "counter", "extra")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds the method by its name and passes a number.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/string-names-symbol", "Input", "number")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The tree would show an object that is created.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTreeOrQuery()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/expression-tree-or-query", "Input", "number")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection would find the new type, where it found none.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesNewType()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/string-names-new-type", "Input", "number")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Unsafe code changes the parameter through the reference it got, but a property gives it a copy.
    [Fact]
    [Spec("C# spec §24.3 Pointer types")]
    public Task StructMutationPossibleThroughPointer()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/struct-mutation-possible-through-pointer", "Input", "number")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute makes something else call the method, as those of a test framework do.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeThatMayCall()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/attribute-that-may-call", "Input", "number")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // No call shows that the parameters are apart, only the declaration does.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task NonContiguousDeclarationWithoutCalls()
        => ExtractObjectFromArgumentsCase.InDirectory("refuse/non-contiguous-declaration-without-calls", "Point", "x", "y")
            .ExpectRefusal("non-contiguous-parameters")
            .RunAsync();
}
