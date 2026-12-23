using RiktigRefactor.CSharp.JoinNestedIfs;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/JoinNestedIfs</c>.</summary>
public static class JoinNestedIfsCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("JoinNestedIfs/" + caseDirectory, JoinNestedIfsRefactoring.JoinAsync, NaiveIfStatements.JoinAsync);
}
