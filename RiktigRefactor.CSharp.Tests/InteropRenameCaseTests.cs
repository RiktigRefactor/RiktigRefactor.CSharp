using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class InteropRenameCaseTests
{
    // The entry point is already explicit, so only the method name changes.
    [Fact]
    public Task DllimportExplicitEntryPoint()
        => RenameCase.InDirectory("interop/dllimport-explicit-entry-point")
            .RenameTo("MeasureText")
            .RunAsync();

    // With no EntryPoint, DllImport calls the native function named like the method, so the rename has to write the old name as the entry point.
    [Fact]
    public Task DllimportImplicitEntryPoint()
        => RenameCase.InDirectory("interop/dllimport-implicit-entry-point")
            .RenameTo("MeasureText")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime finds the field by the string in the attribute.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessor()
        => RenameCase.InDirectory("interop/unsafe-accessor")
            .RenameTo("code")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // A local function can be a `[DllImport]` method too.
    [Fact]
    [Spec("C# feature: attributes on local functions")]
    public Task DllimportLocalFunction()
        => RenameCase.InDirectory("interop/dllimport-local-function")
            .RenameTo("MeasureText")
            .NaiveShouldFail()
            .RunAsync();
}
