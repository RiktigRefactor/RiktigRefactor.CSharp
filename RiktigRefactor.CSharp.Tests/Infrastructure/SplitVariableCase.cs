using RiktigRefactor.CSharp.SplitVariable;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/SplitVariable</c>, which name the new variable <c>second</c>.</summary>
public static class SplitVariableCase
{
    const string NewName = "second";

    public static CursorCase InDirectory(string caseDirectory) => WithNewName(caseDirectory, NewName);

    public static CursorCase WithNewName(string caseDirectory, string newName)
        => new(
            "SplitVariable/" + caseDirectory,
            (solution, document, position, experimental, _, cancellationToken) => SplitVariableRefactoring.SplitAsync(solution, document, position, newName, experimental, cancellationToken),
            (solution, document, position) => NaiveSplitVariable.SplitAsync(solution, document, position, newName));
}
