using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessRemoveCommentCaseTests
{
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task AloneOnItsLines()
        => RemoveCommentCase.InDirectory("success/alone-on-its-lines")
            .Selecting("// get the rows\n        // and sort them")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task AfterCode()
        => RemoveCommentCase.InDirectory("success/after-code")
            .Selecting("// last one")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task RunThatStartsAfterCode()
        => RemoveCommentCase.InDirectory("success/run-that-starts-after-code")
            .Selecting("// the first\n                       // and the second")
            .RunAsync();

    // Comments after code on consecutive lines are separate.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task BetweenLinesWithCommentsAfterCode()
        => RemoveCommentCase.InDirectory("success/between-lines-with-comments-after-code")
            .Selecting("// two")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task BlockCommentOnSeveralLines()
        => RemoveCommentCase.InDirectory("success/block-comment-on-several-lines")
            .Selecting("/* Adds\n         * one.\n         */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task DocumentationComment()
        => RemoveCommentCase.InDirectory("success/documentation-comment")
            .Selecting("/// <summary>Twice the count.</summary>\n    /// <param name=\"count\">Any number.</param>")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task OnTheLineOfAnEndifDirective()
        => RemoveCommentCase.InDirectory("success/on-the-line-of-an-endif-directive")
            .Selecting("// !FEATURE")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.4 Definition directives")]
    public Task OnTheLineOfADefineDirective()
        => RemoveCommentCase.InDirectory("success/on-the-line-of-a-define-directive")
            .Selecting("// our shop")
            .RunAsync();

    // It is a comment of its own, between two others.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentThatAToolReads()
        => RemoveCommentCase.InDirectory("success/comment-that-a-tool-reads")
            .Selecting("// ReSharper disable once ConvertToConstant.Local")
            .ExpectWarnings("The old comment is one that ReSharper or Rider may read: // ReSharper disable once ConvertToConstant.Local")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAboveOneThatAToolReads()
        => RemoveCommentCase.InDirectory("success/comment-above-one-that-a-tool-reads")
            .Selecting("// why")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task MoreBlankLinesBefore()
        => RemoveCommentCase.InDirectory("success/more-blank-lines-before")
            .Selecting("// one")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task MoreBlankLinesAfter()
        => RemoveCommentCase.InDirectory("success/more-blank-lines-after")
            .Selecting("// one")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BlankLinesOnlyBefore()
        => RemoveCommentCase.InDirectory("success/blank-lines-only-before")
            .Selecting("// one")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task StartOfTheFile()
        => RemoveCommentCase.InDirectory("success/start-of-the-file")
            .Selecting("// Totals")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task EndOfTheFile()
        => RemoveCommentCase.InDirectory("success/end-of-the-file")
            .Selecting("// end")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task EndOfTheFileWithoutLineBreak()
        => RemoveCommentCase.InDirectory("success/end-of-the-file-without-line-break")
            .Selecting("// end")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task OnlyCommentOfABlock()
        => RemoveCommentCase.InDirectory("success/only-comment-of-a-block")
            .Selecting("// impossible")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task OnlyCommentBetweenBraces()
        => RemoveCommentCase.InDirectory("success/only-comment-between-braces")
            .Selecting("/* impossible */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task AfterAnOpeningParenthesis()
        => RemoveCommentCase.InDirectory("success/after-an-opening-parenthesis")
            .Selecting("/* the size */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BeforeASemicolon()
        => RemoveCommentCase.InDirectory("success/before-a-semicolon")
            .Selecting("/* the count */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BeforeAComma()
        => RemoveCommentCase.InDirectory("success/before-a-comma")
            .Selecting("/* one */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BeforeAnArgument()
        => RemoveCommentCase.InDirectory("success/before-an-argument")
            .Selecting("/* two */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BetweenOperands()
        => RemoveCommentCase.InDirectory("success/between-operands")
            .Selecting("/* the count */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BeforeTheCodeOfItsLine()
        => RemoveCommentCase.InDirectory("success/before-the-code-of-its-line")
            .Selecting("/* the count */")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task BetweenTypeArgumentLists()
        => RemoveCommentCase.InDirectory("success/between-type-argument-lists")
            .Selecting("/* cells */")
            .RunAsync();

    // Without a space, the words would become one.
    [Fact]
    [Spec("C# spec §6.4.1 General")]
    public Task BetweenWords()
        => RemoveCommentCase.InDirectory("success/between-words")
            .Selecting("/* the count */")
            .NaiveShouldFail()
            .RunAsync();

    // Without a space, the operators would become one.
    [Fact]
    [Spec("C# spec §6.4.1 General")]
    public Task BetweenOperators()
        => RemoveCommentCase.InDirectory("success/between-operators")
            .Selecting("/* minus */")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task TextOfAnArgumentThatMayChange()
        => RemoveCommentCase.InDirectory("success/text-of-an-argument-that-may-change")
            .Selecting("/* the size */")
            .AllowingCallerInfoChanges("Program.cs:7")
            .RunAsync();

    // What is before an argument is not in its text.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task BesideTheTextOfAnArgument()
        => RemoveCommentCase.InDirectory("success/beside-the-text-of-an-argument")
            .Selecting("/* the size */")
            .RunAsync();
}
