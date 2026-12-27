using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

/// <summary>Checks that the changed text parses as the original with a literal instead of the condition, and that the compiler makes the same choices for all the other code of the member.</summary>
public class ReplacedConditionVerifier(CursorContext context, ExpressionSyntax replaced, SyntaxNode expectedRoot, RewrittenSolution rewrite)
{
    public async Task<RefusalReason?> FindProblemAsync(CancellationToken cancellationToken)
    {
        var newDocument = rewrite.NewSolution.GetDocument(context.Document.Id)!;
        var newRoot = (await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        if (!SyntaxShape.AreEqual(expectedRoot, newRoot))
        {
            return CursorContext.RefuseAt(replaced, RefusalCodes.InternalVerificationFailed, "The changed code does not parse as intended.") with { Suggestion = "Please report this as a bug." };
        }

        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        return FindChangeInMember(newModel, newRoot, cancellationToken)
            ?? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);
    }

    RefusalReason? FindChangeInMember(SemanticModel newModel, SyntaxNode newRoot, CancellationToken cancellationToken)
    {
        var tokenBefore = newRoot.FindToken(NewPosition(replaced.GetFirstToken().GetPreviousToken().SpanStart));
        var literal = tokenBefore.GetNextToken().Parent!;

        // With a constant in it, a condition can be a constant itself.
        var difference = OperationVerifier.FindFirstDifference(
            OperationsAround(replaced, context.Model, cancellationToken),
            OperationsAround(literal, newModel, cancellationToken),
            new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, compareOtherConstants: false),
            new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), compareOtherConstants: false));
        return difference is null ? null : OperationVerifier.Changed(difference);
    }

    int NewPosition(int position) => rewrite.MapOld(context.Document.Id, position)!.Value.Start;

    /// <summary>The operations of the member that has the expression, without those of the expression.</summary>
    static IEnumerable<IOperation> OperationsAround(SyntaxNode expression, SemanticModel model, CancellationToken cancellationToken)
    {
        var member = OperationDescriber.Roots(model, cancellationToken).Where(root => root.Syntax.Span.Contains(expression.Span)).MinBy(root => root.Syntax.Span.Length)!;
        return OperationDescriber.Flatten(member).Where(operation => !expression.Span.Contains(operation.Syntax.Span));
    }
}
