using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Runs a refactoring that is given a cursor position, and nothing else.</summary>
public static class CursorCommand
{
    public static Task<int> RunAsync(
        CursorArguments arguments,
        Func<Solution, DocumentId, int, bool, CancellationToken, Task<RefactoringResult>> refactor,
        TextWriter standardOutput,
        TextWriter standardError,
        CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json),
            (document, text, token) => refactor(document.Project.Solution, document.Id, Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)), arguments.AllowCallerInfoChanges, token),
            standardOutput,
            standardError,
            cancellationToken);
}
