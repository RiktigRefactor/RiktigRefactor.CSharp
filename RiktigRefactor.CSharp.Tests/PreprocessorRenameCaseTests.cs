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

    // Where the region is compiled, its `foreach` would call the renamed method instead of the one of the interface.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ConstructInDisabledRegionLooksUpNewName()
        => RenameCase.InDirectory("preprocessor/construct-in-disabled-region-looks-up-new-name")
            .RenameTo("GetEnumerator")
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

    // A local can only be used in the member that declares it, so the region means another `result` in every configuration.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §7.7.1 General")]
    public Task LocalNameInDisabledRegionOfAnotherMember()
        => RenameCase.InDirectory("preprocessor/local-name-in-disabled-region-of-another-member")
            .RenameTo("doubled")
            .RunAsync();

    // The region uses the local, and it would not be renamed.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task LocalNameInDisabledRegionOfItsMember()
        => RenameCase.InDirectory("preprocessor/local-name-in-disabled-region-of-its-member")
            .RenameTo("sum")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration the member ends later, after a region that uses the local.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task LocalNameInDisabledRegionAfterConditionalEnd()
        => RenameCase.InDirectory("preprocessor/local-name-in-disabled-region-after-conditional-end")
            .RenameTo("sum")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration the last use of the name is in another member, and means the field.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task MemberClosedInDisabledRegion()
        => RenameCase.InDirectory("preprocessor/member-closed-in-disabled-region")
            .RenameTo("y")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}
