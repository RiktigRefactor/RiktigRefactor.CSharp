using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

/// <summary>
/// Replace Condition with Known Value: in a branch of an <c>if</c>, replaces a condition that the <c>if</c> already decided with <c>true</c> or <c>false</c>.
/// Every variable that it relies on is assigned nowhere in the <c>if</c> that tested it.
/// </summary>
public static class ReplaceConditionWithKnownValueRefactoring
{
    public static Task<RefactoringResult> ReplaceAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Replace Condition with Known Value", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => ReplaceInOneProjectAsync(oneProject, copy, selectedSpan, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ReplaceInOneProjectAsync(Solution solution, DocumentId documentId, TextSpan span, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, span.Start, cancellationToken).ConfigureAwait(false);
        var selected = context.Root.FullSpan.Contains(span) ? context.Root.DescendantNodes(node => node.Span.Contains(span)).OfType<ExpressionSyntax>().FirstOrDefault(node => node.Span == span) : null;
        if (selected is null || context.Model.GetTypeInfo(selected, cancellationToken).Type?.SpecialType != SpecialType.System_Boolean)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.InvalidSelection, "The selection is not exactly one expression of type `bool`."));
        }

        var known = new KnownConditions(context.Model, selected, cancellationToken);
        if (known.ValueOf(selected) is not { } value)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(selected, RefusalCodes.ConditionNotKnown, $"No `if` around `{selected}` in the same function decides its value, or evaluating it could do something."));
        }

        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false)
            ?? await FindProblemAsync(context, selected, known, cancellationToken).ConfigureAwait(false);
        return problem is null
            ? await ApplyAsync(context, selected, value, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(problem);
    }

    static async Task<RefusalReason?> FindProblemAsync(CursorContext context, ExpressionSyntax selected, KnownConditions known, CancellationToken cancellationToken)
    {
        if (RunTimeBinding.SeesWhetherConstant(context.Model, selected, cancellationToken))
        {
            return CursorContext.RefuseAt(selected, RefusalCodes.BindingWouldChange, "The value goes to a dynamic operation, which converts a constant in more ways than another value at run time.");
        }

        var deciding = known.Used.Select(used => used.If).Distinct().OrderBy(decided => decided.SpanStart).ToList();
        return known.Used.Select(used => UnchangedVariable.FindProblem(context.Model, used.Variable, used.If, cancellationToken)).FirstOrDefault(problem => problem is not null)
            ?? OtherConfigurations.FindDifference(context.Root, [.. deciding, selected.FirstAncestorOrSelf<StatementSyntax>()!], cancellationToken)
            ?? (selected.ContainsDirectives ? CursorContext.RefuseAt(selected, RefusalCodes.PreprocessorRegion, "The selection has a preprocessor directive in it.") : null)
            ?? (known.ReliesOnNamedConstant ? await ConfigurationDependentCode.FindRefusalAsync(context.Document.Project, "a constant might have another value there", cancellationToken).ConfigureAwait(false) : null);
    }

    static Task<RefactoringResult> ApplyAsync(CursorContext context, ExpressionSyntax selected, bool value, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var before = SyntaxFacts.IsIdentifierPartCharacter(context.Text[selected.SpanStart - 1]) ? " " : string.Empty;
        var after = SyntaxFacts.IsIdentifierPartCharacter(context.Text[selected.Span.End]) ? " " : string.Empty;
        var literal = SyntaxFactory.LiteralExpression(value ? SyntaxKind.TrueLiteralExpression : SyntaxKind.FalseLiteralExpression);
        var expectedRoot = context.Root.ReplaceNode(selected, literal);
        return RewriteAndVerify.RunAsync(
            context.Document.Project.Solution,
            [SourceEdit.Replace(context.Document.Id, selected.Span, new LiteralPiece(before + literal + after))],
            (name, _) => name.SyntaxTree == context.Root.SyntaxTree && selected.Span.Contains(name.Span),
            allowCallerInfoChanges,
            RewriteAndVerify.NoFurtherChecks with { FindProblemAsync = (rewrite, token) => new ReplacedConditionVerifier(context, selected, expectedRoot, rewrite).FindProblemAsync(token) },
            cancellationToken);
    }
}
