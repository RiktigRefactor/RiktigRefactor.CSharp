using RiktigRefactor.CSharp.SplitAndCondition;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/SplitAndCondition</c>.</summary>
public static class SplitAndConditionCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("SplitAndCondition/" + caseDirectory, SplitAndConditionRefactoring.SplitAsync, NaiveIfStatements.SplitAsync);
}
