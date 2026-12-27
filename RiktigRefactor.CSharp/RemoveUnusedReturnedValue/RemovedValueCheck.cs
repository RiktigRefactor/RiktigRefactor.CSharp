using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>
/// Compares what the compiler chose everywhere but in the statements that change, and in those how the values that are left are converted,
/// to the return type of the function and to what receives them in the callers.
/// </summary>
public class RemovedValueCheck(ReturningFunction function, IReadOnlyList<ReceivedValues> received, int index)
{
    const string Changed = "changed statement";

    IEnumerable<StatementSyntax> ChangedStatements => function.Returned.Select(tuple => (StatementSyntax)tuple.Parent!)
        .Concat(received.Where(values => values.Assignment is not null).Select(values => (StatementSyntax)values.Assignment!.Parent!));

    public async Task<RefusalReason?> FindProblemAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var before = ChangedStatements.ToHashSet();
        var after = new HashSet<SyntaxNode>();
        foreach (var statement in before)
        {
            var (changed, model) = await FindAsync(rewrite, statement, cancellationToken).ConfigureAwait(false);
            after.Add(changed);
            var oldModel = (await rewrite.OldSolution.GetDocument(statement.SyntaxTree)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            if (!ConversionsBefore(oldModel, statement, cancellationToken).SequenceEqual(ConversionsAfter(model, changed, cancellationToken), StringComparer.Ordinal))
            {
                return new RefusalReason(RefusalCodes.BindingWouldChange, "A value that is left would be converted in another way.", Ranges.FromSpan(statement.SyntaxTree, statement.Span), null);
            }
        }

        // A call whose value nothing uses has another type.
        var callsBefore = received.Where(values => values.Assignment is null).Select(values => values.Call.Node).ToHashSet();
        var callsAfter = new HashSet<SyntaxNode>();
        foreach (var call in callsBefore)
        {
            var (statement, _) = await FindAsync(rewrite, (StatementSyntax)call.Parent!, cancellationToken).ConfigureAwait(false);
            callsAfter.Add(((ExpressionStatementSyntax)statement).Expression);
        }

        return await DispatchVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, cancellationToken).ConfigureAwait(false)
            ?? await OperationVerifier.FindChangeAsync(
                rewrite.OldSolution,
                rewrite.NewSolution,
                rewrite.MapOld,
                new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, operation => before.Contains(operation.Syntax) || callsBefore.Contains(operation.Syntax) ? Changed : null),
                new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), operation => after.Contains(operation.Syntax) || callsAfter.Contains(operation.Syntax) ? Changed : null),
                root => OperationDescriber.Flatten(root, parent => before.Contains(parent.Syntax) ? [] : (IEnumerable<IOperation>)parent.ChildOperations),
                root => OperationDescriber.Flatten(root, parent => after.Contains(parent.Syntax) ? [] : (IEnumerable<IOperation>)parent.ChildOperations),
                cancellationToken).ConfigureAwait(false)
            ?? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);
    }

    static async Task<(StatementSyntax Statement, SemanticModel Model)> FindAsync(RewrittenSolution rewrite, StatementSyntax statement, CancellationToken cancellationToken)
    {
        var (document, start) = rewrite.MapOld(rewrite.OldSolution.GetDocumentId(statement.SyntaxTree)!, statement.GetLastToken().SpanStart)!.Value;
        var model = (await rewrite.NewSolution.GetDocument(document)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        return (root.FindToken(start).Parent!.FirstAncestorOrSelf<StatementSyntax>()!, model);
    }

    IEnumerable<string> ConversionsBefore(SemanticModel model, StatementSyntax statement, CancellationToken cancellationToken)
        => statement is ReturnStatementSyntax { Expression: TupleExpressionSyntax tuple }
            ? tuple.Arguments.Where((_, place) => place != index).Select(argument => Describe(model.GetConversion(argument.Expression, cancellationToken)))
            : model.GetDeconstructionInfo((AssignmentExpressionSyntax)((ExpressionStatementSyntax)statement).Expression).Nested.Where((_, place) => place != index).Select(part => part.Nested.IsEmpty ? Describe(part.Conversion!.Value) : "deconstructed");

    static IEnumerable<string> ConversionsAfter(SemanticModel model, StatementSyntax statement, CancellationToken cancellationToken) => statement switch
    {
        ReturnStatementSyntax { Expression: TupleExpressionSyntax { Arguments: var arguments } } => arguments.Select(argument => Describe(model.GetConversion(argument.Expression, cancellationToken))),
        ReturnStatementSyntax { Expression: { } alone } => [Describe(model.GetConversion(alone, cancellationToken))],
        LocalDeclarationStatementSyntax { Declaration.Variables: [{ Initializer.Value: { } value }] } => [Describe(model.GetConversion(value, cancellationToken))],
        ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax { Left: TupleExpressionSyntax or DeclarationExpressionSyntax } deconstruction } => model.GetDeconstructionInfo(deconstruction).Nested.Select(part => part.Nested.IsEmpty ? Describe(part.Conversion!.Value) : "deconstructed"),
        ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment } => [Describe(model.GetConversion(assignment.Right, cancellationToken))],
        _ => [],
    };

    static string Describe(Conversion conversion) => $"{conversion} {conversion.MethodSymbol?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}";
}
