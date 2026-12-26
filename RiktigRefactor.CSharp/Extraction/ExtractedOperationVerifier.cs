using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Compares everything the compiler bound before and after the extraction, in order:
/// the code around the selection, which must not notice that a call replaced it, and the selected code, which is now the function's body.
/// The only differences it accepts are that a variable from outside is now a parameter or local of the function, that a type parameter is one the function declares again,
/// and, in a lambda, that `this` is its `@this` parameter.
/// </summary>
public class ExtractedOperationVerifier
{
    readonly SemanticModel _oldModel;
    readonly SemanticModel _newModel;
    readonly ExtractionPlan _plan;
    readonly ExtractionForm _form;
    readonly ExtractedText _text;
    readonly InvocationExpressionSyntax _call;

    /// <summary>The call, or the `await` of it.</summary>
    readonly ExpressionSyntax _result;
    readonly FunctionBody _body;
    readonly OperationDescriber _outsideBefore;
    readonly OperationDescriber _outsideAfter;
    readonly OperationDescriber _insideBefore;
    readonly OperationDescriber _insideAfter;

    ExtractedOperationVerifier(Solution oldSolution, Solution newSolution, SemanticModel oldModel, SemanticModel newModel, ExtractionPlan plan, ExtractionForm form, ExtractedText text, InvocationExpressionSyntax call, FunctionBody body)
    {
        this._oldModel = oldModel;
        this._newModel = newModel;
        this._plan = plan;
        this._form = form;
        this._text = text;
        this._call = call;
        this._result = plan.Awaits is null ? call : call.FirstAncestorOrSelf<AwaitExpressionSyntax>() ?? (ExpressionSyntax)call;
        this._body = body;
        var changedDocument = oldSolution.GetDocumentId(oldModel.SyntaxTree)!;
        var fromOutside = plan.VariablesFromOutside.ToHashSet(SymbolEqualityComparer.Default);

        (DocumentId Document, int Start)? MapOld(DocumentId document, int start) => (document, document == changedDocument ? text.MapOffset(start) : start);
        (DocumentId Document, int Start)? MapOldInside(DocumentId document, int start)
            => document == changedDocument && text.DeclarationsRepeatedInFunction.TryGetValue(start, out var repeated) ? (document, repeated) : MapOld(document, start);
        (DocumentId Document, int Start)? KeepNew(DocumentId document, int start) => (document, start);
        string? DescribeThisIfPassed(IOperation operation)
            => form.PassesThisAsParameter && operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } ? DescribeVariable("this", operation) : null;
        string? DescribeIfDeclaredIn(TextSpan span, IOperation operation)
            => ReferencedVariable(operation) is { } variable && IsDeclaredIn(variable, span) ? DescribeVariable(variable.Name, operation) : null;
        string? DescribeIfOneOf(IReadOnlySet<ISymbol> variables, IOperation operation)
            => ReferencedVariable(operation) is { } variable && variables.Contains(variable) ? DescribeVariable(variable.Name, operation) : null;

