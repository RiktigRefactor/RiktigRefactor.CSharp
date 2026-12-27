using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ConflictRenameCaseTests
{
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task LocalAlreadyInScope()
        => RenameCase.InDirectory("conflict/local-already-in-scope")
            .RenameTo("b")
            .ExpectRefusal("conflicting-declaration")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6 Methods")]
    public Task MethodWithSameSignature()
        => RenameCase.InDirectory("conflict/method-with-same-signature")
            .RenameTo("B")
            .ExpectRefusal("conflicting-declaration")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler gives the accessor of the indexer the same name.
    [Fact]
    [Spec("C# spec §15.3.10 Reserved member names")]
    public Task AccessorOfIndexer()
        => RenameCase.InDirectory("conflict/accessor-of-indexer")
            .RenameTo("get_Item")
            .ExpectRefusal("conflicting-declaration")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task ParameterNameAlreadyUsed()
        => RenameCase.InDirectory("conflict/parameter-name-already-used")
            .RenameTo("right")
            .ExpectRefusal("conflicting-declaration")
            .NaiveShouldFail()
            .RunAsync();

    // Tuple types that differ only in element names convert to each other, so not every use can be found.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleElement()
        => RenameCase.InDirectory("conflict/tuple-element")
            .RenameTo("columns")
            .ExpectRefusal("not-renameable")
            .RunAsync();
}
