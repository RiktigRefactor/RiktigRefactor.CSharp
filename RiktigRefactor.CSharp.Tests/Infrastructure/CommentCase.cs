using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChangeComment;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// A Change Comment or Remove Comment test whose input (and, unless a refusal is expected, expected output) live as files in a directory.
/// The text of the comment gives the selection, since a selection marker is a comment itself, and would be a part of a line comment before it.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases</c>.</param>
public record CommentCase(string CaseDirectory)
{
    string Selected { get; init; } = string.Empty;

    string? NewText { get; init; }

    string? RefusalCode { get; init; }

    bool NaiveMustFail { get; init; }

    string[]? CallsWithChangedInfo { get; init; }

    string[] Warnings { get; init; } = [];

    /// <param name="text">What is selected, which is in the input once.</param>
    public CommentCase Selecting(string text) => this with { Selected = text };

    public CommentCase GivenNewText(string newText) => this with { NewText = newText };

    public CommentCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public CommentCase ExpectWarnings(params string[] toolMayReadComment) => this with { Warnings = toolMayReadComment };

    /// <param name="calls">The calls, as <c>file:line</c>, that the result must warn about.</param>
    public CommentCase AllowingCallerInfoChanges(params string[] calls) => this with { CallsWithChangedInfo = calls };

    public CommentCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            files => (files, Find(files)),
            RefactorAsync,
            NaiveAsync,
            CallsWithChangedInfo ?? [],
            checkComments: (_, _, result) => Assert.Equal(Warnings, result.Warnings.Where(warning => warning.Code != WarningCodes.CallerInfoChanged).Select(warning => warning.Code == WarningCodes.ToolMayReadComment ? warning.Message : warning.Code)));

    Selection Find(IReadOnlyDictionary<string, string> files)
    {
        var (file, text) = Assert.Single(files, file => file.Value.Contains(Selected, StringComparison.Ordinal));
        var start = text.IndexOf(Selected, StringComparison.Ordinal);
        Assert.Equal(start, text.LastIndexOf(Selected, StringComparison.Ordinal));
        return new Selection(file, start, start + Selected.Length);
    }

    Task<RefactoringResult> RefactorAsync(Solution solution, Selection selection)
    {
        var (document, span) = (TestWorkspace.FindDocument(solution, selection.File), TextSpan.FromBounds(selection.Start, selection.End));
        return NewText is null
            ? RemoveCommentRefactoring.RemoveAsync(solution, document, span, experimental: true, CallsWithChangedInfo is not null, TestContext.Current.CancellationToken)
            : ChangeCommentRefactoring.ChangeAsync(solution, document, span, NewText, experimental: true, CallsWithChangedInfo is not null, TestContext.Current.CancellationToken);
    }

    /// <summary>Puts the new text in place of the selection as it is, or nothing.</summary>
    async Task<Solution> NaiveAsync(Solution solution, Selection selection)
    {
        var document = TestWorkspace.FindDocument(solution, selection.File);
        var text = await solution.GetDocument(document)!.GetTextAsync(TestContext.Current.CancellationToken);
        return solution.WithDocumentText(document, text.Replace(TextSpan.FromBounds(selection.Start, selection.End), NewText ?? string.Empty));
    }
}
