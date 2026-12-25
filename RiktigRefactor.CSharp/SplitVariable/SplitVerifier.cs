using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.SplitVariable;

/// <summary>Checks that the compiler makes the same choices as before for all code of the member, where only the assignment becomes a declaration, and some reads name the new variable.</summary>
public class SplitVerifier(CursorContext context, ISymbol variable, ExpressionStatementSyntax statement)
{
    public async Task<RefusalReason?> FindProblemAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var document = context.Document.Id;
        var newDocument = rewrite.NewSolution.GetDocument(document)!;
        var newRoot = (await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var value = ((AssignmentExpressionSyntax)statement.Expression).Right;
        var newDeclaration = newRoot.FindToken(rewrite.MapOld(document, value.SpanStart)!.Value.Start).Parent!.AncestorsAndSelf().OfType<LocalDeclarationStatementSyntax>().First();
        var newVariable = newDeclaration.Declaration.Variables[0];
        var declarations = new[] { rewrite.MapOld(document, variable.Locations[0].SourceSpan.Start)!.Value.Start, newVariable.SpanStart };

        var before = new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, operation => SymbolEqualityComparer.Default.Equals(VariableOf(operation), variable) ? "the variable" : null);
        var after = new OperationDescriber(
            rewrite.NewSolution,
            (changed, start) => (changed, start),
            operation => VariableOf(operation) is { Locations: [var location] } && location.SourceTree == newRoot.SyntaxTree && declarations.Contains(location.SourceSpan.Start) ? "the variable" : null);
        var difference = OperationVerifier.FindFirstDifference(
            OperationsOutside(context.Model, statement, value, cancellationToken),
            OperationsOutside(newModel, newDeclaration, newVariable.Initializer!.Value, cancellationToken),
            before,
            after);
        return difference is null
            ? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false)
            : OperationVerifier.Changed(difference);
    }

    static ISymbol? VariableOf(IOperation operation) => operation switch
    {
        ILocalReferenceOperation local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        _ => null,
    };

    /// <summary>The operations of the member, without those of <paramref name="changed"/> that are not part of <paramref name="value"/>.</summary>
    static IEnumerable<IOperation> OperationsOutside(SemanticModel model, StatementSyntax changed, ExpressionSyntax value, CancellationToken cancellationToken)
    {
        var member = OperationDescriber.Roots(model, cancellationToken).Where(root => root.Syntax.Span.Contains(changed.Span)).MinBy(root => root.Syntax.Span.Length)!;
        return OperationDescriber.Flatten(member).Where(operation => !changed.Span.Contains(operation.Syntax.Span) || value.Span.Contains(operation.Syntax.Span));
    }
}
