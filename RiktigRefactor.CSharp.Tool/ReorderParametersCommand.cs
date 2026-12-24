using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ReorderParametersCommand
{
    public static Task<int> RunAsync(ReorderParametersArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            (document, text, token) => ReorderParametersRefactoring.ReorderAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.Parameters,
                arguments.AllowEvaluationOrderChanges,
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.ReorderParametersAsync(document, text, arguments, token),
            standardOutput,
            standardError,
            cancellationToken);
}
