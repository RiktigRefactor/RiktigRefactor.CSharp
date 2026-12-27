using RiktigRefactor.CSharp.IntroduceEmptyConditional;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/IntroduceEmptyConditional</c>, whose cursor is on the statement that gets the <c>if</c> before it.</summary>
public static class IntroduceEmptyConditionalCase
{
    public static CursorCase InDirectory(string caseDirectory, string condition)
        => new(
            "IntroduceEmptyConditional/" + caseDirectory,
            (solution, document, position, experimental, _, cancellationToken) => IntroduceEmptyConditionalRefactoring.IntroduceAsync(solution, document, position, condition, experimental, cancellationToken),
            (solution, document, position) => NaiveIntroduceEmptyConditional.IntroduceAsync(solution, document, position, condition));
}
