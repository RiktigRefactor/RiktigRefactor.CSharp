using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ThisExtractMethodCaseTests
{
    // `base.` means the same in an instance method of the same type, so the override is not called again.
    [Fact]
    [Spec("C# spec §12.8.15 Base access")]
    public Task BaseAccess()
        => ExtractMethodCase.InDirectory("this/base-access").RunAsync();

    [Fact]
    [Spec("C# spec §12.8.15 Base access")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task BaseAccessInLambda()
        => ExtractMethodCase.InDirectory("this/base-access-in-lambda").RunAsync();

    // The argument `count` is not rewritten, so its text is the same.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionThis()
        => ExtractMethodCase.InDirectory("this/caller-argument-expression-this").RunAsync();

    // The lambda still captures the same `this`, so two delegates made from it are still equal and unsubscribing works.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegateThatCapturesThis()
        => ExtractMethodCase.InDirectory("this/delegate-that-captures-this").RunAsync();

    // A member named without `this.` makes the method an instance method all the same.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task ImplicitThis()
        => ExtractMethodCase.InDirectory("this/implicit-this").RunAsync();

    // The selection uses no member, so the method is static although the member is not.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task InstanceMemberWithoutThis()
        => ExtractMethodCase.InDirectory("this/instance-member-without-this").RunAsync();

    // Every member of a `readonly struct` is readonly without saying so.
    [Fact]
    [Spec("C# spec §16.2.2 Struct modifiers")]
    public Task ReadonlyStruct()
        => ExtractMethodCase.InDirectory("this/readonly-struct").RunAsync();

    // An `init` accessor of a readonly struct can change `this`, and no method of the struct can.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    [Spec("C# spec §16.2.2 Struct modifiers")]
    public Task ReadonlyStructInitAccessor()
        => ExtractMethodCase.InDirectory("this/readonly-struct-init-accessor")
            .ExpectRefusal("struct-this")
            .RunAsync();

    [Fact]
    [Spec("C# feature: records")]
    public Task RecordStruct()
        => ExtractMethodCase.InDirectory("this/record-struct").RunAsync();

    // A static member used from an instance member needs no `this`.
    [Fact]
    [Spec("C# spec §15.3.8 Static and instance members")]
    public Task StaticMemberOfInstanceType()
        => ExtractMethodCase.InDirectory("this/static-member-of-instance-type").RunAsync();

    // In an instance method of a struct, `this` is the same variable, so assigning it changes the caller's struct.
    [Fact]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructAssignsThis()
        => ExtractMethodCase.InDirectory("this/struct-assigns-this").RunAsync();

    // In a constructor of a struct `this` is not yet assigned, so no instance method can be called.
    [Fact]
    [Spec("C# spec §16.4.9 Constructors")]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task StructConstructor()
        => ExtractMethodCase.InDirectory("this/struct-constructor")
            .ExpectRefusal("struct-this")
            .RunAsync();

    // The method would be an instance method, to not run the static constructor, and a struct constructor can't call one yet.
    [Fact]
    [Spec("C# spec §16.4.9 Constructors")]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task StructConstructorNoMember()
        => ExtractMethodCase.InDirectory("this/struct-constructor-no-member")
            .ExpectRefusal("struct-this")
            .RunAsync();

    // A lambda in a struct can't use `this`, which calling an instance method needs.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructLambda()
        => ExtractMethodCase.InDirectory("this/struct-lambda")
            .ExpectRefusal("struct-this")
            .RunAsync();

    // The getter is `readonly` by its own modifier.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructReadonlyGetter()
        => ExtractMethodCase.InDirectory("this/struct-readonly-getter").RunAsync();

    // The member is `readonly`, so the method is too: calling a method that is not would copy `this` first.
    [Fact]
    [Spec("C# spec §16.2.2 Struct modifiers")]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructReadonlyMember()
        => ExtractMethodCase.InDirectory("this/struct-readonly-member").RunAsync();

    // In a readonly member, a member that is not readonly runs on a copy of `this`.
    // The method is readonly too, so it still does.
    [Fact]
    [Spec("C# spec §16.4.5 This access")]
    [Spec("C# spec §16.2.2 Struct modifiers")]
    public Task StructReadonlyMemberCallsMutator()
        => ExtractMethodCase.InDirectory("this/struct-readonly-member-calls-mutator").RunAsync();

    // By the C# specification an instance member of a `default` struct runs without the static constructor, which a call of a static method would run.
    // So the method is an instance method although the selection uses no member.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §16.4.5 This access")]
    public Task StructStaticConstructorNoMember()
        => ExtractMethodCase.InDirectory("this/struct-static-constructor-no-member").RunAsync();

    // A static member of a struct calls a static method: the static constructor ran before the member did.
    [Fact]
    [Spec("C# spec §15.3.8 Static and instance members")]
    public Task StructStaticMember()
        => ExtractMethodCase.InDirectory("this/struct-static-member").RunAsync();

    // An instance method of a struct gets `this` by reference, so the writes reach the variable the member was called on.
    [Fact]
    [Spec("C# spec §16.4.5 This access")]
    [Spec("C# spec §16.8 Class and struct differences")]
    public Task StructWritesField()
        => ExtractMethodCase.InDirectory("this/struct-writes-field").RunAsync();

    // A method has its own `this`, so a parameter named `@this` is only a parameter.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    [Spec("C# spec §12.8.14 This access")]
    public Task VariableNamedThis()
        => ExtractMethodCase.InDirectory("this/variable-named-this").RunAsync();
}
