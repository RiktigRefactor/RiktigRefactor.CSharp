using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessChangeCommentCaseTests
{
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task AloneOnItsLines()
        => ChangeCommentCase.InDirectory("success/alone-on-its-lines")
            .Selecting("// get the rows\n        // and sort them")
            .GivenNewText("// Ties keep their order.")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task AfterCode()
        => ChangeCommentCase.InDirectory("success/after-code")
            .Selecting("// last one")
            .GivenNewText("// the longest")
            .RunAsync();

    // The further lines go in the column of the comment, whatever their indentation in the new text.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task RunThatStartsAfterCode()
        => ChangeCommentCase.InDirectory("success/run-that-starts-after-code")
            .Selecting("// the first\n                       // and the second")
            .GivenNewText("// one\n  // two\n  // three")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task RunUnderABanner()
        => ChangeCommentCase.InDirectory("success/run-under-a-banner")
            .Selecting("////////////////\n        // Totals\n        ////////////////")
            .GivenNewText("// Totals")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task BlockCommentWithStars()
        => ChangeCommentCase.InDirectory("success/block-comment-with-stars")
            .Selecting("/* Adds\n         * one.\n         */")
            .GivenNewText("/* Adds\n* one\n* more.\n*/")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task BlockCommentWithIndentedLines()
        => ChangeCommentCase.InDirectory("success/block-comment-with-indented-lines")
            .Selecting("/* Adds\n         * one.\n         */")
            .GivenNewText("/*\n    Adds:\n\n      one\n    */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task LineCommentToBlockComment()
        => ChangeCommentCase.InDirectory("success/line-comment-to-block-comment")
            .Selecting("// one")
            .GivenNewText("/* the count */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task BeforeAnArgument()
        => ChangeCommentCase.InDirectory("success/before-an-argument")
            .Selecting("/* the size */")
            .GivenNewText("/* count: */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task DocumentationComment()
        => ChangeCommentCase.InDirectory("success/documentation-comment")
            .Selecting("/// <summary>Twice the count.</summary>\n    /// <param name=\"count\">Any number.</param>")
            .GivenNewText("/// <summary>Doubles <paramref name=\"count\"/>.</summary>")
            .RunAsync();

    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task DocumentationCommentToOrdinaryOne()
        => ChangeCommentCase.InDirectory("success/documentation-comment-to-ordinary-one")
            .Selecting("/// <summary>Twice the count.</summary>\n    /// <param name=\"count\">Any number.</param>")
            .GivenNewText("// Twice the count.")
            .RunAsync();

    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task DocumentationBlockComment()
        => ChangeCommentCase.InDirectory("success/documentation-block-comment")
            .Selecting("/** <summary>Twice the count.</summary> */")
            .GivenNewText("/** <summary>Doubles the count.</summary> */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task InADirective()
        => ChangeCommentCase.InDirectory("success/in-a-directive")
            .Selecting("// not read")
            .GivenNewText("// nothing reads it")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task OnTheLineOfAnIfDirective()
        => ChangeCommentCase.InDirectory("success/on-the-line-of-an-if-directive")
            .Selecting("// the old way")
            .GivenNewText("// without the feature")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task BetweenIfAndEndif()
        => ChangeCommentCase.InDirectory("success/between-if-and-endif")
            .Selecting("// adds one")
            .GivenNewText("/* adds\n   one */")
            .RunAsync();

    // No configuration leaves it out.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task LineWithNumberSignOutsideIf()
        => ChangeCommentCase.InDirectory("success/line-with-number-sign-outside-if")
            .Selecting("/*\n#if FEATURE\n        */")
            .GivenNewText("/*\n#if OTHER\n*/")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task OldCommentThatAToolReads()
        => ChangeCommentCase.InDirectory("success/old-comment-that-a-tool-reads")
            .Selecting("// NOSONAR")
            .GivenNewText("// the count")
            .ExpectWarnings("The old comment is one that a security scanner may read: // NOSONAR")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task NewCommentThatAToolReads()
        => ChangeCommentCase.InDirectory("success/new-comment-that-a-tool-reads")
            .Selecting("// the count")
            .GivenNewText("// why // NOSONAR")
            .ExpectWarnings("The new comment is one that a security scanner may read: // why // NOSONAR")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task TextOfAnArgumentThatMayChange()
        => ChangeCommentCase.InDirectory("success/text-of-an-argument-that-may-change")
            .Selecting("/* the size */")
            .GivenNewText("/* four */")
            .AllowingCallerInfoChanges("Program.cs:7")
            .RunAsync();

    // The compiler looks for the mark only before the code.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task MarkOfAGeneratedFileAfterCode()
        => ChangeCommentCase.InDirectory("success/mark-of-a-generated-file-after-code")
            .Selecting("// <auto-generated/>")
            .GivenNewText("// Totals")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task InAnInterpolation()
        => ChangeCommentCase.InDirectory("success/in-an-interpolation")
            .Selecting("/* the count */")
            .GivenNewText("/* how many */")
            .RunAsync();
}
