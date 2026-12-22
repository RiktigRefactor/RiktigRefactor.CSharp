using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RecognizedNameRenameCaseTests
{
    // The compiler finds the attribute by its full name and removes the calls.
    [Fact]
    [Spec("C# spec §23.5.3 The Conditional attribute")]
    public Task ConditionalAttribute()
        => RenameCase.InDirectory("recognized-name/conditional-attribute")
            .RenameTo("ConditionalAttribute")
            .ExpectRefusal("not-renameable")
            .NaiveShouldFail()
            .RunAsync();

    // The namespace gives the attribute in it the name the compiler looks for.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task Namespace()
        => RenameCase.InDirectory("recognized-name/namespace")
            .RenameTo("CompilerServices")
            .ExpectRefusal("not-renameable")
            .NaiveShouldFail()
            .RunAsync();

    // The destructor of a derived class calls `Finalize` of its base class.
    [Fact]
    [Spec("C# spec §15.13 Finalizers")]
    public Task CalledByDestructor()
        => RenameCase.InDirectory("recognized-name/finalize")
            .RenameTo("Finalize")
            .ExpectRefusal("not-renameable")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime calls this method of the type in a `[MarshalAs]` to get the marshaler.
    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.ICustomMarshaler")]
    public Task MarshalerFactory()
        => RenameCase.InDirectory("recognized-name/marshaler-factory")
            .RenameTo("Create")
            .ExpectRefusal("not-renameable")
            .NaiveShouldFail()
            .RunAsync();
}
