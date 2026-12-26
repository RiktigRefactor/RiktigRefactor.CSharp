using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class RenameCommand
{
    public const int ExitSuccess = RefactoringCommand.ExitSuccess;
    public const int ExitRefused = RefactoringCommand.ExitRefused;
    public const int ExitError = RefactoringCommand.ExitError;

    public static Task<int> RunAsync(RenameArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(RenameArguments arguments)
        => new(
            (document, text, token) => RenameRefactoring.RenameAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.NewName,
                arguments.AllowDynamicAccess,
                arguments.AllowNameTextChanges,
                arguments.AllowDynamicBindingAccess,
                arguments.AllowReflectionAccess,
                token),
            (document, text, token) => CommitDescriptions.RenameAsync(document, text, arguments, token));
}
