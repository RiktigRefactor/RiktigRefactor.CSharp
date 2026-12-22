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

    // The string names the native function, which keeps its name.
    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.DllImportAttribute")]
    public Task DllimportEntryPointNameof()
        => RenameCase.InDirectory("interop/dllimport-entry-point-nameof")
            .RenameTo("MeasureText")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The string can come from a constant elsewhere.
    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.DllImportAttribute")]
    public Task DllimportEntryPointConstant()
        => RenameCase.InDirectory("interop/dllimport-entry-point-constant")
            .RenameTo("MeasureText")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The string names the native library.
    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.DllImportAttribute")]
    public Task DllimportLibraryNameof()
        => RenameCase.InDirectory("interop/dllimport-library-nameof")
            .RenameTo("Runtime")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The string names the compilation symbol; without it, the compiler leaves out the calls and their arguments.
    [Fact]
    [Spec("C# spec §23.5.3 The Conditional attribute")]
    public Task ConditionalNameof()
        => RenameCase.InDirectory("interop/conditional-nameof")
            .RenameTo("Verbose")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The string names the parameter, but `nameof` refers to something else with the same name.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.CallerArgumentExpressionAttribute")]
    public Task CallerArgumentExpressionOtherNameof()
        => RenameCase.InDirectory("caller-info/caller-argument-expression-other-nameof")
            .RenameTo("limit")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute still names the same parameter.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.CallerArgumentExpressionAttribute")]
    public Task CallerArgumentExpressionNameof()
        => RenameCase.InDirectory("caller-info/caller-argument-expression-nameof")
            .RenameTo("expected")
            .RunAsync();

    // The runtime finds the type by the name in the string.
    [Fact]
    [Spec("§22 Attributes")]
    public Task UnsafeAccessorTypeNamesNamespace()
        => RenameCase.InDirectory("interop/unsafe-accessor-type-names-namespace")
            .RenameTo("Core")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The attribute is on the implementing part, and the cursor on the other.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task DllimportPartialMethod()
        => RenameCase.InDirectory("interop/dllimport-partial-method")
            .RenameTo("Absolute")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime looks for a native function named `get_answer`.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task DllimportPropertyAccessor()
        => RenameCase.InDirectory("interop/dllimport-property-accessor")
            .RenameTo("result")
            .ExpectRefusal("not-renameable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessorProperty()
        => RenameCase.InDirectory("interop/unsafe-accessor-property")
            .RenameTo("Code")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The accessor method has the name of the event's `add` accessor itself.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessorEvent()
        => RenameCase.InDirectory("interop/unsafe-accessor-event")
            .RenameTo("Struck")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec(".NET API System.Runtime.InteropServices.MarshalAsAttribute.MarshalType")]
    public Task MarshalTypeNamesType()
        => RenameCase.InDirectory("interop/marshal-type-names-type")
            .RenameTo("StringMarshaler")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}
