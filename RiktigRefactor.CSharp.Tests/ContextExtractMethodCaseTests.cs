using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ContextExtractMethodCaseTests
{
    // The attribute lets the body call APIs that only exist on that platform; the new method would not have it.
    [Fact]
    [Spec(".NET API System.Runtime.Versioning.SupportedOSPlatformAttribute")]
    public Task AttributeThatAllowsApi()
        => ExtractMethodCase.InDirectory("context/attribute-that-allows-api")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    // With the option, the member name that changes is reported at its call; the file stays the same, and line numbers are not compared.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    public Task CallerInfoAllowed()
        => ExtractMethodCase.InDirectory("context/caller-info-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:16")
            .RunAsync();

    // In the new method `[CallerMemberName]` would pass the new method's name.
    [Fact]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberName()
        => ExtractMethodCase.InDirectory("context/caller-member-name")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler calls the collection's `Add` for each element, with no call in the code, and would pass the new method's name.
    [Fact]
    [Spec("C# spec §12.8.25 Collection expressions")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameOfCollectionExpressionAdd()
        => ExtractMethodCase.InDirectory("context/caller-member-name-of-collection-expression-add")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler calls the collection's constructor, with no `new` in the code, and would pass the new method's name.
    [Fact]
    [Spec("C# spec §12.8.25 Collection expressions")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameOfCollectionExpressionConstructor()
        => ExtractMethodCase.InDirectory("context/caller-member-name-of-collection-expression-constructor")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler calls the enumerator's `Dispose` after the loop, with no call in the code, and would pass the new method's name.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameOfForeachDispose()
        => ExtractMethodCase.InDirectory("context/caller-member-name-of-foreach-dispose")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler calls the enumerator's `Dispose` after it spreads the elements, with no call in the code, and would pass the new method's name.
    [Fact]
    [Spec("C# spec §12.8.25 Collection expressions")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameOfSpreadDispose()
        => ExtractMethodCase.InDirectory("context/caller-member-name-of-spread-dispose")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler calls a ref struct's `Dispose` at the end of `using`, with no call in the code, and would pass the new method's name.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerMemberNameOfUsingDispose()
        => ExtractMethodCase.InDirectory("context/caller-member-name-of-using-dispose")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The overflow check applies to code textually inside `checked(...)`, which the new method is not: it would wrap around instead of throwing.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedExpressionAround()
        => ExtractMethodCase.InDirectory("context/checked-expression-around")
            .ExpectRefusal("arithmetic-context")
            .NaiveShouldFail()
            .RunAsync();

    // Roslyn gives a `checked(...)` expression no operation of its own to compare, so the shared analysis refuses it as a selection; a `checked` statement can be selected.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedExpressionSelected()
        => ExtractMethodCase.InDirectory("context/checked-expression-selected")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Roslyn gives a `checked` statement no operation of its own to compare either, so the shared analysis refuses it too.
    [Fact]
    [Spec("C# spec §13.12 The checked and unchecked statements")]
    public Task CheckedStatementSelected()
        => ExtractMethodCase.InDirectory("context/checked-statement-selected")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // After `#line` the compiler reports other line numbers and another file.
    [Fact]
    [Spec("C# spec §6.5.8 Line directives")]
    public Task LineDirectiveBeforeEndOfMember()
        => ExtractMethodCase.InDirectory("context/line-directive-before-end-of-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // After `#nullable disable` the same type names mean oblivious types.
    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task NullableDirectiveBeforeEndOfMember()
        => ExtractMethodCase.InDirectory("context/nullable-directive-before-end-of-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // `[Obsolete]` says something to callers of the member only.
    [Fact]
    [Spec("C# spec §23.5.4 The Obsolete attribute")]
    public Task ObsoleteMember()
        => ExtractMethodCase.InDirectory("context/obsolete-member").RunAsync();

    // The `#pragma` changes what the compiler reports from there on, and the new method would be after it.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task PragmaBeforeEndOfMember()
        => ExtractMethodCase.InDirectory("context/pragma-before-end-of-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The directives are before the selection, so the selection and the new method have the same state.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task PragmaRestoredBeforeSelection()
        => ExtractMethodCase.InDirectory("context/pragma-restored-before-selection").RunAsync();

    // A `#region` changes nothing the compiler does.
    [Fact]
    [Spec("C# spec §6.5.7 Region directives")]
    public Task RegionBeforeEndOfMember()
        => ExtractMethodCase.InDirectory("context/region-before-end-of-member").RunAsync();

    // Under `[SkipLocalsInit]` locals and `stackalloc` memory are not zeroed, and the new method would not have the attribute.
    [Fact]
    [Spec("C# feature: SkipLocalsInit")]
    public Task SkipLocalsInitMember()
        => ExtractMethodCase.InDirectory("context/skip-locals-init-member")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    [Fact]
    [Spec("C# feature: SkipLocalsInit")]
    public Task SkipLocalsInitModule()
        => ExtractMethodCase.InDirectory("context/skip-locals-init-module")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    // The attribute on the type covers the new method too, but the tool refuses it wherever it is, as the specification says.
    [Fact]
    [Spec("C# feature: SkipLocalsInit")]
    public Task SkipLocalsInitType()
        => ExtractMethodCase.InDirectory("context/skip-locals-init-type")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    // The static constructor waits for another thread that calls the instance member.
    // A call of a static method there would wait for the static constructor, and neither would finish, so the method is an instance method, whose call does not start the static constructor.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §15.3.8 Static and instance members")]
    public Task StaticConstructorInstanceMember()
        => ExtractMethodCase.InDirectory("context/static-constructor-instance-member").RunAsync();

    // The lambda runs on another thread while the static constructor waits for it.
    // It is compiled into another class, so it runs without waiting; a call of a static method of this class would wait forever.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task StaticConstructorLambda()
        => ExtractMethodCase.InDirectory("context/static-constructor-lambda")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // A static member only runs once the static constructor has started, on its thread or after it, so a call of a static method waits for nothing new.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticConstructorStaticMember()
        => ExtractMethodCase.InDirectory("context/static-constructor-static-member").RunAsync();

    // The attribute acts around the member's body: the moved code still runs inside the member's call, under its lock.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.MethodImplAttribute")]
    public Task SynchronizedMember()
        => ExtractMethodCase.InDirectory("context/synchronized-member").RunAsync();

    // The project may check arithmetic by default, and then only the `unchecked` block lets this wrap around.
    [Fact]
    [Spec("C# spec §13.12 The checked and unchecked statements")]
    public Task UncheckedStatementAround()
        => ExtractMethodCase.InDirectory("context/unchecked-statement-around")
            .ExpectRefusal("arithmetic-context")
            .RunAsync();

    // A tool that rewrites the body of methods with this attribute would not rewrite the new method.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task UnknownAttribute()
        => ExtractMethodCase.InDirectory("context/unknown-attribute")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task UnknownAttributeOnLambda()
        => ExtractMethodCase.InDirectory("context/unknown-attribute-on-lambda")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    [Spec("C# spec §15.7 Properties")]
    public Task UnknownAttributeOnProperty()
        => ExtractMethodCase.InDirectory("context/unknown-attribute-on-property")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .RunAsync();

    // The member makes its body an unsafe context, so the method is `unsafe` too.
    [Fact]
    [Spec("C# spec §24.2 Unsafe contexts")]
    public Task UnsafeMember()
        => ExtractMethodCase.InDirectory("context/unsafe-member").RunAsync();

    // An `unsafe` statement around the selection makes the method `unsafe`.
    [Fact]
    [Spec("C# spec §24.2 Unsafe contexts")]
    public Task UnsafeStatement()
        => ExtractMethodCase.InDirectory("context/unsafe-statement").RunAsync();

    // The type is unsafe, and the method is declared in it, so it needs no modifier.
    [Fact]
    [Spec("C# spec §24.2 Unsafe contexts")]
    public Task UnsafeType()
        => ExtractMethodCase.InDirectory("context/unsafe-type").RunAsync();

    // The `var` local is a nullable `StringBuilder?`, but not null at the end of the selection; the method returns `StringBuilder`, so the code after the call still knows that, and gets no warning.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NotNullVarReturned()
        => ExtractMethodCase.InDirectory("context/not-null-var-returned").RunAsync();

    // A `string?` that the selection assigns a value that is not null is returned as `string`.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NotNullAssignedReturned()
        => ExtractMethodCase.InDirectory("context/not-null-assigned-returned").RunAsync();

    // In a returned tuple, the element of the nullable `var` local that is not null is not nullable.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NotNullTupleReturned()
        => ExtractMethodCase.InDirectory("context/not-null-tuple-returned").RunAsync();

    // A nullable value type has no type that says it is not null, so the code after the call gets a warning; a warning changes nothing the program does, so it is extracted anyway.
    [Fact]
    [Spec("C# spec §8.3.12 Nullable value types")]
    public Task NullableValueReturnedWithWarning()
        => ExtractMethodCase.InDirectory("context/nullable-value-returned-with-warning").RunAsync();
}
