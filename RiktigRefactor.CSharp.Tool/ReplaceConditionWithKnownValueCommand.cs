using RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

namespace RiktigRefactor.CSharp.Tool;

public static class ReplaceConditionWithKnownValueCommand
{
    public static RunnableRefactoring Runnable(ReplaceConditionWithKnownValueArguments arguments)
        => new(
            (document, text, token) => ReplaceConditionWithKnownValueRefactoring.ReplaceAsync(
                document.Project.Solution,
                document.Id,
                ExtractConstantCommand.AdditionalSpan(text, $"{arguments.From}-{arguments.To}"),
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.ReplaceConditionWithKnownValueAsync(document, text, arguments, token));
}
