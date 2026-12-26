using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Refuses an async extraction that would lose a change of a value that flows with the execution, such as an <c>AsyncLocal</c> or the current culture.
/// An async function puts such values back when it returns, so code after a call of it would not see a change that it saw when the code was in place.
/// It looks at the selected code and at all code of the workspace that this can run; what a library changes without saying so is a documented limitation.
/// </summary>
public static class AmbientValues
{
    /// <summary>Refuses an async extraction when the code after the selection could miss a change that the selection makes.</summary>
    public static async Task<RefusalReason?> FindChangeAsync(Solution solution, SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        if (plan.Awaits is null || EndsEverythingInTheFunction(plan) || !await AmbientWrites.AreInWorkspaceAsync(solution, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var reached = new ReachableCode(solution, operation => AmbientWrites.IsWrite(operation, mayBeginScopes: true), cancellationToken);
        foreach (var operation in ExtractionPlanner.Operations(model, plan.Selection, cancellationToken))
        {
            if (AmbientWrites.IsWrite(operation, mayBeginScopes: false))
            {
                return Refuse(operation, "changes a value that flows with the execution");
            }

            if (await reached.FindFromAsync(operation, model).ConfigureAwait(false) is { } found)
            {
                return Refuse(operation, found == ReachableCode.Found.Match
                    ? "can run code that changes a value that flows with the execution"
                    : "runs code that can't be followed, and code of the workspace changes a value that flows with the execution");
            }
        }

        return null;
    }

    static RefusalReason Refuse(IOperation operation, string what)
        => new(
            RefusalCodes.ContainsAwait,
            $"`{ShortText.Of(operation.Syntax)}` {what}, such as an `AsyncLocal`. An async function puts it back when it returns, so the code after the call would not see the change.",
            Ranges.FromSpan(operation.Syntax.SyntaxTree, operation.Syntax.Span),
            "Shrink the selection to exclude this.");

    /// <summary>True if no code of the function runs after the selection: the function is async itself, and puts the values back for its callers.</summary>
    static bool EndsEverythingInTheFunction(ExtractionPlan plan)
    {
        if (plan.Selection.IsExpression || (plan.ReturnOfFunction is null && !ReturnOfFunction.EndsFunction(plan.Selection.Statements[^1])))
        {
            return false;
        }

        var function = plan.Selection.Statements[0].Ancestors().First(ExtractionPreconditions.IsFunction);
        var around = plan.Selection.Statements[0].Ancestors().TakeWhile(node => node != function).ToList();
        return !around.Exists(node => node is TryStatementSyntax or UsingStatementSyntax or CommonForEachStatementSyntax or LockStatementSyntax)
            && !function.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Any(declaration => declaration.UsingKeyword.RawKind != 0 && !plan.Selection.Span.Contains(declaration.Span));
    }
}
