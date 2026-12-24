using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ReplaceDuplicateMethodCommand
{
    public static Task<int> RunAsync(ReplaceDuplicateMethodArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(ReplaceDuplicateMethodArguments arguments)
        => new(
            async (document, text, token) =>
            {
                var keepDocument = arguments.KeepFile is null ? document : RefactoringCommand.FindDocument(document.Project.Solution, arguments.KeepFile);
                var keepText = await keepDocument.GetTextAsync(token).ConfigureAwait(false);
                return await ReplaceDuplicateMethodRefactoring.ReplaceAsync(
                    document.Project.Solution,
                    keepDocument.Id,
                    Ranges.ToOffset(keepText, RefactoringCommand.ParsePosition(arguments.KeepAt)),
                    document.Id,
                    Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                    arguments.WidenAccessibility,
                    experimental: true,
                    arguments.AllowCallerInfoChanges,
                    token).ConfigureAwait(false);
            },
            (document, text, token) => CommitDescriptions.ReplaceDuplicateMethodAsync(document, text, arguments, token));
}
