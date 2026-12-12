using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Compares everything the compiler bound before and after the extraction, in order:
/// the code around the selection, which must not notice that a lambda call replaced it, and the selected code, which is now the lambda's body.
/// The only differences it accepts are that a variable from outside is now a parameter or local of the lambda, and `this` is its `@this` parameter.
/// </summary>
public class ExtractedOperationVerifier
{
    readonly SemanticModel _oldModel;
    readonly SemanticModel _newModel;
    readonly ExtractionPlan _plan;
    readonly InvocationExpressionSyntax _call;
    readonly LambdaExpressionSyntax _lambda;
    readonly OperationDescriber _outsideBefore;
    readonly OperationDescriber _outsideAfter;
    readonly OperationDescriber _insideBefore;
    readonly OperationDescriber _insideAfter;

    ExtractedOperationVerifier(Solution oldSolution, Solution newSolution, SemanticModel oldModel, SemanticModel newModel, ExtractionPlan plan, ExtractedText text, InvocationExpressionSyntax call, LambdaExpressionSyntax lambda)
    {
        this._oldModel = oldModel;
        this._newModel = newModel;
        this._plan = plan;
        this._call = call;
        this._lambda = lambda;
        var changedDocument = oldSolution.GetDocumentId(oldModel.SyntaxTree)!;
        var fromOutside = plan.VariablesFromOutside.ToHashSet(SymbolEqualityComparer.Default);

        (DocumentId Document, int Start)? MapOld(DocumentId document, int start) => (document, document == changedDocument ? text.MapOffset(start) : start);
        (DocumentId Document, int Start)? KeepNew(DocumentId document, int start) => (document, start);
        string? DescribeIfDeclaredIn(TextSpan span, IOperation operation)
            => ReferencedVariable(operation) is { } variable && IsDeclaredIn(variable, span) ? DescribeVariable(variable.Name, operation) : null;
        string? DescribeIfOneOf(IReadOnlySet<ISymbol> variables, IOperation operation)
            => ReferencedVariable(operation) is { } variable && variables.Contains(variable) ? DescribeVariable(variable.Name, operation) : null;

        this._outsideBefore = new OperationDescriber(oldSolution, MapOld, operation => DescribeIfOneOf(plan.VariablesDeclaredInSelectionAndReturned, operation));
        this._outsideAfter = new OperationDescriber(newSolution, KeepNew, operation => DescribeIfDeclaredIn(text.CallSiteDeclarationsSpan, operation));
        this._insideBefore = new OperationDescriber(
            oldSolution,
            MapOld,
            operation => operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } ? DescribeVariable("this", operation) : DescribeIfOneOf(fromOutside, operation));
        this._insideAfter = new OperationDescriber(newSolution, KeepNew, operation => DescribeIfDeclaredIn(text.DeclarationsSpan, operation));
    }

    public static async Task<string?> FindProblemAsync(Document oldDocument, Document newDocument, ExtractionPlan plan, ExtractedText text, CancellationToken cancellationToken)
    {
        var oldModel = (await oldDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var newRoot = await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var newSpan = new TextSpan(text.ReplacedSpan.Start, text.NewText.Length);
        var lambda = newRoot.FindNode(new TextSpan(text.BodyStart, 0)).AncestorsAndSelf().OfType<LambdaExpressionSyntax>().LastOrDefault(node => newSpan.Contains(node.Span));
        var call = lambda?.Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault(node => newSpan.Contains(node.Span));
        if (lambda is null || call is null)
        {
            return "The lambda call could not be found after the change.";
        }

        var verifier = new ExtractedOperationVerifier(oldDocument.Project.Solution, newDocument.Project.Solution, oldModel, newModel, plan, text, call, lambda);
        return verifier.FindProblemInside(cancellationToken) ?? verifier.FindProblemAtCall(cancellationToken) ?? verifier.FindProblemOutside(cancellationToken);
    }

    /// <summary>The variable or parameter that an operation reads, writes or declares.</summary>
    static ISymbol? ReferencedVariable(IOperation operation) => operation switch
    {
        ILocalReferenceOperation local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        _ => null,
    };

    static string DescribeVariable(string name, IOperation operation)
        => $"variable {name} {operation.Type?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)} constant {operation.ConstantValue.HasValue}";

    bool IsDeclaredIn(ISymbol variable, TextSpan span)
        => variable.Locations.Any(location => location.SourceTree == this._newModel.SyntaxTree && span.Contains(location.SourceSpan));

    string? FindProblemInside(CancellationToken cancellationToken)
    {
        var oldOperations = this._plan.Selection.TopLevelNodes.Select(node => this._oldModel.GetOperation(node, cancellationToken)).ToList();
        var newOperations = SelectedCodeInLambda().Select(node => this._newModel.GetOperation(node, cancellationToken)).ToList();
        if (oldOperations.Contains(null) || newOperations.Contains(null))
        {
            return "The compiler gives no meaning to a part of the selection.";
        }

        var isConvertedOnReturn = this._lambda.ExpressionBody is not null && newOperations[0]!.Parent is not IReturnOperation;
        return isConvertedOnReturn
            ? "The lambda would convert the value it returns."
            : FindDifference(oldOperations!, newOperations!, this._insideBefore, this._insideAfter, OperationDescriber.Flatten);
    }

    /// <summary>The lambda's body without the locals declared before the selected code, and the `return` after it.</summary>
    IEnumerable<SyntaxNode> SelectedCodeInLambda()
        => this._lambda.ExpressionBody is { } expression
            ? [expression]
            : this._lambda.Block!.Statements.Skip(this._plan.VariablesDeclaredInLambda.Count).Take(this._plan.Selection.Statements.Count);

    /// <summary>The call must pass exactly the variables the selection used, and assign exactly those the code after it uses, without converting them.</summary>
    string? FindProblemAtCall(CancellationToken cancellationToken)
    {
        if (this._newModel.GetOperation(this._call, cancellationToken) is not IInvocationOperation invocation)
        {
            return "The lambda is not called.";
        }

        var passed = invocation.Arguments.Select(argument => ReferencedVariable(argument.Value)).Where(variable => variable is not null).ToList();
        var passesThis = invocation.Arguments is [{ Value: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } }, ..];
        var expectedCount = this._plan.VariablesPassedIn.Count + (this._plan.InstanceType is null ? 0 : 1);
        if (invocation.Arguments.Length != expectedCount || passesThis != this._plan.InstanceType is not null || !AreSame(this._plan.VariablesPassedIn, passed))
        {
            return "The lambda would not receive the same variables.";
        }

        var assigned = this._call.Parent is AssignmentExpressionSyntax assignment && !this._plan.Selection.IsExpression ? AssignedVariables(assignment.Left, cancellationToken) : [];
        var expected = this._plan.Selection.IsExpression ? [] : this._plan.VariablesReturned.Where(variable => !this._plan.VariablesDeclaredInSelectionAndReturned.Contains(variable)).ToList();
        return AreSame(expected, assigned) ? null : "The lambda's result would not be assigned to the same variables.";
    }

    bool AreSame(IReadOnlyList<ISymbol> oldVariables, IReadOnlyList<ISymbol?> newVariables)
        => oldVariables.Select(this._outsideBefore.Describe).SequenceEqual(newVariables.Select(this._outsideAfter.Describe), StringComparer.Ordinal);

    List<ISymbol?> AssignedVariables(ExpressionSyntax target, CancellationToken cancellationToken)
    {
        var targets = target is TupleExpressionSyntax tuple ? tuple.Arguments.Select(argument => argument.Expression) : [target];
        return [.. targets.OfType<IdentifierNameSyntax>().Select(name => this._newModel.GetSymbolInfo(name, cancellationToken).Symbol)];
    }

    string? FindProblemOutside(CancellationToken cancellationToken)
    {
        var selected = this._plan.Selection.TopLevelNodes.Select(node => this._oldModel.GetOperation(node, cancellationToken)).ToList();
        SyntaxNode replacement = this._plan.Selection.IsExpression ? this._call : this._call.FirstAncestorOrSelf<StatementSyntax>()!;
        var replacementOperation = this._newModel.GetOperation(replacement, cancellationToken);
        var oldRoots = OperationDescriber.Roots(this._oldModel, cancellationToken).Where(root => !this._plan.Selection.Span.Contains(root.Syntax.Span));
        var newRoots = OperationDescriber.Roots(this._newModel, cancellationToken);
        return FindDifference(
            oldRoots,
            newRoots,
            this._outsideBefore,
            this._outsideAfter,
            (root, isOld) => FlattenAround(root, operation => isOld ? selected.Contains(operation) : operation == replacementOperation));
    }

    /// <summary>The operations of <paramref name="operation"/> without those that <paramref name="isReplaced"/> finds and everything in them.</summary>
    static IEnumerable<IOperation> FlattenAround(IOperation operation, Func<IOperation, bool> isReplaced)
    {
        if (isReplaced(operation))
        {
            yield break;
        }

        yield return operation;
        if (operation is IArgumentOperation { ArgumentKind: ArgumentKind.DefaultValue })
        {
            yield break;
        }

        foreach (var descendant in operation.ChildOperations.SelectMany(child => FlattenAround(child, isReplaced)))
        {
            yield return descendant;
        }
    }

    static string? FindDifference(IEnumerable<IOperation> oldRoots, IEnumerable<IOperation> newRoots, OperationDescriber before, OperationDescriber after, Func<IOperation, IEnumerable<IOperation>> flatten)
        => FindDifference(oldRoots, newRoots, before, after, (root, _) => flatten(root));

    static string? FindDifference(IEnumerable<IOperation> oldRoots, IEnumerable<IOperation> newRoots, OperationDescriber before, OperationDescriber after, Func<IOperation, bool, IEnumerable<IOperation>> flatten)
    {
        var oldOperations = oldRoots.SelectMany(root => flatten(root, true));
        var newOperations = newRoots.SelectMany(root => flatten(root, false));
        return OperationVerifier.FindFirstDifference(oldOperations, newOperations, before, after) is { } different
            ? $"The compiler would give `{different.Syntax}` another meaning."
            : null;
    }
}
