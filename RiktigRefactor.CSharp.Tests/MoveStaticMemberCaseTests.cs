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

    // The body calls each extension method through syntax that doesn't name it, and the target file imports none of their namespaces.
    [Fact]
    [Spec("C# spec §12.20.3 Query expression translation")]
    public Task BodyNeedsImportForImplicitCalls()
        => MoveStaticMemberCase.InDirectory("basic/body-needs-import-for-implicit-calls")
            .MoveTo("App.Target")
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

    // The body calls two private constructors, one without naming the type, where a public one would also accept the argument.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WidenConstructor()
        => MoveStaticMemberCase.InDirectory("basic/widen-constructor")
            .MoveTo("Pricing")
            .Widening()
            .RunAsync();

    // Once widened, `Order(int)` would capture `new Order(1)` in another class.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task WideningConstructorChangesOverload()
        => MoveStaticMemberCase.InDirectory("refuse/widening-constructor-changes-overload")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Run-time binding chooses between the accessible constructors, so it would choose the widened one.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task WidenedConstructorFoundByDynamic()
        => MoveStaticMemberCase.InDirectory("refuse/widened-constructor-found-by-dynamic")
            .MoveTo("Pricing")
            .Widening()
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The base arguments of a primary constructor are in no body, but the compiler chooses there too.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task WideningConstructorChangesOverloadInBaseArguments()
        => MoveStaticMemberCase.InDirectory("refuse/widening-constructor-changes-overload-in-base-arguments")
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

    // Without a static constructor, only an access to a static field initializes a type, so a call does not.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task MethodBesideStaticInitializers()
        => MoveStaticMemberCase.InDirectory("basic/method-beside-static-initializers")
            .MoveTo("Pricing")
            .RunAsync();

    // The moved method still starts `Order`'s initialization where it reads `Rate`, and not before.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task MethodReadsStaticInitializer()
        => MoveStaticMemberCase.InDirectory("basic/method-reads-static-initializer")
            .MoveTo("Pricing")
            .RunAsync();

    // The property has no backing field, so reading it initializes neither type.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task ComputedPropertyBesideStaticInitializers()
        => MoveStaticMemberCase.InDirectory("basic/computed-property-beside-static-initializers")
            .MoveTo("Pricing")
            .RunAsync();

    // The event has no backing field, so subscribing to it initializes neither type.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task EventAccessorsBesideStaticInitializers()
        => MoveStaticMemberCase.InDirectory("basic/event-accessors-beside-static-initializers")
            .MoveTo("Pricing")
            .RunAsync();

    // Reading `Order.Minimum` initializes `Order`; reading `Pricing.Minimum` would not.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task FieldBesideStaticInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/field-beside-static-initializer")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The accessors are written out, but `field` gives the property storage, so reading it initializes `Order`.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task FieldBackedPropertyBesideStaticInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/field-backed-property-beside-static-initializer")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler builds the text with a factory that the program declares, so it is not a constant.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task FormattableStringInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/formattable-string-initializer")
            .MoveTo("Pricing")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler gives the lambdas of one class that capture nothing the same `Target`.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaSharesTarget()
        => MoveStaticMemberCase.InDirectory("refuse/lambda-shares-target")
            .MoveTo("Pricing")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaWouldShareTarget()
        => MoveStaticMemberCase.InDirectory("refuse/lambda-would-share-target")
            .MoveTo("Pricing")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes one delegate for every place in a class that converts the same method.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroupSharesDelegate()
        => MoveStaticMemberCase.InDirectory("refuse/method-group-shares-delegate")
            .MoveTo("Pricing")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The object with the variable that a lambda captures belongs to the method, and LINQ to Objects does not hand out its delegates.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task LambdasThatShareNothing()
        => MoveStaticMemberCase.InDirectory("basic/lambdas-that-share-nothing")
            .MoveTo("Pricing")
            .RunAsync();

    // With `TRACING` defined, `Pricing.Name()` would call `Tracing.Name()`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConfigurationDependentAlias()
        => MoveStaticMemberCase.InDirectory("refuse/configuration-dependent-alias")
            .MoveTo("Billing.Pricing")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // With `TRACING` defined, calling the moved method would run the static constructor.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §15.12 Static constructors")]
    public Task ConfigurationDependentStaticConstructor()
        => MoveStaticMemberCase.InDirectory("refuse/configuration-dependent-static-constructor")
            .MoveTo("Pricing")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // With `TRACING` defined, the lambda in the body of the other method would share its object with the moved one.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConfigurationDependentDelegate()
        => MoveStaticMemberCase.InDirectory("refuse/configuration-dependent-delegate")
            .MoveTo("Pricing")
            .ExpectRefusal("preprocessor-region")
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

    // `Pricing` doesn't exist, so a static class is created for it in `Pricing.cs`, next to the member's file, with the `using` its body needs.
    [Fact]
    [Spec("C# spec §15.2.2.4 Static classes")]
    [Spec("C# spec §14.2 Compilation units")]
    public Task CreateTarget()
        => MoveStaticMemberCase.InDirectory("basic/create-target")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .RunAsync();

    // The new namespace `Shop.Billing` comes from the target's name, and the new file follows the source file's block-scoped namespace.
    [Fact]
    [Spec("C# spec §14.3 Namespace declarations")]
    public Task CreateTargetInNewNamespace()
        => MoveStaticMemberCase.InDirectory("basic/create-target-new-namespace")
            .MoveTo("Shop.Billing.Pricing")
            .CreatingTarget()
            .RunAsync();

    // Both options together: the private members are widened to `internal` for the new class.
    [Fact]
    [Spec("C# spec §7.5.2 Declared accessibility")]
    public Task CreateTargetWithWidening()
        => MoveStaticMemberCase.InDirectory("basic/create-target-widening")
            .MoveTo("Pricing")
            .CreatingTarget()
            .Widening()
            .RunAsync();

    // Another project uses the member, so the new class is `public`.
    [Fact]
    [Spec("C# spec §7.5.2 Declared accessibility")]
    public Task CreateTargetUsedFromAnotherProject()
        => MoveStaticMemberCase.InDirectory("basic/create-target-across-projects")
            .MoveTo("Pricing")
            .CreatingTarget()
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .RunAsync();

    // The new class is static and top-level, so `"hi".Shout()` still finds the extension method.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task CreateTargetForExtensionMethod()
        => MoveStaticMemberCase.InDirectory("basic/create-target-extension-method")
            .MoveTo("Shop.TextHelpers")
            .CreatingTarget()
            .RunAsync();

    // The target exists, so the option has no effect.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task CreateTargetWhenTargetExists()
        => MoveStaticMemberCase.InDirectory("basic/method-references")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .RunAsync();

    // A new `Shop.Pricing` would capture `Pricing.Tax(1)` in namespace `Shop`, which binds to `Other.Pricing` through `using Other;`.
    [Fact]
    [Spec("C# spec §7.6.1 General")]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task CreatedTargetCapturesReference()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-captures-reference")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §14.2 Compilation units")]
    public Task CreateTargetFileExists()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-file-exists")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("target-file-exists")
            .RunAsync();

    // `IPricing` exists but is an interface, so it isn't created again.
    [Fact]
    [Spec("C# spec §7.6.1 General")]
    public Task CreateTargetThatExistsButIsUnsuitable()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-exists-unsuitable")
            .MoveTo("IPricing")
            .CreatingTarget()
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // `Order` is a type, and a nested type can't be created in a file of its own.
    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    public Task CreateTargetNestedInType()
        => MoveStaticMemberCase.InDirectory("refuse/unknown-target")
            .MoveTo("Order.Rates")
            .CreatingTarget()
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // `Other` is a namespace.
    [Fact]
    [Spec("C# spec §14.3 Namespace declarations")]
    public Task CreateTargetNamedLikeNamespace()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-captures-reference")
            .MoveTo("Other")
            .CreatingTarget()
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // `Billing.Pricing.Tax(1)` in namespace `Shop` binds to `Other.Billing.Pricing` through `using Other;`, and a new namespace `Shop.Billing` would capture it.
    [Fact]
    [Spec("C# spec §7.6.1 General")]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    public Task CreatedNamespaceCapturesReference()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-captures-through-new-namespace")
            .MoveTo("Shop.Billing.Pricing")
            .CreatingTarget()
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Lib's internals are visible to App, so even an `internal` class `Shop.Pricing` would capture App's `Pricing`.
    [Fact]
    [Spec("C# spec §7.5.4 Accessibility constraints")]
    [Spec("C# spec §22.5.3 Friend assemblies")]
    public Task CreatedTargetCapturesReferenceInFriendAssembly()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-captures-in-friend-assembly")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A namespace is visible in every assembly that references one of its types' assemblies, whatever the types' accessibility, so App's `Billing` would bind to it, and `Pricing` to the inaccessible new class.
    [Fact]
    [Spec("C# spec §7.6.1 General")]
    [Spec("C# spec §14.3 Namespace declarations")]
    public Task CreatedNamespaceCapturesReferenceInAnotherProject()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-namespace-captures-in-another-project")
            .MoveTo("Shop.Billing.Pricing")
            .CreatingTarget()
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    // App uses the internal member through InternalsVisibleTo, so the new class can stay `internal`.
    [Fact]
    [Spec("C# spec §22.5.3 Friend assemblies")]
    public Task CreateTargetUsedFromFriendAssembly()
        => MoveStaticMemberCase.InDirectory("basic/create-target-internals-visible-to")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .RunAsync();

    // A call to a `[Conditional]` method is compiled only where its symbol is defined, and `#define TRACE_TAX` is only in the member's file.
    [Fact]
    [Spec("C# spec §23.5.3 The Conditional attribute")]
    [Spec("C# spec §6.5.4 Definition directives")]
    public Task CreateTargetFromFileWithDefine()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-conditional-call")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("preprocessor-region")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.3 The Conditional attribute")]
    [Spec("C# spec §6.5.4 Definition directives")]
    public Task MoveFromFileWithDefine()
        => MoveStaticMemberCase.InDirectory("refuse/conditional-call-in-target-file")
            .MoveTo("Pricing")
            .ExpectRefusal("preprocessor-region")
            .NaiveShouldFail()
            .RunAsync();

    // With `LEGACY` defined, `Order` doesn't exist, but the new file would still be compiled and use `Order.Divisor`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task CreateTargetForMemberInConditionalRegion()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-member-in-conditional-region")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // With `LEGACY` defined, a new `Shop.Pricing` would capture `Pricing.Rate`, which binds to `Other.Pricing`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task CreateTargetNamedInDisabledText()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-name-in-disabled-text")
            .MoveTo("Shop.Pricing")
            .CreatingTarget()
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Likewise for a new namespace `Shop.Billing` and `Billing.Rate`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task CreatedNamespaceNamedInDisabledText()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-name-in-disabled-text")
            .MoveTo("Shop.Billing.Rates")
            .CreatingTarget()
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Module initializers run in an order that depends on where they are declared, and the new file comes after `Beta.cs`.
    [Fact]
    [Spec("C# spec §23.5.8 The ModuleInitializer attribute")]
    public Task CreateTargetForModuleInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-module-initializer")
            .MoveTo("Zeta")
            .CreatingTarget()
            .ExpectRefusal("not-movable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.8 The ModuleInitializer attribute")]
    public Task ModuleInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/module-initializer")
            .MoveTo("Zeta")
            .ExpectRefusal("not-movable")
            .NaiveShouldFail()
            .RunAsync();

    // The call to `Log.Line()` moves to another line, which is not compared: line numbers are a limitation.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    public Task CallerLineNumberInMovedBody()
        => MoveStaticMemberCase.InDirectory("basic/caller-line-number")
            .MoveTo("Pricing")
            .RunAsync();

    // The member stays in its file and keeps its name, and no argument text is rewritten.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoUnchangedInMovedBody()
        => MoveStaticMemberCase.InDirectory("basic/caller-info-unchanged")
            .MoveTo("Pricing")
            .RunAsync();

    // The compiler passes the attribute's file to its constructor, and the attribute moves with the member to `Pricing.cs`.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task CreateTargetWithCallerFilePathInAttribute()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-caller-file-path-in-attribute")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // `Rate` in the moved body is qualified as `Order.Rate`, which changes the argument's text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionQualifiedInMovedBody()
        => MoveStaticMemberCase.InDirectory("refuse/caller-argument-expression-qualified")
            .MoveTo("Pricing")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // With the option, the new file's path and the qualified argument text are each reported.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CreateTargetWithCallerInfoChangesAllowed()
        => MoveStaticMemberCase.InDirectory("basic/create-target-caller-info-changes-allowed")
            .MoveTo("Pricing")
            .CreatingTarget()
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Order.cs:7", "Order.cs:8")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    public Task CreateTargetWithCallerFilePathInMovedBody()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-caller-file-path")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the argument's text, and qualifying `Tax(8)` as `Pricing.Tax(8)` changes it.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CreateTargetWithReferenceInCallerArgumentExpression()
        => MoveStaticMemberCase.InDirectory("refuse/create-target-caller-argument-expression")
            .MoveTo("Pricing")
            .CreatingTarget()
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    [Theory]
    [InlineData("1Pricing")]
    [InlineData("Shop.int")]
    [InlineData("Shop..Pricing")]
    [InlineData("Pricing<T>")]
    [InlineData("var")]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task CreateTargetWithInvalidName(string target)
        => MoveStaticMemberCase.InDirectory("refuse/unknown-target")
            .MoveTo(target)
            .CreatingTarget()
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task Preprocessor()
        => MoveStaticMemberCase.InDirectory("refuse/preprocessor")
            .MoveTo("Pricing")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The target implements an interface whose static virtual member has the method's name, so the method would replace the default.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task StaticVirtualSlot()
        => MoveStaticMemberCase.InDirectory("refuse/static-virtual-slot")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The target's initializer is a literal, but converting it runs code, which using the member there would run earlier.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task ConvertedInitializerInTarget()
        => MoveStaticMemberCase.InDirectory("refuse/converted-initializer-in-target")
            .MoveTo("Target")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The member's initializer is a literal, but converting it runs code, which using the target would run earlier.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task ConvertedInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/converted-initializer")
            .MoveTo("Target")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // Only the thread that initializes the type gets the initial value, and another thread initializes the target.
    [Fact]
    [Spec(".NET API System.ThreadStaticAttribute")]
    public Task ThreadStaticInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/thread-static-initializer")
            .MoveTo("Target")
            .ExpectRefusal("initialization-order")
            .RunAsync();

    // The method relies on its buffer being zeroed, which the target turns off.
    [Fact]
    [Spec("C# feature: SkipLocalsInit")]
    public Task SkipLocalsInit()
        => MoveStaticMemberCase.InDirectory("refuse/skip-locals-init")
            .MoveTo("Target")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // Test frameworks look for the named member in the class the attribute is in.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    public Task NameInAttribute()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-attribute")
            .MoveTo("TestData")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The call picks an overload at run time, among those left in the type it names.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task OverloadChosenByDynamicArgument()
        => MoveStaticMemberCase.InDirectory("refuse/overload-chosen-by-dynamic-argument")
            .MoveTo("Target")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Run-time binding allows private access from inside the type only.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicAccessToPrivateMember()
        => MoveStaticMemberCase.InDirectory("refuse/dynamic-access-to-private-member")
            .MoveTo("Target")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // From outside the type only the other constructor is accessible, so the same code would pick it.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task PrivateConstructorOverload()
        => MoveStaticMemberCase.InDirectory("refuse/private-constructor-overload")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute also takes its options as a number; 32 is `Synchronized`.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.MethodImplAttribute")]
    public Task SynchronizedAsNumber()
        => MoveStaticMemberCase.InDirectory("refuse/synchronized-as-number")
            .MoveTo("Target")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // Run-time binding chooses between the accessible overloads, so it would choose the widened one.
    [Fact]
    [Spec("C# spec §12.3.2 Binding-time")]
    public Task WidenedOverloadFoundByDynamic()
        => MoveStaticMemberCase.InDirectory("refuse/widened-overload-found-by-dynamic")
            .MoveTo("Target")
            .Widening()
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Compiled `async` methods call `Create` on the builder, which the compiler checks only when it writes the assembly.
    [Fact]
    [Spec("C# feature: async method builders")]
    public Task AsyncMethodBuilder()
        => MoveStaticMemberCase.InDirectory("refuse/async-method-builder")
            .MoveTo("Target")
            .ExpectRefusal("would-introduce-errors")
            .RunAsync();

    // Analyzers let the code in the type use preview features, and would report errors in the target.
    [Fact]
    [Spec(".NET API System.Runtime.Versioning.RequiresPreviewFeaturesAttribute")]
    public Task RequiresPreviewFeatures()
        => MoveStaticMemberCase.InDirectory("refuse/requires-preview-features")
            .MoveTo("Target")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // The runtime looks for the method in the type that the accessor names.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessor()
        => MoveStaticMemberCase.InDirectory("refuse/unsafe-accessor")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .RunAsync();

    // `await using` finds the private method only inside the type.
    [Fact]
    [Spec("C# feature: pattern-based disposal")]
    public Task PrivateDisposeAsync()
        => MoveStaticMemberCase.InDirectory("refuse/private-dispose-async")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // `using` finds the private method only inside the type.
    [Fact]
    [Spec("C# feature: pattern-based disposal")]
    public Task PrivateDisposeRefStruct()
        => MoveStaticMemberCase.InDirectory("refuse/private-dispose-ref-struct")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // The collection expression finds the private method only inside the type.
    [Fact]
    [Spec("C# feature: collection expressions")]
    public Task PrivateAdd()
        => MoveStaticMemberCase.InDirectory("refuse/private-add")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // The spread finds the extension method through the `using` directives of the file.
    [Fact]
    [Spec("C# feature: collection expressions")]
    public Task SpreadWithOtherUsings()
        => MoveStaticMemberCase.InDirectory("refuse/spread-with-other-usings")
            .MoveTo("App.Target")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // The loop finds `Deconstruct` through the `using` directives of the file. The `using` added for it makes the call ambiguous with the one the target file imports.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task LoopDeconstructionWithOtherUsings()
        => MoveStaticMemberCase.InDirectory("refuse/loop-deconstruction-with-other-usings")
            .MoveTo("App.Target")
            .ExpectRefusal("would-introduce-errors")
            .RunAsync();

    // The escape is an `o`, so a build that compiles the region calls the moved method.
    [Fact]
    [Spec("§6.4.3 Identifiers")]
    public Task EscapedNameInDisabledRegion()
        => MoveStaticMemberCase.InDirectory("refuse/escaped-name-in-disabled-region")
            .MoveTo("Target")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The attribute is on the field that the compiler makes for the property.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task ThreadStaticPropertyInitializer()
        => MoveStaticMemberCase.InDirectory("refuse/thread-static-property-initializer")
            .MoveTo("Target")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes the local function a method of the type, so it locks the type.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task SynchronizedLocalFunction()
        => MoveStaticMemberCase.InDirectory("refuse/synchronized-local-function")
            .MoveTo("Target")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes a lambda of the `select` clause.
    [Fact]
    [Spec("C# spec §12.23.3 Query expression translation")]
    public Task QueryLambdaSharesTarget()
        => MoveStaticMemberCase.InDirectory("refuse/query-lambda-shares-target")
            .MoveTo("Pricing")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // No call of `DisposeAsync` is written.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    public Task CallerFilePathDisposeAsync()
        => MoveStaticMemberCase.InDirectory("refuse/caller-file-path-dispose-async")
            .MoveTo("Storage")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // A variable hides the target, so the reference needs `global::`, and the `:` would start a format of the variable `global`.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task AliasInInterpolation()
        => MoveStaticMemberCase.InDirectory("refuse/alias-in-interpolation")
            .MoveTo("Rates")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection looks for the method in the type it is in.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameInReflection()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-reflection")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The name is one of the two results of `?:`, so the argument is not a constant.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameInReflectionIsOneResult()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-reflection-is-one-result")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler's API tells nothing about a member in the size of a `fixed` buffer, so `Limits.Size` would stay, and mean the inherited constant.
    [Fact]
    [Spec("C# spec §24.8.2 Fixed-size buffer declarations")]
    public Task NameInSizeOfFixedBuffer()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-size-of-fixed-buffer")
            .MoveTo("Target")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The standard library looks for the property that the attribute names in `Texts`, and no list here has the attribute.
    [Fact]
    [Spec(".NET API System.ComponentModel.DataAnnotations.DisplayAttribute.ResourceType")]
    public Task NameInAttributeOfStandardLibrary()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-attribute-of-standard-library")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // `nameof` gives the name to a variable, and reflection gets it from there.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameKeptByNameof()
        => MoveStaticMemberCase.InDirectory("refuse/name-kept-by-nameof")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // An `EventSource` finds its keywords as the constants of its nested class `Keywords`.
    [Fact]
    [Spec(".NET API System.Diagnostics.Tracing.EventSource")]
    public Task KeywordOfEventSource()
        => MoveStaticMemberCase.InDirectory("refuse/keyword-of-event-source")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Made visible to `Inner`, the constant would be what `Size` means in the size of the buffer, about which the compiler's API tells nothing.
    [Fact]
    [Spec("C# spec §24.8.2 Fixed-size buffer declarations")]
    public Task WidenedNameInSizeOfFixedBuffer()
        => MoveStaticMemberCase.InDirectory("refuse/widened-name-in-size-of-fixed-buffer")
            .MoveTo("Target")
            .Widening()
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // With `BindingFlags.IgnoreCase`, reflection finds the member by its name in another case.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameInReflectionInOtherCase()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-reflection-in-other-case")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The standard library looks for the member that the attribute names in the type it is on.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameInAttributeOfLibrary()
        => MoveStaticMemberCase.InDirectory("refuse/name-in-attribute-of-library")
            .MoveTo("Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task NoSymbolCursorOnLocal()
        => MoveStaticMemberCase.InDirectory("refuse/no-symbol-cursor-on-local")
            .MoveTo("Target")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Each object has a field of its own.
    [Fact]
    [Spec("C# spec §15.5.2 Static and instance fields")]
    public Task NotMovableInstanceField()
        => MoveStaticMemberCase.InDirectory("refuse/not-movable-instance-field")
            .MoveTo("Target")
            .ExpectRefusal("not-movable")
            .RunAsync();

    // An operator belongs to the type of its operands.
    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task NotMovableOperator()
        => MoveStaticMemberCase.InDirectory("refuse/not-movable-operator")
            .MoveTo("Target")
            .ExpectRefusal("not-movable")
            .RunAsync();

    // The declaration has another field, which would stay.
    [Fact]
    [Spec("C# spec §15.5.1 General (fields)")]
    public Task NotMovableOneOfTwoFields()
        => MoveStaticMemberCase.InDirectory("refuse/not-movable-one-of-two-fields")
            .MoveTo("Target")
            .ExpectRefusal("not-movable")
            .RunAsync();

    // The member is already there.
    [Fact]
    [Spec("C# spec §15.3 Class members")]
    public Task InvalidTargetSameType()
        => MoveStaticMemberCase.InDirectory("refuse/invalid-target-same-type")
            .MoveTo("Program")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // Only a static class can have extension methods.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task InvalidTargetExtensionToInstanceClass()
        => MoveStaticMemberCase.InDirectory("refuse/invalid-target-extension-to-instance-class")
            .MoveTo("Target")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // Only a class that is not nested can have extension methods.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task InvalidTargetExtensionToNestedClass()
        => MoveStaticMemberCase.InDirectory("refuse/invalid-target-extension-to-nested-class")
            .MoveTo("Outer.Target")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    // A build that names the type to start in, or code that asks for the entry point, would not find it.
    [Fact]
    [Spec("C# spec §7.1 Application startup")]
    public Task NotMovableMain()
        => MoveStaticMemberCase.InDirectory("refuse/not-movable-main")
            .MoveTo("Target")
            .ExpectRefusal("not-movable")
            .RunAsync();

    // The compiler finds the members that it calls in types of this namespace by their names.
    [Fact]
    [Spec("C# spec §23.5 Reserved attributes")]
    public Task NotMovableRecognizedTarget()
        => MoveStaticMemberCase.InDirectory("refuse/not-movable-recognized-target")
            .MoveTo("System.Runtime.CompilerServices.Helpers")
            .ExpectRefusal("not-movable")
            .RunAsync();

    // One string has the full name of the type, and another one the name of the method, and reflection gets them later.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameAndTypeKeptApart()
        => MoveStaticMemberCase.InDirectory("refuse/name-and-type-kept-apart")
            .MoveTo("App.Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection looks for the method in the type that gets it, and would find it, where it found nothing.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task NameAndNewTypeKeptApart()
        => MoveStaticMemberCase.InDirectory("refuse/name-and-new-type-kept-apart")
            .MoveTo("App.Target")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}
