using RiktigRefactor.CSharp.SplitVariable;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/SplitVariable</c>, which name the new variable <c>second</c> unless they give another name.</summary>
public static class SplitVariableCase
{
    public static CursorCase InDirectory(string caseDirectory, string newName = "second")
        => new(
            "SplitVariable/" + caseDirectory,
            (solution, document, position, experimental, _, cancellationToken) => SplitVariableRefactoring.SplitAsync(solution, document, position, newName, experimental, cancellationToken),
            (solution, document, position) => NaiveSplitVariable.SplitAsync(solution, document, position, newName));
}
