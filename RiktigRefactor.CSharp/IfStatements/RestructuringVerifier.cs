using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// Checks that the changed text parses as the expected tree, and that the compiler makes the same choices for the code in it as before.
/// Only blocks, <c>if</c> statements and predefined <c>&amp;&amp;</c> and <c>!</c> operators are added, removed or regrouped, so everything else in the member must be the same operations in the same order.
/// </summary>
public class RestructuringVerifier(CursorContext context, Restructuring restructuring, RewrittenSolution rewrite)
{
    public async Task<RefusalReason?> FindProblemAsync(CancellationToken cancellationToken)
    {
        var newDocument = rewrite.NewSolution.GetDocument(context.Document.Id)!;
        var newRoot = (await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        if (!SyntaxShape.AreEqual(restructuring.ExpectedRoot, newRoot))
        {
            return CursorContext.RefuseAt(context.Root.FindToken(context.Position).GetLocation(), RefusalCodes.InternalVerificationFailed, "The changed code does not parse as intended.") with { Suggestion = "Please report this as a bug." };
        }

        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        return FindProblemWithAddedIf(newModel, newRoot)
            ?? FindChangeInMember(newModel, newRoot, cancellationToken)
            ?? FindChangeInCopies(newModel, newRoot, cancellationToken)
            ?? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<CallerInfoChange>> FindCallerInfoChangesInCopiesAsync(CancellationToken cancellationToken)
    {
        var newDocument = rewrite.NewSolution.GetDocument(context.Document.Id)!;
        var newRoot = (await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        return
        [
            .. PairsOfOldAndNewCopies(newRoot)
                .SelectMany(pair => CallerInfoChanges.FindInReplacedCode(context.Model, pair.Old, newModel, pair.New, cancellationToken))
                .DistinctBy(change => change.Location),
        ];
    }

    RefusalReason? FindChangeInMember(SemanticModel newModel, SyntaxNode newRoot, CancellationToken cancellationToken)
    {
        var skippedBefore = restructuring.DeletedCopies.Concat(restructuring.DeletedCode).Concat(restructuring.CopiedStatement is { } copied ? [copied] : []);
        var skippedAfter = AddedCode(newRoot);
        var member = MemberAt(context.Model, restructuring.MemberPosition, cancellationToken);
        var newMember = MemberAt(newModel, rewrite.MapOld(context.Document.Id, restructuring.MemberPosition)!.Value.Start, cancellationToken);

        // With a constant in it, a condition can be a constant itself.
        var compareConstants = restructuring.ReplacedWithConstant is null;
        var before = new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, compareOtherConstants: compareConstants);
        var after = new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), compareOtherConstants: compareConstants);
        return Difference(OperationVerifier.FindFirstDifference(InNewOrder(WithoutNesting(member, skippedBefore)), WithoutNesting(newMember, skippedAfter), before, after));
    }

    IEnumerable<SyntaxNode> AddedCode(SyntaxNode newRoot)
        => restructuring.AddedIf is not null ? [FindAddedIf(newRoot)]
            : restructuring.ReplacedWithConstant is { } replaced ? [newRoot.FindToken(rewrite.MapOld(context.Document.Id, replaced.GetFirstToken().GetPreviousToken().SpanStart)!.Value.Start).GetNextToken().Parent!]
            : restructuring.CopiedStatement is null ? []
            : FindNewCopies(newRoot);

    RefusalReason? FindProblemWithAddedIf(SemanticModel newModel, SyntaxNode newRoot)
        => restructuring.AddedIf is { } added ? added.FindProblem(FindAddedIf(newRoot), newModel) : null;

    IfStatementSyntax FindAddedIf(SyntaxNode newRoot)
    {
        var statement = newRoot.FindToken(rewrite.MapOld(context.Document.Id, restructuring.MemberPosition)!.Value.Start).Parent!.AncestorsAndSelf().OfType<StatementSyntax>()
            .First(candidate => StatementList.Around(candidate)?.Previous(candidate) is IfStatementSyntax added && !rewrite.IsOriginal(context.Document.Id, added.SpanStart));
        return (IfStatementSyntax)StatementList.Around(statement)!.Previous(statement)!;
    }

    RefusalReason? FindChangeInCopies(SemanticModel newModel, SyntaxNode newRoot, CancellationToken cancellationToken)
        => PairsOfOldAndNewCopies(newRoot)
            .Select(pair => FindChangeInCopy(newModel, pair.Old, pair.New, cancellationToken))
            .FirstOrDefault(problem => problem is not null);

