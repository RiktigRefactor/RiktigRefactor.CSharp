using RiktigRefactor.CSharp.ExtractObjectFromArguments;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ExtractObjectCommand
{
    public static Task<int> RunAsync(ExtractObjectArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json),
            (document, text, token) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.Parameters,
                arguments.TypeName,
                arguments.ParameterName,
                arguments.AllowCallerInfoChanges,
                token),
            standardOutput,
            standardError,
            cancellationToken);
}
