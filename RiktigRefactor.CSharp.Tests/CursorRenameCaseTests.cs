using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class CursorRenameCaseTests
{
    // Console.WriteLine is declared in the framework.
    [Fact]
    public Task FrameworkMember()
        => RenameCase.InDirectory("cursor/framework-member")
            .RenameTo("Print")
            .ExpectRefusal("not-renameable")
            .RunAsync();

    // The cursor is on an empty line.
    [Fact]
    public Task Whitespace()
        => RenameCase.InDirectory("cursor/whitespace")
            .RenameTo("other")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Tuple types whose elements have other names convert to each other, so other code can use the element by another name.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleElement()
        => RenameCase.InDirectory("cursor/tuple-element")
            .RenameTo("Breadth")
            .ExpectRefusal("not-renameable")
            .RunAsync();
}
