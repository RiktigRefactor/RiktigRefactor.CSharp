using RiktigRefactor.CSharp.InlineFunction;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class InlineFunctionCommand
{
    public static RunnableRefactoring Runnable(InlineFunctionArguments arguments)
        => new(
            (document, text, token) => InlineFunctionRefactoring.InlineAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.InlineAll,
                arguments.NewLocalNames,
                experimental: true,
                arguments.AllowCallerInfoChanges,
                token),
            (document, text, token) => CommitDescriptions.InlineFunctionAsync(document, text, arguments, token));
}
