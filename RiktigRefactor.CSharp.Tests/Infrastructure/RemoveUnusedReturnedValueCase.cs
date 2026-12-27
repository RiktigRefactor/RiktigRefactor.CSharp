using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/RemoveUnusedReturnedValue</c>, whose cursor is on the value in a <c>return</c>, or where a caller receives it.</summary>
public static class RemoveUnusedReturnedValueCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("RemoveUnusedReturnedValue/" + caseDirectory, RemoveUnusedReturnedValueRefactoring.RemoveAsync, NaiveRemoveUnusedReturnedValue.RemoveAsync);
}
