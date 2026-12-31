using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class DynamicRenameCaseTests
{
    // The dynamic call binds by name at run time and would throw after the rename.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task MemberAccessedByName()
        => RenameCase.InDirectory("dynamic/member-accessed-by-name")
            .RenameTo("Greet")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // After the rename an existing dynamic call by the new name would start succeeding.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task NewNameMatchesDynamicCall()
        => RenameCase.InDirectory("dynamic/new-name-matches-dynamic-call")
            .RenameTo("Greet")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Only the receiver is dynamic, but the argument's name is still matched at run time.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task NamedArgumentOfDynamicReceiver()
        => RenameCase.InDirectory("dynamic/named-argument-of-dynamic-receiver")
            .RenameTo("name")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The receiver is not dynamic, but the overload is chosen at run time, so it would silently be the other one.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task OverloadChosenByDynamicArgument()
        => RenameCase.InDirectory("dynamic/overload-chosen-by-dynamic-argument")
            .RenameTo("GreetByName")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The renamed method would become a better overload for the call that is bound at run time.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task OverloadAddedToUnqualifiedCall()
        => RenameCase.InDirectory("dynamic/overload-added-to-unqualified-call")
            .RenameTo("Greet")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection is given the old name, and would find nothing.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task ReflectionUsesOldName()
        => RenameCase.InDirectory("dynamic/reflection-uses-old-name")
            .RenameTo("Double")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection is given the new name, and would find the method, where it found nothing.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task ReflectionUsesNewName()
        => RenameCase.InDirectory("dynamic/reflection-uses-new-name")
            .RenameTo("Double")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // With `BindingFlags.IgnoreCase`, reflection finds the old name in another case.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task ReflectionIgnoresCase()
        => RenameCase.InDirectory("dynamic/reflection-ignores-case")
            .RenameTo("Double")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The methods of `Expression` ignore case without being asked.
    [Fact]
    [Spec(".NET API System.Linq.Expressions.Expression.Property")]
    public Task ExpressionTreeLookupIgnoresCase()
        => RenameCase.InDirectory("dynamic/expression-tree-lookup-ignores-case")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime is given the name of a field, and would find nothing.
    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.Marshal.OffsetOf")]
    public Task OffsetOfField()
        => RenameCase.InDirectory("dynamic/offset-of-field")
            .RenameTo("Height")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The standard library loads the converter by the name in the attribute.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task TypeNamedInAttribute()
        => RenameCase.InDirectory("dynamic/type-named-in-attribute")
            .RenameTo("Converter")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The standard library looks for the member that the attribute names.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task MemberNamedInAttribute()
        => RenameCase.InDirectory("dynamic/member-named-in-attribute")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The descriptors of the properties are found by name.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task PropertyDescriptor()
        => RenameCase.InDirectory("dynamic/property-descriptor")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute names a member of the type it is on, not of this one.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeNamesMemberOfOtherType()
        => RenameCase.InDirectory("dynamic/attribute-names-member-of-other-type")
            .RenameTo("Sum")
            .RunAsync();

    // Reflection looks for the name in a type that has nothing to do with the one renamed in.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task ReflectionOnUnrelatedType()
        => RenameCase.InDirectory("dynamic/reflection-on-unrelated-type")
            .RenameTo("Double")
            .RunAsync();

    // The name is one of the two results of `?:`, so the argument is not a constant.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task ReflectionNameIsOneResult()
        => RenameCase.InDirectory("dynamic/reflection-name-is-one-result")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `InvokeMember` finds the parameters by the names in `namedParameters`.
    [Fact]
    [Spec(".NET API System.Type.InvokeMember")]
    public Task ReflectionNamesArgument()
        => RenameCase.InDirectory("dynamic/reflection-names-argument")
            .RenameTo("minuend")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The program makes the binder of a `dynamic` operation itself, and gives it the name.
    [Fact]
    [Spec(".NET API Microsoft.CSharp.RuntimeBinder.Binder.GetMember")]
    public Task BinderMadeByHand()
        => RenameCase.InDirectory("dynamic/binder-made-by-hand")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Such a binder is also given the names of the arguments.
    [Fact]
    [Spec(".NET API Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo.Create")]
    public Task BinderNamesArgument()
        => RenameCase.InDirectory("dynamic/binder-names-argument")
            .RenameTo("minuend")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes over the private property and stores only the name; the runtime looks in `TitleAttribute` first, and would find the private one.
    [Fact]
    [Spec("C# spec §23.3.3 Compilation of an attribute")]
    public Task AttributePropertyHiddenAtRunTime()
        => RenameCase.InDirectory("dynamic/attribute-property-hidden-at-run-time")
            .RenameTo("Order")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The same, when the property of the base class gets the name of the private one.
    [Fact]
    [Spec("C# spec §23.3.3 Compilation of an attribute")]
    public Task AttributePropertyOfBaseRenamed()
        => RenameCase.InDirectory("dynamic/attribute-property-of-base-renamed")
            .RenameTo("Order")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // `Array.Find` is given a lambda, whose code is not a name that it looks for.
    [Fact]
    [Spec(".NET API System.Array.Find")]
    public Task NameComparedInLambda()
        => RenameCase.InDirectory("dynamic/name-compared-in-lambda")
            .RenameTo("Sum")
            .RunAsync();

    // The name is kept in an array, and reflection gets it later: no call that looks for a name is given the string itself.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameKeptBeforeLookup()
        => RenameCase.InDirectory("dynamic/name-kept-before-lookup")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The standard library looks for the method that the attribute names, and no list here has the attribute.
    [Fact]
    [Spec(".NET API System.ComponentModel.DataAnnotations.CustomValidationAttribute")]
    public Task NameInAttributeOfLibrary()
        => RenameCase.InDirectory("dynamic/name-in-attribute-of-library")
            .RenameTo("Validate")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `Console.WriteLine` only shows the text.
    [Fact]
    [Spec(".NET API System.Console.WriteLine")]
    public Task NameThatIsOnlyShown()
        => RenameCase.InDirectory("dynamic/name-that-is-only-shown")
            .RenameTo("Sum")
            .RunAsync();

    // `TypeDescriptor` looks for `ShouldSerializeTotal` next to the property `Total`, and no string has that name.
    [Fact]
    [Spec(".NET API System.ComponentModel.PropertyDescriptor.ShouldSerializeValue")]
    public Task NameMadeFromProperty()
        => RenameCase.InDirectory("dynamic/name-made-from-property")
            .RenameTo("ShouldSerializeTotal")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `TypeDescriptor` takes the event `TotalChanged` for that of the property `Total`.
    [Fact]
    [Spec(".NET API System.ComponentModel.PropertyDescriptor.AddValueChanged")]
    public Task PropertyWithNameMadeFromIt()
        => RenameCase.InDirectory("dynamic/property-with-name-made-from-it")
            .RenameTo("Sum")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // An `EventSource` names its events after its methods, and pairs `RequestStart` with `RequestStop`.
    [Fact]
    [Spec(".NET API System.Diagnostics.Tracing.EventSource")]
    public Task MethodOfEventSource()
        => RenameCase.InDirectory("dynamic/method-of-event-source")
            .RenameTo("RequestBegin")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();
}
