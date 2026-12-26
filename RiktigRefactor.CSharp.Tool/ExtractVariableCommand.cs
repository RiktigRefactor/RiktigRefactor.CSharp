using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class ExtractVariableCommand
{
    public static Task<int> RunAsync(ExtractVariableArguments arguments, TextWriter standardOutput, TextWriter standardError, CancellationToken cancellationToken)
        => RefactoringCommand.RunAsync(
            new CommonArguments(arguments.Workspace, arguments.File, arguments.Apply, arguments.Json, arguments.Commit),
            Runnable(arguments),
            standardOutput,
            standardError,
            cancellationToken);

    public static RunnableRefactoring Runnable(ExtractVariableArguments arguments)
        => new(
            (document, text, token) => ExtractVariableRefactoring.ExtractAsync(document.Project.Solution, document.Id, SelectedSpan(text, arguments), arguments.NewName, experimental: true, arguments.AllowCallerInfoChanges, OccurrencesOf(text, arguments), token),
            (document, text, token) => CommitDescriptions.ExtractVariableAsync(document, text, arguments, token));

    static OccurrenceOptions OccurrencesOf(SourceText text, ExtractVariableArguments arguments)
        => new([.. (arguments.Additional ?? []).Select(additional => ExtractConstantCommand.AdditionalSpan(text, additional))], arguments.All, arguments.AllowFewerEvaluations);

    static TextSpan SelectedSpan(SourceText text, ExtractVariableArguments arguments)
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
