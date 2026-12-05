using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class PreprocessorRenameCaseTests
{
    // The disabled region uses the name, and it would not be renamed or verified.
    // Not an edge case for the naive check: the program is only wrong when NEVER_DEFINED is defined.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DisabledRegionMentionsName()
        => RenameCase.InDirectory("preprocessor/disabled-region-mentions-name")
            .RenameTo("counter")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The escape is an `a`, so a build that compiles the region calls the renamed method.
    [Fact]
    [Spec("§6.4.3 Identifiers")]
    public Task EscapedNameInDisabledRegion()
        => RenameCase.InDirectory("preprocessor/escaped-name-in-disabled-region")
            .RenameTo("Title")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The region uses the attribute without the suffix of its name.
    [Fact]
    [Spec("§22.3 Attribute specification")]
    public Task AttributeInDisabledRegion()
        => RenameCase.InDirectory("preprocessor/attribute-in-disabled-region")
            .RenameTo("LabelAttribute")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}
