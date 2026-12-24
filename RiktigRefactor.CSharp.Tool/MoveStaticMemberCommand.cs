using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class MoveStaticMemberCommand
{
    public static Task<int> RunAsync(MoveStaticMemberArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(MoveStaticMemberArguments arguments)
        => new(
            (document, text, token) => MoveStaticMemberRefactoring.MoveAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.Target,
                arguments.WidenAccessibility,
                arguments.CreateTarget,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.MoveStaticMemberAsync(document, text, arguments, token));
}
