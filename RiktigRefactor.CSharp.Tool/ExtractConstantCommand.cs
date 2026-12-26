using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractConstant;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ExtractConstantCommand
{
    public static Task<int> RunAsync(ExtractConstantArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(ExtractConstantArguments arguments)
        => new(
            (document, text, token) => ExtractConstantRefactoring.ExtractAsync(
                document.Project.Solution,
                document.Id,
                Span(text, arguments.From, arguments.To),
                arguments.NewName,
                [.. arguments.Additional.Select(additional => AdditionalSpan(text, additional))],
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.ExtractConstantAsync(document, text, arguments, token));

    public static TextSpan AdditionalSpan(SourceText text, string additional)
    {
        var parts = additional.Split('-');
        return parts.Length == 2
            ? Span(text, parts[0], parts[1])
            : throw new ArgumentException($"`{additional}` is not a range. Use line:column-line:column.");
    }

    static TextSpan Span(SourceText text, string from, string to)
    {
        var start = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(from));
        var end = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(to));
        return end < start ? throw new ArgumentException($"`{to}` is before `{from}`.") : TextSpan.FromBounds(start, end);
    }
}
