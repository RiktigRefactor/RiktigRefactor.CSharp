using RiktigRefactor.CSharp.SimplifyConstantCondition;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/SimplifyConstantCondition</c>.</summary>
public static class SimplifyConstantConditionCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("SimplifyConstantCondition/" + caseDirectory, SimplifyConstantConditionRefactoring.SimplifyAsync, NaiveIfStatements.SimplifyAsync);
}
