using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Checks, for every case, that a successful refactoring warns about the comments that its output has no more, and about no other.
/// A documentation comment with a <c>cref</c> is left out, because its text can change with the name.
/// </summary>
public static class LostCommentCheck
{
    public static void AssertWarnedAbout(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after, RefactoringResult result)
    {
        var commentsBefore = before.SelectMany(file => CommentsIn(file.Key, file.Value)).ToList();
        var countsAfter = after.SelectMany(file => CommentsIn(file.Key, file.Value)).CountBy(comment => comment.Text, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal);
        var warnings = result.Warnings.Where(warning => warning.Code == WarningCodes.CommentLost).Select(warning => (warning.Location!.File, warning.Location.Start)).ToHashSet();
        var warned = commentsBefore.Where(comment => warnings.Contains((comment.File, comment.Start))).Select(comment => comment.Text).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(warnings.Count, result.Warnings.Count(warning => warning.Code == WarningCodes.CommentLost));
        Assert.Empty(commentsBefore.Select(comment => comment.Text).Where(text => !countsAfter.ContainsKey(text) && !text.Contains("cref=", StringComparison.Ordinal)).Except(warned));
        Assert.All(warned, text => Assert.True(commentsBefore.Count(comment => comment.Text == text) > countsAfter.GetValueOrDefault(text), $"`{text}` is reported as lost, but is still there."));
    }

    static IEnumerable<(string File, Position Start, string Text)> CommentsIn(string file, string text)
    {
        var tree = CSharpSyntaxTree.ParseText(text, ProgramRunner.ParseOptions);
        return tree.GetRoot().DescendantTrivia().Where(Comments.IsComment).Select(comment => (file, StartOf(comment), Comments.TextOf(comment)));
    }

    static Position StartOf(SyntaxTrivia comment)
    {
        var start = comment.GetLocation().GetLineSpan().StartLinePosition;
        return new Position(start.Line + 1, start.Character + 1);
    }
}
