using RiktigRefactor.CSharp.ConsolidateConditionalFragments;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>The cases under <c>Cases/ConsolidateConditionalFragments</c>.</summary>
public static class ConsolidateConditionalFragmentsCase
{
    public static CursorCase InDirectory(string caseDirectory)
        => new("ConsolidateConditionalFragments/" + caseDirectory, ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync, NaiveIfStatements.ConsolidateAsync);
}
