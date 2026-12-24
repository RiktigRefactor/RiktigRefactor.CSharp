using System.CommandLine;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The options that every command that runs a refactoring takes, and that say what to do with its result.</summary>
public record ResultOptions(Option<bool> Apply, Option<bool> Json, Option<bool> CommitMessage, Option<bool> Commit)
{
    public CommitRequest CommitRequestOf(ParseResult parseResult)
    {
        if (parseResult.GetValue(this.Commit))
        {
            return CommitRequest.Commit;
        }

        return parseResult.GetValue(this.CommitMessage) ? CommitRequest.MessageOnly : CommitRequest.None;
    }

    public void AddTo(Command command)
    {
        command.Options.Add(this.Apply);
        command.Options.Add(this.Json);
        command.Options.Add(this.CommitMessage);
        command.Options.Add(this.Commit);
    }
}
