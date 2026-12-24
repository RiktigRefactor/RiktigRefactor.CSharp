using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>
/// Compares a program with one where a call is replaced by what the method returns:
/// the compiler must choose what it chose before for all code, where the call stands for the returned expression, and the calls in that expression must receive the same caller information.
/// </summary>
public class InlinedCallVerifier(SemanticModel model, InvocationExpressionSyntax call, IMethodSymbol method, SemanticModel calleeModel, ExpressionSyntax returned)
{
    public FurtherChecks Checks => RewriteAndVerify.NoFurtherChecks with
    {
        FindProblemAsync = FindOtherChoiceAsync,
        FindCallerInfoChangesInCopiesAsync = FindCallerInfoChangesAsync,
    };

    static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;

    /// <summary>The arguments become the values of new variables, which are checked by their types: a declaration converts its value as the call converted the argument.</summary>
    Task<RefusalReason?> FindOtherChoiceAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var inlined = WrittenOperations.Of(calleeModel, returned, cancellationToken);
        var callOperation = model.GetOperation(call, cancellationToken);
        var newVariables = method.Parameters.Select(parameter => rewrite.FindDeclaration(InlineFunctionRefactoring.AnchorFor(parameter))!.Value.Start).ToList();

        // The method stays, so its own body has the same parameters before and after.
        var newMethod = rewrite.MapOld(rewrite.OldSolution.GetDocumentId(returned.SyntaxTree)!, method.Locations[0].SourceSpan.Start);

        string? DescribeOld(IOperation operation)
            => operation is IParameterReferenceOperation parameter && SymbolEqualityComparer.Default.Equals(parameter.Parameter.ContainingSymbol.OriginalDefinition, method.OriginalDefinition)
                ? $"inlined parameter {parameter.Parameter.Ordinal}"
                : null;

        string? DescribeNew(IOperation operation) => operation switch
        {
            IParameterReferenceOperation { Parameter: { } parameter } when parameter.ContainingSymbol.Locations[0] is { SourceTree: { } tree } location && newMethod == (rewrite.NewSolution.GetDocumentId(tree)!, location.SourceSpan.Start) => $"inlined parameter {parameter.Ordinal}",
            ILocalReferenceOperation { Local: { } local } when newVariables.IndexOf(local.Locations[0].SourceSpan.Start) is >= 0 and var index && IsInCallersTree(rewrite, local) => $"inlined parameter {index}",
            _ => null,
        };

        IEnumerable<IOperation> WithReturnedExpression(IOperation operation)
            => operation.ChildOperations.Select(child => child == callOperation ? inlined! : child);

        IEnumerable<IOperation> WithoutNewVariables(IOperation operation)
            => operation.ChildOperations.Where(child => child is not IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [{ Symbol: { } variable }] }] } || !newVariables.Contains(variable.Locations[0].SourceSpan.Start) || !IsInCallersTree(rewrite, variable));

        return OperationVerifier.FindChangeAsync(
            rewrite.OldSolution,
            rewrite.NewSolution,
            rewrite.MapOld,
            new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, DescribeOld, compareStrings: false, compareOtherConstants: false),
            new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), DescribeNew, compareStrings: false, compareOtherConstants: false),
            root => OperationDescriber.Flatten(root, WithReturnedExpression),
            root => OperationDescriber.Flatten(root, WithoutNewVariables),
            cancellationToken);
    }

    bool IsInCallersTree(RewrittenSolution rewrite, ILocalSymbol variable)
        => rewrite.NewSolution.GetDocumentId(variable.Locations[0].SourceTree) == rewrite.OldSolution.GetDocumentId(call.SyntaxTree);

    /// <summary>The copy of the returned expression is found by the code after it, which has its original text.</summary>
    async Task<IReadOnlyList<CallerInfoChange>> FindCallerInfoChangesAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var next = call.GetLastToken().GetNextToken();
        var (document, start) = rewrite.MapOld(rewrite.OldSolution.GetDocumentId(call.SyntaxTree)!, next.SpanStart)!.Value;
        var newModel = (await rewrite.NewSolution.GetDocument(document)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var last = (await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false)).FindToken(start).GetPreviousToken();
        var copy = last.Parent!.AncestorsAndSelf().OfType<ExpressionSyntax>().Select(WithoutParentheses).First(candidate => SyntaxFactory.AreEquivalent(candidate, WithoutParentheses(returned)));
        return CallerInfoChanges.FindInReplacedCode(calleeModel, returned, newModel, copy, cancellationToken);
    }
}
