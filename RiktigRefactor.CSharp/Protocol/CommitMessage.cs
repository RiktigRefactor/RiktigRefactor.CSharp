namespace RiktigRefactor.CSharp.Protocol;

/// <param name="Subject">The first line, including the Arlo's Commit Notation prefix.</param>
/// <param name="Body">The paragraph after the subject.</param>
/// <param name="Trailer">The trailer lines, one per line: the <c>Refactor:</c> trailer and the <c>Refactor-Tool:</c> trailer.</param>
public record CommitMessage(string Subject, string Body, string Trailer)
{
    public override string ToString() => $"{Subject}\n\n{Body}\n\n{Trailer}\n";
}
