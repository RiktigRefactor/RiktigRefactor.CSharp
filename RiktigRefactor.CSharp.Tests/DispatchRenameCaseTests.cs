using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class DispatchRenameCaseTests
{
    // The method would start implementing the interface member, whose default runs now.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task DefaultInterfaceMethod()
        => RenameCase.InDirectory("dispatch/default-interface-method")
            .RenameTo("Greet")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The property would start implementing the interface property, whose default runs now.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task DefaultInterfaceProperty()
        => RenameCase.InDirectory("dispatch/default-interface-property")
            .RenameTo("Name")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The derived class lists the interface again, so its method would replace the base class's explicit implementation.
    [Fact]
    [Spec("C# spec §19.6.7 Interface re-implementation")]
    public Task ReimplementedInterface()
        => RenameCase.InDirectory("dispatch/reimplemented-interface")
            .RenameTo("Greet")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The interface is implemented by an inherited method, which the renamed one would hide.
    [Fact]
    [Spec("C# spec §19.6.6 Interface implementation inheritance")]
    public Task InheritedImplementationHidden()
        => RenameCase.InDirectory("dispatch/inherited-implementation-hidden")
            .RenameTo("Greet")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // In C# a method with an `out` parameter does not implement one with `ref`, but the runtime does not tell them apart.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task RuntimeIgnoresRefKind()
        => RenameCase.InDirectory("dispatch/runtime-ignores-ref-kind")
            .RenameTo("Next")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task RefKindsThatMatchNoSlot()
        => RenameCase.InDirectory("dispatch/ref-kinds-that-match-no-slot")
            .RenameTo("Clear")
            .RunAsync();

    // With `int` for `T`, both methods have the signature of the slot, and the runtime chooses the last.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task SameSignatureFromTypeArgument()
        => RenameCase.InDirectory("dispatch/same-signature-from-type-argument")
            .RenameTo("Format")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task OtherSignatureFromTypeArgument()
        => RenameCase.InDirectory("dispatch/other-signature-from-type-argument")
            .RenameTo("Format")
            .RunAsync();
}
