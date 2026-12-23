using RiktigRefactor.CSharp.MoveStatementIntoBranches;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/MoveStatementIntoBranches</c>.</summary>
public static class MoveStatementIntoBranchesCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("MoveStatementIntoBranches/" + caseDirectory, MoveStatementIntoBranchesRefactoring.MoveAsync, NaiveIfStatements.MoveAsync);
}
