using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ConsolidateConditionalFragments;

/// <summary>Consolidate Duplicate Conditional Fragments: when every branch of an <c>if</c>/<c>else if</c>/<c>else</c> chain ends with the same statement, one copy of it goes right after the chain, and none stays in the branches.</summary>
public static class ConsolidateConditionalFragmentsRefactoring
{
    public static Task<RefactoringResult> ConsolidateAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => EveryProject.RefactorAsync(
            solution,
            documentId,
            (oneProject, copy) => ConsolidateInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
            cancellationToken);

    static async Task<RefactoringResult> ConsolidateInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindIf() is not { } first || IfChain.IsElseIf(first))
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on the first `if` of a statement."));
        }

        var chain = IfChain.StartingAt(first);
        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false)
            ?? FindShapeProblem(chain)
            ?? FindProblem(context, chain, cancellationToken);
        return problem is null
            ? await Plan(context, chain).ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(problem);
    }

    static RefusalReason? FindShapeProblem(IfChain chain)
    {
        if (!chain.HasElse)
        {
            return CursorContext.RefuseAt(chain.Last, RefusalCodes.UnsupportedIf, "The `if` has no `else`, so the statement would also run when no branch does.");
        }

        if (StatementList.Around(chain.First) is null || !MovableStatement.EndsItsLine(chain.First))
        {
            return CursorContext.RefuseAt(chain.First, RefusalCodes.UnsupportedIf, "The `if` is not directly in a block or a `switch` section, or other code follows it on its last line, so there is no place for the statement after it.");
        }

        return chain.Branches.FirstOrDefault(branch => branch is not BlockSyntax { Statements.Count: > 0 }) is { } unsupported
            ? CursorContext.RefuseAt(unsupported, RefusalCodes.BranchesEndDifferently, "This branch has no braces, or no statement.")
            : null;
    }

    static RefusalReason? FindProblem(CursorContext context, IfChain chain, CancellationToken cancellationToken)
    {
        var branches = chain.Branches.Cast<BlockSyntax>().ToList();
        var kept = branches[^1].Statements.Last();
        return TriviaInside.FindDirective(context.Root, chain.First.Span)
            ?? OtherConfigurations.FindDifference(context.Root, [chain.First], cancellationToken)
            ?? branches.Select(branch => FindDifference(context, branch.Statements.Last(), kept, cancellationToken)).FirstOrDefault(problem => problem is not null)
            ?? branches.Select(branch => FindBranchProblem(context, branch, cancellationToken)).FirstOrDefault(problem => problem is not null);
    }

    static RefusalReason? FindBranchProblem(CursorContext context, BlockSyntax branch, CancellationToken cancellationToken)
        => MovableStatement.FindProblem(context, new StatementList(branch, branch.Statements), branch.Statements.Last(), cancellationToken)
            ?? MovableStatement.FindFunction(branch.Statements.Last())
            ?? MovableStatement.FindDisposal(branch);

    static RefusalReason? FindDifference(CursorContext context, StatementSyntax copy, StatementSyntax kept, CancellationToken cancellationToken)
    {
        if (copy == kept)
        {
            return null;
        }

        if (!SyntaxShape.AreEqual(copy, kept))
        {
            return CursorContext.RefuseAt(copy, RefusalCodes.BranchesEndDifferently, "This branch does not end with the same statement as the last one.");
        }

        if (!Comments(copy).SequenceEqual(Comments(kept), StringComparer.Ordinal))
        {
            return CursorContext.RefuseAt(copy, RefusalCodes.CommentWouldBeLost, "The comments of this copy of the statement differ from those of the copy that would be kept.");
        }

        return Names(copy).Zip(Names(kept)).Any(pair => !MeansTheSame(context.Model, pair.First, copy, pair.Second, kept, cancellationToken))
            ? CursorContext.RefuseAt(copy, RefusalCodes.BranchesEndDifferently, "A name in this copy of the statement refers to something else than in the last branch.")
            : null;
    }

    static IEnumerable<string> Comments(StatementSyntax statement)
        => statement.DescendantTrivia().Where(TriviaInside.IsComment).Select(comment => string.Join('\n', comment.ToString().Split('\n').Select(line => line.Trim())));

    static IEnumerable<SimpleNameSyntax> Names(StatementSyntax statement) => statement.DescendantNodes().OfType<SimpleNameSyntax>();

    static bool MeansTheSame(SemanticModel model, SimpleNameSyntax name, StatementSyntax copy, SimpleNameSyntax keptName, StatementSyntax kept, CancellationToken cancellationToken)
    {
        var (symbol, keptSymbol) = (model.GetSymbolInfo(name, cancellationToken), model.GetSymbolInfo(keptName, cancellationToken));
        if (IsDeclaredIn(copy, symbol.Symbol) || IsDeclaredIn(kept, keptSymbol.Symbol))
        {
            return IsDeclaredIn(copy, symbol.Symbol) && IsDeclaredIn(kept, keptSymbol.Symbol)
                && TokenIndex(copy, symbol.Symbol!.Locations[0].SourceSpan.Start) == TokenIndex(kept, keptSymbol.Symbol!.Locations[0].SourceSpan.Start);
        }

        return (symbol.Symbol is IDiscardSymbol && keptSymbol.Symbol is IDiscardSymbol)
            || (SymbolEqualityComparer.Default.Equals(symbol.Symbol, keptSymbol.Symbol) && symbol.CandidateSymbols.SequenceEqual(keptSymbol.CandidateSymbols, SymbolEqualityComparer.Default));
    }

    static bool IsDeclaredIn(StatementSyntax statement, ISymbol? symbol) => symbol is not null && symbol.Locations.Any(location => location.SourceTree == statement.SyntaxTree && statement.Span.Contains(location.SourceSpan));

    static int TokenIndex(StatementSyntax statement, int position) => statement.DescendantTokens().TakeWhile(token => token.SpanStart < position).Count();

    static Restructuring Plan(CursorContext context, IfChain chain)
    {
        var layout = new Reindentation(context);
        var copies = chain.Branches.Select(branch => ((BlockSyntax)branch).Statements.Last()).ToList();
        var kept = copies[^1];
        var moved = layout.MovedTo(MovableStatement.LinesWithComments(context, kept), layout.IndentationAt(kept.SpanStart), layout.IndentationAt(chain.First.SpanStart));
        var list = StatementList.Around(chain.First)!;
        var emptied = chain.First.RemoveNodes(copies, SyntaxRemoveOptions.KeepNoTrivia)!;
        return new Restructuring(
            [
                .. copies.Select(copy => SourceEdit.Delete(context.Document.Id, copy.FullSpan)),
                SourceEdit.Insert(context.Document.Id, chain.First.FullSpan.End, [.. moved]),
            ],
            context.Root.ReplaceNode(list.Container, list.With(list.Statements.SelectMany(statement => statement == chain.First ? [emptied, kept] : new[] { statement }))),
            chain.First.SpanStart)
        {
            DeletedCopies = copies[..^1],
            FindNewCopies = newIf => [StatementList.Around(newIf)!.Next(newIf)!],
        };
    }
}
