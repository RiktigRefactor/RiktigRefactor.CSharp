using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class NamespaceRenameCaseTests
{
    // The extension methods of the renamed namespace would be closer to the spread than those from the `using`.
    [Fact]
    [Spec("C# feature: collection expressions")]
    public Task NamespaceSpread()
        => RenameCase.InDirectory("implicit-name/namespace-spread")
            .RenameTo("App")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The extension methods of the renamed namespace would be closer to the loop than those from the `using`.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task NamespaceLoopDeconstruction()
        => RenameCase.InDirectory("implicit-name/namespace-loop-deconstruction")
            .RenameTo("App")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The operators of the renamed namespace would be closer to the comparison than those from the `using`.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task NamespaceTupleEquality()
        => RenameCase.InDirectory("implicit-name/namespace-tuple-equality")
            .RenameTo("App")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The extension methods of the renamed namespace would be closer to the `fixed` statement than those from the `using`.
    [Fact]
    [Spec("C# feature: pattern-based fixed statement")]
    public Task NamespaceFixed()
        => RenameCase.InDirectory("implicit-name/namespace-fixed")
            .RenameTo("App")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();
}
