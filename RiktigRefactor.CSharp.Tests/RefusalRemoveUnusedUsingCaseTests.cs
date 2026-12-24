using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalRemoveUnusedUsingCaseTests
{
    // The type comes from the namespace, so deleting the directive leaves an unknown name.
    [Fact]
    [Spec("C# spec §14.5.3 Using namespace directives")]
    [Spec("C# spec §7.8 Namespace and type names")]
    public Task NameIsUsed()
        => RemoveUnusedUsingCase.InDirectory("refusal/name-is-used")
            .ExpectRefusal(RefusalCodes.NameIsUsed)
            .NaiveShouldFail()
            .RunAsync();

    // The directive supplies the extension method, which is no name in the text.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ExtensionMethodIsUsed()
        => RemoveUnusedUsingCase.InDirectory("refusal/extension-method-is-used")
            .ExpectRefusal(RefusalCodes.NameIsUsed)
            .NaiveShouldFail()
            .RunAsync();

    // Max is found through the using static directive.
    [Fact]
    [Spec("C# spec §14.5.4 Using static directives")]
    public Task UsingStaticIsUsed()
        => RemoveUnusedUsingCase.InDirectory("refusal/using-static-is-used")
            .ExpectRefusal(RefusalCodes.NameIsUsed)
            .NaiveShouldFail()
            .RunAsync();

    // The alias is the name the declaration uses.
    [Fact]
    [Spec("C# spec §14.5.2 Using alias directives")]
    public Task AliasIsUsed()
        => RemoveUnusedUsingCase.InDirectory("refusal/alias-is-used")
            .ExpectRefusal(RefusalCodes.NameIsUsed)
            .NaiveShouldFail()
            .RunAsync();

    // The cursor is on a statement.
    [Fact]
    [Spec("C# spec §14.5.1 General")]
    public Task CursorNotOnUsing()
        => RemoveUnusedUsingCase.InDirectory("refusal/cursor-not-on-using")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    // A global directive affects other files, so it is not touched.
    [Fact]
    [Spec("C# spec §14.5.1 General")]
    public Task GlobalUsing()
        => RemoveUnusedUsingCase.InDirectory("refusal/global-using")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    // Code in a configuration that is not compiled might use the directive, which the compiler can't tell.
    [Fact]
    [Spec("C# spec §6.5.1 General")]
    public Task PreprocessorRegion()
        => RemoveUnusedUsingCase.InDirectory("refusal/preprocessor-region")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // A cref in a documentation comment mentions the name.
    [Fact]
    [Spec("C# spec §D.3 Recommended tags")]
    public Task DocCommentMentionsName()
        => RemoveUnusedUsingCase.InDirectory("refusal/doc-comment-mentions-name")
            .ExpectRefusal(RefusalCodes.NameIsUsed)
            .RunAsync();

    // Deleting the line would delete the other directive.
    [Fact]
    [Spec("C# spec §14.5.1 General")]
    public Task SharesLine()
        => RemoveUnusedUsingCase.InDirectory("refusal/shares-line")
            .ExpectRefusal(RefusalCodes.UnsupportedLayout)
            .RunAsync();

    // A documentation comment has the name, and the compiler counts its uses only where it reads such comments.
    [Fact]
    [Spec("C# spec §D.1 General (documentation comments)")]
    public Task NameInDocumentationComment()
        => RemoveUnusedUsingCase.InDirectory("refusal/name-in-documentation-comment")
            .ExpectRefusal("name-is-used")
            .RunAsync();
}
