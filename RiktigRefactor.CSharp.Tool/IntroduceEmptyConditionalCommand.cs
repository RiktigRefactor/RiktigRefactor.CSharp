using RiktigRefactor.CSharp.IntroduceEmptyConditional;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

public static class IntroduceEmptyConditionalCommand
{
    public static RunnableRefactoring Runnable(IntroduceEmptyConditionalArguments arguments)
        => new(
            (document, text, token) => IntroduceEmptyConditionalRefactoring.IntroduceAsync(
                document.Project.Solution,
                document.Id,
                Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)),
                arguments.Condition,
                experimental: true,
                token),
            (document, text, token) => CommitDescriptions.InMember("introduce-empty-conditional", "Introduce Empty Conditional")(document, text, new CursorArguments(arguments.Workspace, arguments.File, arguments.At, false, false), token));
}
