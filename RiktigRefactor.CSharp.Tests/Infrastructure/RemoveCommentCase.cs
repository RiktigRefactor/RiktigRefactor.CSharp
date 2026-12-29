namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Remove Comment tests, whose files are in directories under <c>Cases/RemoveComment</c>.</summary>
public static class RemoveCommentCase
{
    public static CommentCase InDirectory(string caseDirectory) => new("RemoveComment/" + caseDirectory);
}
