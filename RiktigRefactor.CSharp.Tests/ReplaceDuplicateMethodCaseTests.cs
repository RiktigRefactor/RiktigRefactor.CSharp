using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ReplaceDuplicateMethodCaseTests
{
    // The bodies differ only in trivia and in the names of parameters and locals. Calls, a method group, a lambda's call and a cref become `Total`.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task SameTypeStatic()
        => ReplaceDuplicateMethodCase.InDirectory("basic/same-type-static")
            .RunAsync();

    // References through the type, a namespace-qualified name, `using static`, and unqualified from inside `Order` become `Billing.Rules.Reduction`, qualified as needed.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task OtherTypeStatic()
        => ReplaceDuplicateMethodCase.InDirectory("basic/other-type-static")
            .RunAsync();

    // Calls through `this`, implicitly, through a variable and null-conditionally keep their receivers.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task InstanceMethods()
        => ReplaceDuplicateMethodCase.InDirectory("basic/instance-methods")
            .RunAsync();

    // Lambda parameters and loop variables are renamed consistently; a lambda passed to LINQ to Objects can't be observed.
    [Fact]
    [Spec("C# spec §12.19 Anonymous function expressions")]
    public Task LinqAndLoops()
        => ReplaceDuplicateMethodCase.InDirectory("basic/linq-and-loops")
            .RunAsync();

    // Each body calls itself, so the recursive calls correspond.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task Recursive()
        => ReplaceDuplicateMethodCase.InDirectory("basic/recursive")
            .RunAsync();

    // The type parameters are renamed consistently; inferred and explicit type arguments carry over.
    [Fact]
    [Spec("C# spec §15.6.4 Generic methods")]
    public Task Generic()
        => ReplaceDuplicateMethodCase.InDirectory("basic/generic")
            .RunAsync();

    // `Round` is private, and `Program` will call it, so it is widened to `internal`.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task WidenAccessibility()
        => ReplaceDuplicateMethodCase.InDirectory("basic/widen-accessibility")
            .Widening()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task Inaccessible()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/inaccessible")
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    // `"hi".Shout()` finds the kept extension method only with `using Text.Helpers;`, which is added.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ExtensionMethodNeedsImport()
        => ReplaceDuplicateMethodCase.InDirectory("basic/extension-method-import")
            .RunAsync();

    // The named arguments now name the kept method's parameters, which have the same names.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task NamedArguments()
        => ReplaceDuplicateMethodCase.InDirectory("basic/named-arguments")
            .RunAsync();

    // The parameters are swapped in name only, so `b: 1, a: 5` would pass the arguments the other way around.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task NamedArgumentDiffers()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/named-argument-differs")
            .ExpectRefusal("parameter-name-differs")
            .NaiveShouldFail()
            .RunAsync();

    // `Rate` is `Order.Rate` in one body and `Pricing.Rate` in the other.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task SameTextDifferentBinding()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/same-text-different-binding")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task DifferentDefaultValues()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/different-default-values")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // `Describe("x")` would bind to `Describe(string)`, not the kept `Describe(object)`.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCaptured()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/overload-captured")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameOfInBody()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/nameof-in-body")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // `Log.Write()` records which method called it, and callers of `Go` would run `Run`'s body.
    [Fact]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberName()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/caller-member-name")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // With the option, the call in the deleted body is reported.
    [Fact]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameAllowed()
        => ReplaceDuplicateMethodCase.InDirectory("basic/caller-member-name-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:15")
            .RunAsync();

    // The kept method is in another file, so `[CallerFilePath]` would pass `First.cs`.
    [Fact]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    public Task CallerFilePath()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/caller-file-path")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // Both methods have the same name, file and argument text, so the caller information is the same; the line is not compared.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoUnchanged()
        => ReplaceDuplicateMethodCase.InDirectory("basic/caller-info-unchanged")
            .RunAsync();

    // With the option, the body's `y * 2`, which would be `x * 2`, and the call around the retargeted `Ops.Double(3)` are each reported.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoChangesAllowed()
        => ReplaceDuplicateMethodCase.InDirectory("basic/caller-info-changes-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:5", "Program.cs:13")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegatesCompared()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/delegates-compared")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Without a static constructor, only an access to a static field initializes a type, so calling either method does not.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task StaticInitializersInBothTypes()
        => ReplaceDuplicateMethodCase.InDirectory("basic/static-initializers-in-both-types")
            .RunAsync();

    // Calling `Order.One()` runs `Order`'s static constructor; `Pricing.Single()` would not.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task DuplicateStaticConstructor()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/duplicate-static-constructor")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task KeepStaticConstructor()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/keep-static-constructor")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // An `if`/`return` pair and a conditional expression are equivalent, but not identical.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task DifferentForm()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/different-form")
            .ExpectRefusal("not-equivalent")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task Virtual()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/virtual")
            .ExpectRefusal("dynamic-dispatch")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task SameMethod()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/same-method")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task StaticAndInstance()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/static-and-instance")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameOfReference()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/nameof-reference")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda that captures nothing is cached for each method, so both calls would return the same delegate.
    [Fact]
    [Spec("C# spec §12.19.6 Anonymous function conversions")]
    public Task CachedLambda()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/cached-lambda")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTreeReference()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/expression-tree-reference")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task Preprocessor()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/preprocessor")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // `foreach` calls `GetEnumerator` without naming it.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task PatternName()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/pattern-name")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter's name becomes the anonymous type's member name, which `ToString` shows.
    [Fact]
    [Spec("C# spec §12.8.17.7 Anonymous object creation expressions")]
    public Task AnonymousMemberName()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/anonymous-member-name")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime binds `value.secret` with `Order`'s access, so from `Pricing` it would throw.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task DynamicPrivateAccess()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/dynamic-private-access")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // `"a"` names the first parameter of one method and the second of the other.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerArgumentExpressionParameterName()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/caller-argument-expression-parameter-name")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // `[MethodImpl(32)]` is the `short` constructor, which also makes the method synchronized.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task SynchronizedByNumber()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/synchronized-by-number")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // Each `foreach` deconstructs with the `Deconstruct` extension method in its own namespace.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task ForEachDeconstructExtension()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/foreach-deconstruct-extension")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // Each collection expression calls the `Add` extension method in its own namespace.
    [Fact]
    [Spec("C# spec §12.8.25 Collection expressions")]
    public Task CollectionExpressionExtensionAdd()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/collection-expression-extension-add")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // Deleting `Uno` moves `Ops.Line()` up two lines, which is not compared: line numbers are a limitation.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    public Task CallerLineNumberAfterDeletion()
        => ReplaceDuplicateMethodCase.InDirectory("basic/caller-line-number-after-deletion")
            .RunAsync();

    // `Show` receives the text `Ops.Uno()`, which would become `Ops.One()`.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerArgumentExpressionReference()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/caller-argument-expression-reference")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // `$"{21}"` calls `AppendFormatted(int)` without naming it; without it, the generic overload would run.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task InterpolatedStringHandlerMethod()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/interpolated-string-handler-method")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // `Ops.Size(null)` is fine, and `Ops.Length(null)` would warn, which fails a build that treats warnings as errors.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NullableContextDiffers()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/nullable-context-differs")
            .ExpectRefusal("not-equivalent")
            .RunAsync();

    // The record's `ToString` calls `PrintMembers` without naming it; without it, the compiler would write one that prints `Count`.
    [Fact]
    [Spec("C# spec §15.16 Record classes")]
    public Task RecordPrintMembers()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/record-print-members")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    // The reference is in the `#else` branch, which another configuration leaves out.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ReferenceInConditionalRegion()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/reference-in-conditional-region")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The disabled `#if` branch calls `Ops.Uno()`, which another configuration compiles.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DisabledCodeMentionsDuplicate()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/disabled-code-mentions-duplicate")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // `Pricing.Double` names the type through a property of the same name, which a static call does not evaluate.
    [Fact]
    [Spec("C# spec §12.8.7.2 Identical simple names and type names")]
    public Task StaticThroughColorColor()
        => ReplaceDuplicateMethodCase.InDirectory("basic/static-through-color-color")
            .RunAsync();

    // Within one generic type, each constructed type's calls stay on that constructed type.
    [Fact]
    [Spec("C# spec §15.3.8 Static and instance members")]
    public Task GenericTypeStatic()
        => ReplaceDuplicateMethodCase.InDirectory("basic/generic-type-static")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3.8 Static and instance members")]
    public Task GenericTypeAcrossTypes()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/generic-type-across-types")
            .ExpectRefusal("generic-type")
            .RunAsync();

    // Each method locks its own type object.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task Synchronized()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/synchronized")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // Only `Order` skips zeroing `stackalloc` memory.
    [Fact]
    [Spec("C# feature: SkipLocalsInit")]
    public Task SkipLocalsInit()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/skip-locals-init")
            .ExpectRefusal("not-equivalent")
            .RunAsync();

    // The runtime calls `Begin` without a reference to it.
    [Fact]
    [Spec("C# feature: module initializers")]
    public Task ModuleInitializer()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/module-initializer")
            .ExpectRefusal("implicit-reference")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task CurrentMethod()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/current-method")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task InterfaceImplementation()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/interface-implementation")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // `Box.Size` implements `ISized.Size` for `Crate`, which derives from `Box`.
    [Fact]
    [Spec("C# spec §18.6.5 Interface mapping")]
    public Task InterfaceImplementationInDerivedType()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/interface-implementation-in-derived-type")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task DifferentProjects()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/different-projects")
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task InstanceMethodsOfDifferentTypes()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/instance-methods-of-different-types")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    // `Add` would need widening, and it is a name the compiler looks up by pattern.
    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task WidenPatternName()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/widen-pattern-name")
            .Widening()
            .ExpectRefusal("inaccessible")
            .RunAsync();

    // Widening `Twice` can't help, since `Inner` is private.
    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task WidenPrivateContainer()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/widen-private-container")
            .Widening()
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    // Crefs, unqualified, qualified and with parameters, are retargeted to `Billing.Rules.Reduction`.
    [Fact]
    [Spec("C# spec §D.4.2 ID string format")]
    public Task CrefsAcrossTypes()
        => ReplaceDuplicateMethodCase.InDirectory("basic/crefs-across-types")
            .RunAsync();

    // Each `fixed` pins through the `GetPinnableReference` extension method in its own namespace.
    [Fact]
    [Spec("C# spec §24.7 The fixed statement")]
    public Task FixedExtensionPinnableReference()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/fixed-extension-pinnable-reference")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // Each spread enumerates with the `GetEnumerator` extension method in its own namespace.
    [Fact]
    [Spec("C# spec §12.8.25 Collection expressions")]
    public Task SpreadExtensionEnumerator()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/spread-extension-enumerator")
            .ExpectRefusal("not-equivalent")
            .NaiveShouldFail()
            .RunAsync();

    // Each local function locks the type it is in.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task SynchronizedLocalFunction()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/synchronized-local-function")
            .ExpectRefusal("lock-on-type")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds the duplicate by its name.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/string-names-symbol")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime finds the duplicate by its name.
    [Fact]
    [Spec("C# spec §12.3.2 Binding-time")]
    public Task DynamicAccessPossible()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/dynamic-access-possible")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler keeps one delegate of a static method for all the code of a type, and the kept method is in another one.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task MethodIdentityObservableSharedDelegate()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/method-identity-observable-shared-delegate")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute makes something else call the method, as those of a test framework do.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeThatMayCall()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/attribute-that-may-call")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // A method named `Main` may be the entry point, also in another type.
    [Fact]
    [Spec("C# spec §7.1 Application startup")]
    public Task NotReplaceableMain()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/not-replaceable-main")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    // The duplicate implements an interface member, and only calls through the interface reach it.
    [Fact]
    [Spec("C# spec §18.6.2 Explicit interface member implementations")]
    public Task NotReplaceableExplicitImplementation()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/not-replaceable-explicit-implementation")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    // A call of the kept method would need an object of its type.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task NotReplaceableInstanceInOtherType()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/not-replaceable-instance-in-other-type")
            .ExpectRefusal("not-replaceable")
            .RunAsync();

    // In another configuration, the kept method does more.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegionInKept()
        => ReplaceDuplicateMethodCase.InDirectory("refuse/preprocessor-region-in-kept")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}
