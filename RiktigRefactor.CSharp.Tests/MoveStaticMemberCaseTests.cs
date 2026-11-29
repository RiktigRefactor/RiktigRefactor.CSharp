using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class MoveStaticMemberCaseTests
{
    // References through the type, a subclass, a namespace-qualified name, a method group, and unqualified from inside the source all become `Pricing.Tax`.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodReferences()
        => MoveStaticMemberCase.InDirectory("basic/method-references")
            .MoveTo("Shop.Pricing")
            .RunAsync();

    // A call found through `using static Shop.Order;` would no longer find the member, so it is qualified.
    [Fact]
    [Spec("C# spec §14.5.5 Using static directives")]
    public Task UsingStatic()
        => MoveStaticMemberCase.InDirectory("basic/using-static")
            .MoveTo("Shop.Pricing")
            .RunAsync();

    // `Rate` and `Calls` in the body are found through `Order`, and `Pricing` has members with the same names, so they are qualified.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task BodyUsesSourceMembers()
        => MoveStaticMemberCase.InDirectory("basic/body-uses-source-members")
            .MoveTo("Shop.Pricing")
            .RunAsync();

    // The field moves with its documentation comment into a nested type, and is re-indented.
    [Fact]
    [Spec("C# spec §15.5.2 Static and instance fields")]
    public Task FieldAndNestedTarget()
        => MoveStaticMemberCase.InDirectory("basic/field-and-nested-target")
            .MoveTo("Shop.Outer.Defaults")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.4 Constants")]
    public Task Constant()
        => MoveStaticMemberCase.InDirectory("basic/constant")
            .MoveTo("Settings")
            .RunAsync();

    // `"hi".Shout()` still finds the extension method, since the target is a static class in the same namespace.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ExtensionMethod()
        => MoveStaticMemberCase.InDirectory("basic/extension-method")
            .MoveTo("Shop.TextHelpers")
            .RunAsync();

    // The body uses a type and an extension method whose namespaces the target file doesn't import.
    [Fact]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task BodyNeedsImport()
        => MoveStaticMemberCase.InDirectory("basic/body-needs-import")
            .MoveTo("Shop.Pricing")
            .RunAsync();

    // The `using Other;` the body needs would make `"x".Kind()` in the target file bind to a different extension method.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ImportCapturesExtension()
        => MoveStaticMemberCase.InDirectory("refuse/import-captures-extension")
            .MoveTo("Shop.Pricing")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A `using` added after the target file's last one would land inside its `#if`, and be missing in other configurations.
    [Fact]
    [Spec("C# spec §6.5.2 Conditional compilation symbols")]
    public Task ConditionalUsings()
        => MoveStaticMemberCase.InDirectory("refuse/conditional-usings")
            .MoveTo("Shop.Pricing")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // `Wrap` and the members its body uses are private, so each is widened to `internal`.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WidenAccessibility()
        => MoveStaticMemberCase.InDirectory("basic/widen-accessibility")
            .MoveTo("Pricing")
            .Widening()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task PrivateMembersAreNotWidenedUnasked()
        => MoveStaticMemberCase.InDirectory("refuse/private-members")
            .MoveTo("Pricing")
            .ExpectRefusal("inaccessible")
            .RunAsync();

    // Once widened, `Kind(string)` would capture `Order.Kind("x")` in another class.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task WideningChangesBinding()
        => MoveStaticMemberCase.InDirectory("refuse/widening-changes-binding")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A public `Name` would implement `INamed.Name` in place of the interface's default.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task WideningImplementsInterface()
        => MoveStaticMemberCase.InDirectory("refuse/widening-implements-interface")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WidenProtected()
        => MoveStaticMemberCase.InDirectory("basic/widen-protected")
            .MoveTo("Pricing")
            .Widening()
            .RunAsync();

    // A subclass in another project could use the protected member, so only `public` still allows it.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WidenAcrossProjects()
        => MoveStaticMemberCase.InDirectory("basic/widen-across-projects")
            .MoveTo("Pricing")
            .Widening()
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .RunAsync();

    // Widening a virtual method would also have to change its override.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WideningVirtualMember()
        => MoveStaticMemberCase.InDirectory("refuse/widening-virtual")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("inaccessible")
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WideningPatternName()
        => MoveStaticMemberCase.InDirectory("refuse/widening-pattern-name")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("inaccessible")
            .RunAsync();

    // `Describe(1)` in the target binds to `Describe(long)`, and would bind to the moved `Describe(int)`.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCaptured()
        => MoveStaticMemberCase.InDirectory("refuse/overload-captured")
            .MoveTo("Pricing")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.7.2.3 Hiding through inheritance")]
    public Task HidesBaseMember()
        => MoveStaticMemberCase.InDirectory("refuse/hides-base-member")
            .MoveTo("Pricing")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3.10 Member names reserved")]
    public Task NameCollision()
        => MoveStaticMemberCase.InDirectory("refuse/name-collision")
            .MoveTo("Pricing")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // Calling `Order.One()` runs `Order`'s static constructor; `Pricing.One()` would not.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task SourceStaticConstructor()
        => MoveStaticMemberCase.InDirectory("refuse/source-static-constructor")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task TargetStaticConstructor()
        => MoveStaticMemberCase.InDirectory("refuse/target-static-constructor")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task NonConstantInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/non-constant-initializer")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .RunAsync();

    // Each constructed `Box<T>` has its own `Count`; moving it would share one field.
    [Fact]
    [Spec("C# spec §15.5.2 Static and instance fields")]
    public Task GenericSource()
        => MoveStaticMemberCase.InDirectory("refuse/generic-source")
            .MoveTo("Counters")
            .ExpectRefusal("generic-type")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task LockOnType()
        => MoveStaticMemberCase.InDirectory("refuse/lock-on-type")
            .MoveTo("Pricing")
            .ExpectRefusal("lock-on-type")
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task Inaccessible()
        => MoveStaticMemberCase.InDirectory("refuse/inaccessible")
            .MoveTo("Pricing")
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task InstanceMember()
        => MoveStaticMemberCase.InDirectory("refuse/instance-member")
            .MoveTo("Pricing")
            .ExpectRefusal("not-movable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.6.1 General")]
    public Task UnknownTarget()
        => MoveStaticMemberCase.InDirectory("refuse/unknown-target")
            .MoveTo("Nowhere")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task Preprocessor()
        => MoveStaticMemberCase.InDirectory("refuse/preprocessor")
            .MoveTo("Pricing")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}
