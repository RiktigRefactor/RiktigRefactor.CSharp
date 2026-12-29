using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalChangeCommentCaseTests
{
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task OneLineOfARun()
        => ChangeCommentCase.InDirectory("refuse/one-line-of-a-run")
            .Selecting("// get the rows")
            .GivenNewText("// Sorts.")
            .ExpectRefusal(RefusalCodes.NotOneWholeComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task SameText()
        => ChangeCommentCase.InDirectory("refuse/same-text")
            .Selecting("// last one")
            .GivenNewText(" // last one ")
            .ExpectRefusal(RefusalCodes.CommentUnchanged)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task EmptyNewText()
        => ChangeCommentCase.InDirectory("refuse/empty-new-text")
            .Selecting("// last one")
            .GivenNewText("  ")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextWithABlankLine()
        => ChangeCommentCase.InDirectory("refuse/new-text-with-a-blank-line")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("// one\n\n// two")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextWithALineOfCode()
        => ChangeCommentCase.InDirectory("refuse/new-text-with-a-line-of-code")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("// one\nrows = [];")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    // A line that a tool reads is a comment of its own.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextWithALineThatAToolReads()
        => ChangeCommentCase.InDirectory("refuse/new-text-with-a-line-that-a-tool-reads")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("// one\n// NOSONAR")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextOfTwoKinds()
        => ChangeCommentCase.InDirectory("refuse/new-text-of-two-kinds")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("/// one\n// two")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextThatIsNoComment()
        => ChangeCommentCase.InDirectory("refuse/new-text-that-is-no-comment")
            .Selecting("// last one")
            .GivenNewText("last one")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextWithUnevenLines()
        => ChangeCommentCase.InDirectory("refuse/new-text-with-uneven-lines")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("// one\n// two\n  // three")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewBlockCommentWithoutEnd()
        => ChangeCommentCase.InDirectory("refuse/new-block-comment-without-end")
            .Selecting("// last one")
            .GivenNewText("/* last one")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextThatEndsEarly()
        => ChangeCommentCase.InDirectory("refuse/new-text-that-ends-early")
            .Selecting("/* the size */")
            .GivenNewText("/* one */ 1 + /* two */")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task LineCommentBeforeCode()
        => ChangeCommentCase.InDirectory("refuse/line-comment-before-code")
            .Selecting("/* the size */")
            .GivenNewText("// the size")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task BlockCommentOnTheLineOfADirective()
        => ChangeCommentCase.InDirectory("refuse/block-comment-on-the-line-of-a-directive")
            .Selecting("// the old way")
            .GivenNewText("/* the old way */")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextThatJoinsTheCommentBelow()
        => ChangeCommentCase.InDirectory("refuse/new-text-that-joins-the-comment-below")
            .Selecting("/* one */")
            .GivenNewText("// one")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewTextThatJoinsTheCommentAbove()
        => ChangeCommentCase.InDirectory("refuse/new-text-that-joins-the-comment-above")
            .Selecting("/* two */")
            .GivenNewText("// two")
            .ExpectRefusal(RefusalCodes.NewTextNotOneComment)
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task TextOfAnArgument()
        => ChangeCommentCase.InDirectory("refuse/text-of-an-argument")
            .Selecting("/* the size */")
            .GivenNewText("/* four */")
            .ExpectRefusal(RefusalCodes.CallerInfo)
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task MarkOfAGeneratedFile()
        => ChangeCommentCase.InDirectory("refuse/mark-of-a-generated-file")
            .Selecting("// <auto-generated/>")
            .GivenNewText("// Totals")
            .ExpectRefusal(RefusalCodes.CommentReadByLanguage)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task NewMarkOfAGeneratedFile()
        => ChangeCommentCase.InDirectory("refuse/new-mark-of-a-generated-file")
            .Selecting("// Totals")
            .GivenNewText("// <auto-generated/>")
            .ExpectRefusal(RefusalCodes.CommentReadByLanguage)
            .RunAsync();

    // Without documentation comments, which is an option of the project, it is an ordinary comment.
    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task MarkInTheDocumentationBeforeTheCode()
        => ChangeCommentCase.InDirectory("refuse/mark-in-the-documentation-before-the-code")
            .Selecting("/// <auto-generated/>")
            .GivenNewText("// Totals")
            .ExpectRefusal(RefusalCodes.CommentReadByLanguage)
            .RunAsync();

    // A configuration that leaves the code out reads the line as a directive.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task LineWithNumberSignBetweenIfAndEndif()
        => ChangeCommentCase.InDirectory("refuse/line-with-number-sign-between-if-and-endif")
            .Selecting("/* adds one */")
            .GivenNewText("/* adds\n#else\nmore */")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // With `FEATURE`, the comment is inside another one, which the new text would end.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task UnfinishedCommentInAnotherConfiguration()
        => ChangeCommentCase.InDirectory("refuse/unfinished-comment-in-another-configuration")
            .Selecting("// adds one")
            .GivenNewText("// adds */ one")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // With `FEATURE`, the line in the string is a directive, and a comment begins below it.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInAStringOfAnotherConfiguration()
        => ChangeCommentCase.InDirectory("refuse/directive-in-a-string-of-another-configuration")
            .Selecting("// adds one")
            .GivenNewText("// adds */ one")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task PlaceOfAnInterceptor()
        => ChangeCommentCase.InDirectory("refuse/place-of-an-interceptor")
            .Selecting("// the count")
            .GivenNewText("// how many")
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .RunAsync();
}
