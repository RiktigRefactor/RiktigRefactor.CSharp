namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Change Comment tests, whose files are in directories under <c>Cases/ChangeComment</c>.</summary>
public static class ChangeCommentCase
{
    public static CommentCase InDirectory(string caseDirectory) => new("ChangeComment/" + caseDirectory);
}
