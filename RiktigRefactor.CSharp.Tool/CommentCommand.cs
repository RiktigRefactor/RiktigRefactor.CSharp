using RiktigRefactor.CSharp.ChangeComment;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Runs Change Comment and Remove Comment.</summary>
public static class CommentCommand
{
    public static RunnableRefactoring Runnable(CommentArguments arguments)
    {
        var selection = $"{arguments.From}-{arguments.To}";
        return arguments.NewText is { } newText
            ? new(
                (document, text, token) => ChangeCommentRefactoring.ChangeAsync(document.Project.Solution, document.Id, ExtractConstantCommand.AdditionalSpan(text, selection), newText, experimental: true, arguments.AllowCallerInfoChanges, token),
                (document, text, token) => CommitDescriptions.CommentAsync("change-comment", "Change Comment", document, text, arguments, token))
            : new(
                (document, text, token) => RemoveCommentRefactoring.RemoveAsync(document.Project.Solution, document.Id, ExtractConstantCommand.AdditionalSpan(text, selection), experimental: true, arguments.AllowCallerInfoChanges, token),
                (document, text, token) => CommitDescriptions.CommentAsync("remove-comment", "Remove Comment", document, text, arguments, token));
    }
}
