using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.IntroduceEmptyConditional;

/// <summary>
/// Introduce Empty Conditional: puts an <c>if</c> with an <c>else</c>, both empty, before a statement, so that Move Statement into Branches can move what follows into both.
/// Evaluating the condition does nothing, as <see cref="HarmlessCondition"/> accepts only tests of variables.
/// </summary>
public static class IntroduceEmptyConditionalRefactoring
{
    public static Task<RefactoringResult> IntroduceAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string condition,
        bool experimental = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Introduce Empty Conditional", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => IntroduceInOneProjectAsync(oneProject, copy, position, condition, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> IntroduceInOneProjectAsync(Solution solution, DocumentId documentId, int position, string text, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindInnermostStatement() is not { } statement || StatementList.Around(statement) is not { } list)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on a statement directly in a block with braces, or in a section of a `switch`."));
        }

        var layout = new Reindentation(context);
        if (!layout.StartsItsLine(statement.SpanStart))
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedLayout, "The statement is not at the start of a line."));
        }

        if (await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false) is { } workspaceProblem)
        {
            return RefactoringResult.Refuse(workspaceProblem);
        }

        if (OtherConfigurations.FindDifference(context.Root, [statement], cancellationToken) is { } difference)
        {
            return RefactoringResult.Refuse(difference);
        }

        var condition = SyntaxFactory.ParseExpression(text, options: (CSharpParseOptions)context.Root.SyntaxTree.Options);
        if (condition.ContainsDiagnostics || condition.ToFullString() != text || condition.DescendantTrivia().Any(trivia => !trivia.IsKind(SyntaxKind.WhitespaceTrivia)))
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedCondition, $"`{text}` is not one expression on one line without a comment."));
        }

        if (WriteCondition(context, statement, condition) is not { } pieces)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedCondition, $"`{text}` has a name that means nothing, or several things, at this statement."));
        }

        var nextLine = layout.LineBreakAt(statement.SpanStart) + layout.IndentationAt(statement.SpanStart);
        var empty = SyntaxFactory.IfStatement(condition, SyntaxFactory.Block(), SyntaxFactory.ElseClause(SyntaxFactory.Block()));
        var plan = new Restructuring(
            [SourceEdit.Insert(documentId, statement.SpanStart, [new LiteralPiece("if ("), .. pieces, new LiteralPiece($"){nextLine}{{{nextLine}}}{nextLine}else{nextLine}{{{nextLine}}}{nextLine}")])],
            context.Root.ReplaceNode(list.Container, list.With(list.Statements.SelectMany(other => other == statement ? [empty, other] : new[] { other }))),
            statement.SpanStart)
        {
            AddedIf = new AddedIf((ifStatement, model) => HarmlessCondition.FindProblem(model, ifStatement.Condition, cancellationToken) is { } reason
                ? CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedCondition, reason)
                : null),
        };
        return await plan.ApplyAsync(context, allowCallerInfoChanges: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The condition with what each of its names means before the statement, or null if one has no single meaning.</summary>
    static List<SourcePiece>? WriteCondition(CursorContext context, StatementSyntax statement, ExpressionSyntax condition)
    {
        var pieces = new List<SourcePiece>();
        foreach (var token in condition.DescendantTokens())
        {
            pieces.Add(new LiteralPiece(token.LeadingTrivia.ToString()));
            if (token.Parent is SimpleNameSyntax name && name.Identifier == token)
            {
                ExpressionSyntax whole = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                if (context.Model.GetSpeculativeSymbolInfo(statement.SpanStart, whole, SpeculativeBindingOption.BindAsExpression).Symbol is not { } symbol)
                {
                    return null;
                }

                pieces.Add(new NamePiece(token.Text, new BindsToOriginal(symbol)));
            }
            else
            {
                pieces.Add(new LiteralPiece(token.Text));
            }

            pieces.Add(new LiteralPiece(token.TrailingTrivia.ToString()));
        }

        return pieces;
    }
}
