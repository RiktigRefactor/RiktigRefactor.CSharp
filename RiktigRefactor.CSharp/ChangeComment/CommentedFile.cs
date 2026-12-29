using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>A file with a comment to change, as it was before.</summary>
public record CommentedFile(string Path, SourceText Text)
{
    public RefusalReason Refuse(TextSpan span, string code, string message, string? suggestion = null)
        => new(code, message, Ranges.FromSpan(Path, Text, span), suggestion);
}