    /// <summary>A copy declares its own variables, so a declaration in it is compared by which token of the copy it is.</summary>
    RefusalReason? FindChangeInCopy(SemanticModel newModel, StatementSyntax old, StatementSyntax copy, CancellationToken cancellationToken)
    {
        if (OperationOf(context.Model, old, cancellationToken) is not { } operation || OperationOf(newModel, copy, cancellationToken) is not { } newOperation)
        {
            return CursorContext.RefuseAt(old, RefusalCodes.UnsupportedConstruct, "The statement is one whose meaning can't be compared.");
        }

        var before = new OperationDescriber(rewrite.OldSolution, (document, start) => TokenIndex(old, context.Document.Id, document, start) ?? rewrite.MapOld(document, start));
        var after = new OperationDescriber(rewrite.NewSolution, (document, start) => TokenIndex(copy, context.Document.Id, document, start) ?? (document, start));
        return Difference(OperationVerifier.FindFirstDifference(OperationDescriber.Flatten(operation), OperationDescriber.Flatten(newOperation), before, after));
    }

    /// <summary>A <c>checked</c> or <c>unsafe</c> statement has no operation of its own, only its block; what it does to the arithmetic shows in the operations in it.</summary>
    static IOperation? OperationOf(SemanticModel model, StatementSyntax statement, CancellationToken cancellationToken) => statement switch
    {
        CheckedStatementSyntax arithmetic => model.GetOperation(arithmetic.Block, cancellationToken),
        UnsafeStatementSyntax pointers => model.GetOperation(pointers.Block, cancellationToken),
        _ => model.GetOperation(statement, cancellationToken),
    };

    static (DocumentId Document, int Start)? TokenIndex(StatementSyntax copy, DocumentId copyDocument, DocumentId document, int start)
        => document == copyDocument && copy.Span.Contains(start)
            ? (document, -1 - copy.DescendantTokens().TakeWhile(token => token.SpanStart < start).Count())
            : null;

    IEnumerable<(StatementSyntax Old, StatementSyntax New)> PairsOfOldAndNewCopies(SyntaxNode newRoot)
    {
        var olds = restructuring.CopiedStatement is { } copied ? [copied] : restructuring.DeletedCopies;
        return olds.SelectMany(old => FindNewCopies(newRoot).Select(copy => (old, copy)));
    }

    IReadOnlyList<StatementSyntax> FindNewCopies(SyntaxNode newRoot)
    {
        var start = rewrite.MapOld(context.Document.Id, restructuring.MemberPosition)!.Value.Start;
        return [.. restructuring.FindNewCopies(newRoot.FindToken(start).Parent!.AncestorsAndSelf().OfType<IfStatementSyntax>().First(candidate => candidate.SpanStart == start))];
    }

    static IOperation MemberAt(SemanticModel model, int position, CancellationToken cancellationToken)
        => OperationDescriber.Roots(model, cancellationToken).Where(root => root.Syntax.Span.Contains(position)).MinBy(root => root.Syntax.Span.Length)!;

    static IEnumerable<IOperation> WithoutNesting(IOperation member, IEnumerable<SyntaxNode> skipped)
    {
        var skippedSpans = skipped.Select(node => node.Span).ToList();
        return OperationDescriber.Flatten(member).Where(operation => !IsNesting(operation) && !skippedSpans.Any(span => span.Contains(operation.Syntax.Span)));
    }

    /// <summary>The operations of the original, with those of <see cref="Restructuring.SwappedBranches"/> where the change puts them.</summary>
    IEnumerable<IOperation> InNewOrder(IEnumerable<IOperation> operations)
    {
        if (restructuring.SwappedBranches is not { } branches)
        {
            return operations;
        }

        var all = operations.ToList();
        var first = all.Where(operation => branches.First.Span.Contains(operation.Syntax.Span)).ToList();
        var second = all.Where(operation => branches.Second.Span.Contains(operation.Syntax.Span)).ToList();
        var before = all.TakeWhile(operation => operation != first.FirstOrDefault() && operation != second.FirstOrDefault());
        return [.. before, .. second, .. first, .. all.Skip(before.Count() + first.Count + second.Count)];
    }

    /// <summary>The expected tree has every `!`, and the predefined one makes no other choice.</summary>
    static bool IsPredefinedNot(IOperation operation) => operation is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null };

    static bool IsNesting(IOperation operation)
        => operation is IBlockOperation or IConditionalOperation { Syntax: IfStatementSyntax } || AndOperands.IsPredefinedAnd(operation) || IsPredefinedNot(operation);

    static RefusalReason? Difference(IOperation? operation) => operation is null ? null : OperationVerifier.Changed(operation);
}
