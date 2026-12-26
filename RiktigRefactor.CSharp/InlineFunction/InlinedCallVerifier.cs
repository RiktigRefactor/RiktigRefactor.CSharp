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
/// Compares a program with one where a call is replaced by the body of the method:
/// the compiler must choose what it chose before for all code, where the call stands for the statements and the returned expression, and the calls in them must receive the same caller information.
/// </summary>
/// <param name="statement">The statement that holds the call, which the statements of the method come before.</param>
public class InlinedCallVerifier(SemanticModel model, InvocationExpressionSyntax call, StatementSyntax statement, InlinedMethod method, InlinedNames names)
{
    public FurtherChecks Checks => RewriteAndVerify.NoFurtherChecks with
    {
        FindProblemAsync = FindOtherChoiceAsync,
        FindCallerInfoChangesInCopiesAsync = FindCallerInfoChangesAsync,
    };

    static ISymbol? ReferencedVariable(IOperation operation) => operation switch
    {
        ILocalReferenceOperation local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        _ => null,
    };

    static (DocumentId? Document, int Start) PlaceOf(Solution solution, ISymbol variable)
        => variable.Locations is [{ SourceTree: { } tree } location, ..] ? (solution.GetDocumentId(tree), location.SourceSpan.Start) : (null, 0);

    /// <summary>
    /// The arguments become the values of new variables, which are checked by their types: a declaration converts its value as the call converted the argument.
    /// The method stays, so its own body has the same variables before and after; a variable is described alike there and in the copy.
    /// </summary>
    Task<RefusalReason?> FindOtherChoiceAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var methodDocument = rewrite.OldSolution.GetDocumentId(method.Declaration.SyntaxTree)!;
        var callerDocument = rewrite.OldSolution.GetDocumentId(call.SyntaxTree)!;
        var oldNames = new Dictionary<(DocumentId?, int), string>();
        var newNames = new Dictionary<(DocumentId?, int), string>();
        var newParameters = new HashSet<(DocumentId?, int)>();
        foreach (var variable in names.Variables)
        {
            var start = variable.Locations[0].SourceSpan.Start;
            var description = $"inlined variable {start}";
            oldNames[(methodDocument, start)] = description;
            AddNew(rewrite.MapOld(methodDocument, start), description);
            var copy = rewrite.FindDeclaration(InlinedNames.AnchorFor(variable));
            AddNew(copy, description);
            if (copy is var (document, newStart) && SymbolEqualityComparer.Default.Equals(variable.ContainingSymbol, method.Symbol) && variable is IParameterSymbol)
            {
                newParameters.Add((document, newStart));
            }

            if (names.UsedAsTheyAre.TryGetValue(variable, out var original))
            {
                oldNames[(callerDocument, original.Locations[0].SourceSpan.Start)] = description;
                AddNew(rewrite.MapOld(callerDocument, original.Locations[0].SourceSpan.Start), description);
            }
        }

        void AddNew((DocumentId Document, int Start)? place, string description)
        {
            if (place is var (document, start))
            {
                newNames[(document, start)] = description;
            }
        }

        var returned = WrittenOperations.Of(method.Model, method.Returned, cancellationToken)!;
        var statements = method.Statements.Select(inlined => method.Model.GetOperation(inlined, cancellationToken)!).ToList();
        var callOperation = model.GetOperation(call, cancellationToken);
        var statementOperation = model.GetOperation(statement, cancellationToken);

        IEnumerable<IOperation> WithMethod(IOperation operation)
            => operation.ChildOperations.SelectMany(child =>
                child == callOperation ? [returned]
                : child == statementOperation && operation is IBlockOperation ? [.. statements, child]
                : (IEnumerable<IOperation>)[child]);

        IEnumerable<IOperation> WithoutNewVariables(IOperation operation)
            => operation.ChildOperations.Where(child => !IsNewParameter(child)).Select(child => IsAddedDiscard(rewrite, child) ? ((ISimpleAssignmentOperation)child).Value : child);

        bool IsNewParameter(IOperation operation)
            => operation is IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [{ Symbol: { } variable }] }] } && newParameters.Contains(PlaceOf(rewrite.NewSolution, variable));

        return OperationVerifier.FindChangeAsync(
            rewrite.OldSolution,
            rewrite.NewSolution,
            rewrite.MapOld,
            new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, operation => ReferencedVariable(operation) is { } variable ? oldNames.GetValueOrDefault(PlaceOf(rewrite.OldSolution, variable)) : null, compareStrings: false, compareOtherConstants: false),
            new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), operation => ReferencedVariable(operation) is { } variable ? newNames.GetValueOrDefault(PlaceOf(rewrite.NewSolution, variable)) : null, compareStrings: false, compareOtherConstants: false),
            root => OperationDescriber.Flatten(root, WithMethod),
            root => OperationDescriber.Flatten(root, WithoutNewVariables),
            cancellationToken);
    }

    /// <summary>A call whose value nothing uses can become an expression that needs a `_ =` to be a statement.</summary>
    bool IsAddedDiscard(RewrittenSolution rewrite, IOperation operation)
        => operation is ISimpleAssignmentOperation { Target: IDiscardOperation, Syntax.Parent: ExpressionStatementSyntax added }
            && call.Parent is ExpressionStatementSyntax
            && rewrite.MapOld(rewrite.OldSolution.GetDocumentId(call.SyntaxTree)!, statement.GetLastToken().SpanStart) == (rewrite.NewSolution.GetDocumentId(added.SyntaxTree)!, added.GetLastToken().SpanStart);

    /// <summary>The copies are found by the code after the call, which has its original text.</summary>
    async Task<IReadOnlyList<CallerInfoChange>> FindCallerInfoChangesAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var next = call.GetLastToken().GetNextToken();
        var (document, start) = rewrite.MapOld(rewrite.OldSolution.GetDocumentId(call.SyntaxTree)!, next.SpanStart)!.Value;
        var newModel = (await rewrite.NewSolution.GetDocument(document)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var last = (await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false)).FindToken(start).GetPreviousToken();
        var returned = WithoutParentheses(method.Returned);
        var copy = last.Parent!.AncestorsAndSelf().OfType<ExpressionSyntax>().Select(WithoutParentheses).First(candidate => HasSameTokens(candidate, returned));
        var newStatement = copy.Ancestors().OfType<StatementSyntax>().First();
        var list = ((BlockSyntax)newStatement.Parent!).Statements;
        var copies = list.Skip(list.IndexOf(newStatement) - method.Statements.Count).Take(method.Statements.Count);
        return
        [
            .. method.Statements.Zip(copies).SelectMany(pair => CallerInfoChanges.FindInReplacedCode(method.Model, pair.First, newModel, pair.Second, cancellationToken)),
            .. CallerInfoChanges.FindInReplacedCode(method.Model, returned, newModel, copy, cancellationToken),
        ];
    }

    static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;

    /// <summary>The names of variables can differ.</summary>
    static bool HasSameTokens(SyntaxNode left, SyntaxNode right)
        => left.IsKind(right.Kind()) && left.DescendantTokens().Select(token => token.Kind()).SequenceEqual(right.DescendantTokens().Select(token => token.Kind()));
}
