using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Retargets the references and deletes the duplicate the same way the real refactoring does, but with no preconditions and no verification.
/// Edge-case tests must fail under this implementation, which proves they can detect a behavior change.
/// </summary>
public static class NaiveReplaceDuplicateMethod
{
    public static async Task<Solution> ReplaceAsync(Solution solution, ReplaceDuplicateMethodCursors cursors, bool widenAccessibility)
    {
        var (plan, refusal) = await ReplaceDuplicateMethodPlanner.PlanAsync(
            solution,
            TestWorkspace.FindDocument(solution, cursors.Keep.File),
            cursors.Keep.Start,
            TestWorkspace.FindDocument(solution, cursors.Duplicate.File),
            cursors.Duplicate.Start,
            checkPreconditions: false,
            widenAccessibility,
            CancellationToken.None);
        if (plan is null)
        {
            throw new InvalidOperationException($"The naive implementation can't plan this case: {refusal}");
        }

        return (await RewrittenSolution.ApplyAsync(solution, plan.Edits, CancellationToken.None)).NewSolution;
    }
}
