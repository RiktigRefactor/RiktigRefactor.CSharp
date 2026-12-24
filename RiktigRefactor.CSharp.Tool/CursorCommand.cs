using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Runs an experimental refactoring that is given a cursor position, and nothing else; <see cref="ExperimentalOption"/> has checked that the caller allows it.</summary>
public static class CursorCommand
{
    public static Task<int> RunAsync(
        CursorArguments arguments,
        Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> refactor,
        Func<Document, SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> describe,
        TextWriter standardOutput,
        TextWriter standardError,
        CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments, refactor, describe),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(
        CursorArguments arguments,
        Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> refactor,
        Func<Document, SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> describe)
        => new(
            (document, text, token) => refactor(document.Project.Solution, document.Id, Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)), true, arguments.AllowCallerInfoChanges, token),
            (document, text, token) => describe(document, text, arguments, token));
}
