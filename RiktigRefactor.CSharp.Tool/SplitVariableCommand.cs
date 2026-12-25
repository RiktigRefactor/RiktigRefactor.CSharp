using RiktigRefactor.CSharp.SplitVariable;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class SplitVariableCommand
{
    public static RunnableRefactoring Runnable(SplitVariableArguments arguments)
        => new(
            (document, text, token) => SplitVariableRefactoring.SplitAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.NewName,
                experimental: true,
                token),
            (document, text, token) => CommitDescriptions.SplitVariableAsync(document, text, arguments, token));
}
