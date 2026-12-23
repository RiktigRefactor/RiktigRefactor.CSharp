using RiktigRefactor.CSharp.ChainExclusiveIfs;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/ChainExclusiveIfs</c>.</summary>
public static class ChainExclusiveIfsCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("ChainExclusiveIfs/" + caseDirectory, ChainExclusiveIfsRefactoring.ChainAsync, NaiveIfStatements.ChainAsync);
}