        this._outsideBefore = new OperationDescriber(oldSolution, MapOld, operation => DescribeIfOneOf(plan.VariablesDeclaredInSelectionAndReturned, operation));
        this._outsideAfter = new OperationDescriber(newSolution, KeepNew, operation => DescribeIfDeclaredIn(text.CallSiteDeclarationsSpan, operation));
        this._insideBefore = new OperationDescriber(oldSolution, MapOldInside, operation => DescribeThisIfPassed(operation) ?? DescribeIfOneOf(fromOutside, operation));
        this._insideAfter = new OperationDescriber(newSolution, KeepNew, operation => DescribeIfDeclaredIn(text.DeclarationsSpan, operation));
    }

    public static async Task<string?> FindProblemAsync(Document oldDocument, Document newDocument, ExtractionPlan plan, ExtractionForm form, ExtractedText text, CancellationToken cancellationToken)
    {
        var oldModel = (await oldDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var newRoot = await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        if (FindFunction(newRoot, text) is not var (call, body))
        {
            return "The function and its call could not be found after the change.";
        }

        var verifier = new ExtractedOperationVerifier(oldDocument.Project.Solution, newDocument.Project.Solution, oldModel, newModel, plan, form, text, call, body);
        return verifier.FindProblemInside(cancellationToken) ?? verifier.FindProblemAtCall(cancellationToken) ?? verifier.FindProblemOutside(cancellationToken);
    }

    /// <summary>The call that replaced the selection, and the body of the function it calls: a lambda in the call, or a method declared elsewhere.</summary>
    public static (InvocationExpressionSyntax Call, FunctionBody Body)? FindFunction(SyntaxNode newRoot, ExtractedText text)
    {
        var atBody = newRoot.FindNode(new TextSpan(text.BodyStart, 0)).AncestorsAndSelf();
        if (text.InsertedFunctionSpan is { } functionSpan)
        {
            var method = atBody.OfType<MethodDeclarationSyntax>().FirstOrDefault(node => functionSpan.Contains(node.Span));
            var methodCall = newRoot.FindNode(text.CallSpan, getInnermostNodeForTie: true).DescendantNodesAndSelf().OfType<InvocationExpressionSyntax>().LastOrDefault(node => text.CallSpan.Contains(node.Span));
            return method is null || methodCall is null ? null : (methodCall, new FunctionBody(method.ExpressionBody?.Expression, method.Body));
        }

        var lambda = atBody.OfType<LambdaExpressionSyntax>().LastOrDefault(node => text.CallSpan.Contains(node.Span));
        var call = lambda?.Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault(node => text.CallSpan.Contains(node.Span));
        return lambda is null || call is null ? null : (call, new FunctionBody(lambda.ExpressionBody, lambda.Block));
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
        var newOperations = SelectedCodeInFunction().Select(node => this._newModel.GetOperation(node, cancellationToken)).ToList();
        if (oldOperations.Contains(null) || newOperations.Contains(null))
        {
            return "The compiler gives no meaning to a part of the selection.";
        }

        var isConvertedOnReturn = this._body.Expression is not null && newOperations[0]!.Parent is not IReturnOperation;
        return isConvertedOnReturn
            ? $"The {this._form.Noun} would convert the value it returns."
            : FindDifference(
                [.. oldOperations!, .. RootsIn(this._oldModel, [.. this._plan.Selection.TopLevelNodes], cancellationToken)],
                [.. newOperations!, .. RootsIn(this._newModel, [.. SelectedCodeInFunction()], cancellationToken)],
                this._insideBefore,
                this._insideAfter,
                OperationDescriber.Flatten);
    }

    /// <summary>The attributes and default values of the lambdas and local functions in the selection, which are not part of the operations around them.</summary>
    static IEnumerable<IOperation> RootsIn(SemanticModel model, IReadOnlyList<SyntaxNode> code, CancellationToken cancellationToken)
        => OperationDescriber.Roots(model, cancellationToken).Where(root => IsIn(code, root));

    static bool IsIn(IReadOnlyList<SyntaxNode> code, IOperation root) => code.Any(node => node.Span.Contains(root.Syntax.Span));

    /// <summary>The function's body without the locals declared before the selected code, and the `return` after it.</summary>
    IEnumerable<SyntaxNode> SelectedCodeInFunction()
        => this._body.Expression is { } expression
            ? [expression]
            : this._body.Block!.Statements.Skip(this._plan.VariablesDeclaredInLambda.Count).Take(this._plan.Selection.Statements.Count);

    /// <summary>The call must pass exactly the variables the selection used, and assign exactly those the code after it uses, without converting them.</summary>
    string? FindProblemAtCall(CancellationToken cancellationToken)
    {
        if (this._newModel.GetOperation(this._call, cancellationToken) is not IInvocationOperation invocation)
        {
            return $"The {this._form.Noun} is not called.";
        }

        var passed = invocation.Arguments.Select(argument => ReferencedVariable(argument.Value)).Where(variable => variable is not null).ToList();
        var passesThis = invocation.Arguments is [{ Value: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } }, ..];
        var mustPassThis = this._form.PassesThisAsParameter && this._plan.InstanceType is not null;
        var expectedCount = this._plan.VariablesPassedIn.Count + (mustPassThis ? 1 : 0);
        var passesOnlyWrittenArguments = invocation.Arguments.All(argument => argument.ArgumentKind == ArgumentKind.Explicit);
        if (invocation.Arguments.Length != expectedCount || passesThis != mustPassThis || !passesOnlyWrittenArguments || !AreSame(this._plan.VariablesPassedIn, passed))
        {
            return $"The {this._form.Noun} would not receive the same variables.";
        }

        var assigned = this._result.Parent is AssignmentExpressionSyntax assignment && !this._plan.Selection.IsExpression ? AssignedVariables(assignment.Left, cancellationToken) : [];
        var expected = this._plan.Selection.IsExpression ? [] : this._plan.VariablesReturned.Where(variable => !this._plan.VariablesDeclaredInSelectionAndReturned.Contains(variable)).ToList();
        return AreSame(expected, assigned)
            ? FindProblemWithReturn(cancellationToken)
            : $"The {this._form.Noun}'s result would not be assigned to the same variables.";
    }

    /// <summary>When the selection returned from the function around it, the call must end that function, and return the call's own value, of the type it returned, without converting it.</summary>
    string? FindProblemWithReturn(CancellationToken cancellationToken)
    {
        if (this._plan.ReturnOfFunction is not { } returnOfFunction)
        {
            return null;
        }

        var statement = this._call.FirstAncestorOrSelf<StatementSyntax>()!;
        var result = this._newModel.GetOperation(this._result, cancellationToken);
        var returnsTheCall = returnOfFunction.ValueType is { } valueType
            ? this._newModel.GetOperation(statement, cancellationToken) is IReturnOperation { ReturnedValue: { } returned } && returned == result && this._outsideBefore.Describe(valueType) == this._outsideAfter.Describe(result.Type)
            : statement is ExpressionStatementSyntax && result?.Type?.SpecialType == SpecialType.System_Void && (returnOfFunction.NeedsReturnAfterCall ? FindReturnAfterCall() is not null : ReturnOfFunction.EndsFunction(statement));
        return returnsTheCall ? null : $"The {this._form.Noun}'s result would not be returned as the selection returned it.";
    }

    /// <summary>The `return;` that was written after the call, or null when the call needs none.</summary>
    ReturnStatementSyntax? FindReturnAfterCall()
        => this._plan.ReturnOfFunction is { NeedsReturnAfterCall: true }
            && this._call.FirstAncestorOrSelf<StatementSyntax>()!.GetLastToken().GetNextToken().Parent is ReturnStatementSyntax { Expression: null } added
            && this._text.CallSpan.Contains(added.Span)
                ? added
                : null;

    bool AreSame(IReadOnlyList<ISymbol> oldVariables, IReadOnlyList<ISymbol?> newVariables)
        => oldVariables.Select(this._outsideBefore.Describe).SequenceEqual(newVariables.Select(this._outsideAfter.Describe), StringComparer.Ordinal);

    List<ISymbol?> AssignedVariables(ExpressionSyntax target, CancellationToken cancellationToken)
    {
        var targets = target is TupleExpressionSyntax tuple ? tuple.Arguments.Select(argument => argument.Expression) : [target];
        return [.. targets.OfType<IdentifierNameSyntax>().Select(name => this._newModel.GetSymbolInfo(name, cancellationToken).Symbol)];
    }

    string? FindProblemOutside(CancellationToken cancellationToken)
    {
        var selectedInFunction = SelectedCodeInFunction().ToList();
        var selected = this._plan.Selection.TopLevelNodes.Select(node => this._oldModel.GetOperation(node, cancellationToken)).ToList();
        SyntaxNode replacement = this._plan.Selection.IsExpression ? this._result : this._call.FirstAncestorOrSelf<StatementSyntax>()!;
        var replacementOperation = this._newModel.GetOperation(replacement, cancellationToken);
        var returnAfterCall = FindReturnAfterCall();
        var oldRoots = OperationDescriber.Roots(this._oldModel, cancellationToken).Where(root => !this._plan.Selection.Span.Contains(root.Syntax.Span));
        var newRoots = OperationDescriber.Roots(this._newModel, cancellationToken).Where(root => this._text.InsertedFunctionSpan?.Contains(root.Syntax.Span) != true && !IsIn(selectedInFunction, root));
        return FindDifference(
            oldRoots,
            newRoots,
            this._outsideBefore,
            this._outsideAfter,
            (root, isOld) => FlattenAround(root, operation => IsAddedEndOfFunction(operation) || (isOld ? IsSelectedOrScopeOfSelected(operation, selected) : operation == replacementOperation || (returnAfterCall is not null && operation.Syntax == returnAfterCall))));
    }

    /// <summary>The compiler adds a `return` without a value where the end of a function can be reached, as it can after a call that replaced a `return;` or a `throw`, and returning there is the same.</summary>
    static bool IsAddedEndOfFunction(IOperation operation) => operation is IReturnOperation { IsImplicit: true, ReturnedValue: null };

    /// <summary>
    /// An embedded statement that is not a block, such as the body of an `if`, is the scope of the variables it declares, which the compiler gives an implicit block of its own.
    /// When the statement is selected, those variables move with it, and the call that replaces it declares none, so it has no such block.
    /// </summary>
    static bool IsSelectedOrScopeOfSelected(IOperation operation, List<IOperation?> selected)
        => selected.Contains(operation) || (operation is IBlockOperation { IsImplicit: true, Operations: [var only] } && selected.Contains(only));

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

    /// <summary>The body of the function the selection became: an expression, or a block.</summary>
    public record FunctionBody(ExpressionSyntax? Expression, BlockSyntax? Block);
}
