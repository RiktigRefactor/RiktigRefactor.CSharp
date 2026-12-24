using System.CommandLine;
using System.CommandLine.Invocation;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The option without which a command that runs an experimental refactoring refuses, before it looks at the workspace.</summary>
public static class ExperimentalOption
{
    public const string Name = "--experimental";

    /// <summary>Makes <paramref name="command"/> refuse unless it is given <c>--experimental</c>.</summary>
    public static void Require(Command command, Option<bool> jsonOption, TextWriter standardOutput, TextWriter standardError)
    {
        var run = (AsynchronousCommandLineAction)command.Action!;
        var experimentalOption = new Option<bool>(Name) { Description = "Run this experimental refactoring, which may change behavior of your program." };
        command.Options.Add(experimentalOption);
        command.Description = "Experimental, needs --experimental. " + command.Description;
        command.SetAction((parseResult, cancellationToken) => parseResult.GetValue(experimentalOption)
            ? run.InvokeAsync(parseResult, cancellationToken)
            : RefuseAsync(command.Name, parseResult.GetValue(jsonOption), standardOutput, standardError));
    }

    static async Task<int> RefuseAsync(string name, bool json, TextWriter standardOutput, TextWriter standardError)
    {
        var refusal = ExperimentalRefactorings.FindRefusal(name, isAllowed: false, Name)!;
        await RefactoringCommand.WriteRefusalAsync(refusal, json, standardOutput, standardError).ConfigureAwait(false);
        return RefactoringCommand.ExitRefused;
    }
}
