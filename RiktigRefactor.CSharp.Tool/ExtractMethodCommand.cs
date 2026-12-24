using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ExtractMethodCommand
{
    public static Task<int> RunAsync(ExtractMethodArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(ExtractMethodArguments arguments)
        => new(
            (document, text, token) => ExtractMethodRefactoring.ExtractAsync(document.Project.Solution, document.Id, SelectedSpan(text, arguments), arguments.NewName, arguments.AllowCallerInfoChanges, token),
            (document, text, token) => CommitDescriptions.ExtractMethodAsync(document, text, arguments, token));

    static TextSpan SelectedSpan(SourceText text, ExtractMethodArguments arguments)
    {
        var start = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.From));
        var end = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.To));
        if (end < start)
        {
            throw new ArgumentException($"`--to {arguments.To}` is before `--from {arguments.From}`.");
        }

        return TextSpan.FromBounds(start, end);
    }
}
