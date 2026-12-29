namespace RiktigRefactor.CSharp.Tool;

/// <summary>The options of Change Comment and Remove Comment.</summary>
/// <param name="NewText">The new comment, or null to remove the old one.</param>
public record CommentArguments(string Workspace, string File, string From, string To, string? NewText, bool AllowCallerInfoChanges = false);
