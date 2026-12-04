using System.CommandLine;
using System.CommandLine.Invocation;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Keeps refactorings that don't meet the specification's bar from running unless the caller accepts that they may change behavior.</summary>
public static class ExperimentalRefactorings
{
    public const string OptionName = "--experimental";

    /// <summary>Makes <paramref name="command"/> refuse unless it is given <c>--experimental</c>.</summary>
    public static void RequireOption(Command command, Option<bool> jsonOption, TextWriter standardOutput, TextWriter standardError)
    {
        var run = (AsynchronousCommandLineAction)command.Action!;
        var experimentalOption = new Option<bool>(OptionName) { Description = "Run this experimental refactoring, which may change behavior." };
        command.Options.Add(experimentalOption);
        command.Description = "Experimental, needs --experimental. " + command.Description;
        command.SetAction((parseResult, cancellationToken) => parseResult.GetValue(experimentalOption)
            ? run.InvokeAsync(parseResult, cancellationToken)
            : RefuseAsync(command.Name, parseResult.GetValue(jsonOption), standardOutput, standardError));
    }

    static async Task<int> RefuseAsync(string name, bool json, TextWriter standardOutput, TextWriter standardError)
    {
        var refusal = RefactoringResult.Refuse(
            RefusalCodes.ExperimentalRefactoring,
            $"`{name}` is experimental: it has not been shown to keep behavior in every case it accepts.",
            suggestion: $"Pass `{OptionName}` to run it anyway, and review the change.");
        await RefactoringCommand.WriteRefusalAsync(refusal, json, standardOutput, standardError).ConfigureAwait(false);
        return RefactoringCommand.ExitRefused;
    }
}
