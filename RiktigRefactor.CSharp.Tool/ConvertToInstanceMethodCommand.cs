using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ConvertToInstanceMethodCommand
{
    public static Task<int> RunAsync(ConvertToInstanceMethodArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(ConvertToInstanceMethodArguments arguments)
        => new(
            (document, text, token) => ConvertToInstanceMethodRefactoring.MoveAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.Receiver,
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.ConvertToInstanceMethodAsync(document, text, arguments, token));
}
