using RiktigRefactor.CSharp.IntroduceParameter;

namespace RiktigRefactor.CSharp.Tool;

public static class IntroduceParameterCommand
{
    public static RunnableRefactoring Runnable(IntroduceParameterArguments arguments)
        => new(
            (document, text, token) => IntroduceParameterRefactoring.IntroduceAsync(
                document.Project.Solution,
                document.Id,
                ExtractConstantCommand.AdditionalSpan(text, $"{arguments.From}-{arguments.To}"),
                arguments.NewName,
                arguments.UseDefaultValue,
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.IntroduceParameterAsync(document, text, arguments, token));
}
