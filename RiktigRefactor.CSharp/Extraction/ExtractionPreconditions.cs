using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>The conditions under which running the selection in a function that is called where the selection was, with its variables copied in and out, is known to keep behavior.</summary>
public static class ExtractionPreconditions
{
    public static RefusalReason? FindProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
        => FindSyntaxProblem(plan.Selection, form)
            ?? FindContextProblem(model, plan.Selection, form, cancellationToken)
            ?? FindControlFlowProblem(model, plan, form)
            ?? FindReturnProblem(plan, form)
            ?? FindAwaitProblem(model, plan, form, cancellationToken)
            ?? FindThisProblem(model, plan, form)
            ?? FindExpressionProblem(model, plan, form, cancellationToken)
            ?? FindStatementProblem(plan, form)
            ?? FindLocalFunctionUsedOutside(model, plan, form, cancellationToken)
            ?? FindVariableProblem(model, plan, form, cancellationToken)
            ?? FindCaptureSharedByRunsAfterGoto(plan, form)
            ?? FindConditionalCallProblem(model, plan, form, cancellationToken)
            ?? OverloadedLambdas.FindProblem(model, plan, cancellationToken)
            ?? FindComparableDelegate(model, plan, form, cancellationToken)
            ?? DelegateCaches.FindProblem(model, plan, form, cancellationToken)
            ?? FindUnmovableOperation(model, plan, form, cancellationToken)
            ?? FindTypeWrittenAsAnother(model, plan, form)
            ?? FindStructThatMayReferToItself(model, plan, form, cancellationToken);

    /// <summary>
    /// The delegate of a lambda that uses only `this` is equal to another made by the same code, which unsubscribing an event relies on.
    /// In the extracted lambda it would capture the `@this` parameter, and each call has its own.
    /// </summary>
    static RefusalReason? FindComparableDelegate(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        if (!form.PassesThisAsParameter)
        {
            return null;
        }

        var lambda = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken)
            .OfType<IInstanceReferenceOperation>()
            .Where(reference => reference.ReferenceKind == InstanceReferenceKind.ContainingTypeInstance)
            .Select(FindFunctionWithIdentity)
            .FirstOrDefault(function => function is not null);
        return lambda is null
            ? null
            : Refuse(RefusalCodes.CapturedVariable, $"`{ShortText.CutKeepingLineBreaks(lambda.Syntax)}` captures `this`, and delegates made from it would no longer be equal to each other.", lambda.Syntax, null);
    }

    static IOperation? FindFunctionWithIdentity(IInstanceReferenceOperation reference)
    {
        for (IOperation? operation = reference; operation is not null; operation = operation.Parent)
        {
            var isFunction = operation is ILocalFunctionOperation || (operation is IAnonymousFunctionOperation && !(operation.Parent is IDelegateCreationOperation creation && DelegateIdentity.IsPassedToEnumerable(creation)));
            if (isFunction)
            {
                return operation;
            }
        }

        return null;
    }

    /// <summary>The last check, so that everything with a more specific reason is refused with that one.</summary>
    static RefusalReason? FindUnmovableOperation(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var meaningless = plan.Selection.TopLevelNodes.FirstOrDefault(node => model.GetOperation(node, cancellationToken) is null);
        var unmovable = meaningless ?? MovableOperations.FindUnmovable(ExtractionPlanner.Operations(model, plan.Selection, cancellationToken))?.Syntax;
        return unmovable is null
            ? null
            : Refuse(RefusalCodes.UnsupportedConstruct, $"`{ShortText.CutKeepingLineBreaks(unmovable)}` may mean something else in a {form.Noun}.", unmovable, null);
    }

    static RefusalReason? FindSyntaxProblem(SelectedCode selection, ExtractionForm form)
    {
        var nodes = selection.TopLevelNodes.SelectMany(node => node.DescendantNodesAndSelf()).ToList();
        var directive = selection.TopLevelNodes
            .SelectMany(node => node.DescendantTrivia())
            .FirstOrDefault(trivia => (trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia)) && selection.Span.Contains(trivia.Span));
        if (directive != default)
        {
            return Refuse(RefusalCodes.PreprocessorRegion, "The selection contains a preprocessor directive.", directive.SyntaxTree!, directive.Span);
        }

        if (FindConditionalCompilationAround(selection.TopLevelNodes.First()) is { } conditional)
        {
            return Refuse(RefusalCodes.PreprocessorRegion, $"The method around the selection is partly compiled conditionally, so in another configuration it may use variables that the {form.Noun} would not return.", conditional, "Extract the selection into a method without `#if` first.");
        }

        if (form.PassesThisAsParameter && nodes.OfType<BaseExpressionSyntax>().FirstOrDefault() is { } baseAccess)
        {
            return Refuse(RefusalCodes.BaseAccess, "The selection uses `base`, which a static lambda can't.", baseAccess, "Shrink the selection to exclude the `base` access.");
        }

        if (nodes.FirstOrDefault(IsUnsafeOrRefOnly) is { } unsafeNode)
        {
            return Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"The selection uses `{ShortText.CutKeepingLineBreaks(unsafeNode)}`, which can't move into a {form.Noun} safely.", unsafeNode, null);
        }

        var outsideNestedFunctions = selection.TopLevelNodes.SelectMany(node => node.DescendantNodesAndSelf(descendIntoChildren: child => !IsFunction(child) || child == node)).ToList();
        var jump = outsideNestedFunctions.FirstOrDefault(node => node is YieldStatementSyntax or LabeledStatementSyntax || node.IsKind(SyntaxKind.GotoStatement));
        if (jump is not null)
        {
            return Refuse(RefusalCodes.NonLocalControlFlow, $"The selection contains `{ShortText.CutKeepingLineBreaks(jump)}`, which can't move into a {form.Noun}.", jump, null);
        }

        return null;
    }

    /// <summary>The code around the selection decides which variables the extracted function returns, so all of that code must be visible.</summary>
    static SyntaxNode? FindConditionalCompilationAround(SyntaxNode node)
        => OutermostFunctionAround(node).DescendantTrivia(descendIntoTrivia: true)
            .Select(trivia => trivia.GetStructure())
            .FirstOrDefault(structure => structure is BranchingDirectiveTriviaSyntax);

    /// <summary>The member that holds <paramref name="node"/>, or the whole file for top-level statements.</summary>
    static SyntaxNode OutermostFunctionAround(SyntaxNode node)
        => node.Ancestors().FirstOrDefault(ancestor => ancestor is MemberDeclarationSyntax and not GlobalStatementSyntax) ?? node.SyntaxTree.GetRoot();

    static RefusalReason? FindContextProblem(SemanticModel model, SelectedCode selection, ExtractionForm form, CancellationToken cancellationToken)
    {
        var first = selection.TopLevelNodes.First();
        foreach (var ancestor in first.Ancestors())
        {
            var isQueryClause = ancestor is QueryExpressionSyntax;
            var isExpressionTreeLambda = ancestor is AnonymousFunctionExpressionSyntax lambda && ExpressionTrees.IsExpressionTree(model.GetTypeInfo(lambda, cancellationToken).ConvertedType);
            if (isQueryClause || isExpressionTreeLambda)
            {
                return Refuse(
                    RefusalCodes.ExpressionTreeOrQuery,
                    $"The selection is inside a query expression or an expression tree, where a {form.Noun} call would change what the query or tree contains.",
                    ancestor,
                    "Select the whole query or expression tree lambda instead.");
            }

            if (!CanHoldCall(ancestor))
            {
                return Refuse(RefusalCodes.UnsupportedConstruct, $"The selection is part of `{ShortText.CutKeepingLineBreaks(ancestor)}`, which may not allow a {form.Noun} call, or treat it differently.", ancestor, null);
            }
        }

        return null;
    }

    /// <summary>The code in which a call runs exactly when and as often as any other expression or statement in its place.</summary>
    static bool CanHoldCall(SyntaxNode node) => node switch
    {
        StatementSyntax or ExpressionSyntax or MemberDeclarationSyntax or CompilationUnitSyntax => true,
        AccessorDeclarationSyntax or AccessorListSyntax or ArrowExpressionClauseSyntax or ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax or BaseListSyntax => true,
        EqualsValueClauseSyntax clause => clause.Parent is VariableDeclaratorSyntax or PropertyDeclarationSyntax,
        VariableDeclaratorSyntax or VariableDeclarationSyntax or ElseClauseSyntax or CatchClauseSyntax or CatchFilterClauseSyntax or FinallyClauseSyntax => true,
        SwitchSectionSyntax or CasePatternSwitchLabelSyntax or SwitchExpressionArmSyntax or WhenClauseSyntax => true,
        ArgumentSyntax or BaseArgumentListSyntax or InterpolationSyntax or ExpressionElementSyntax or SpreadElementSyntax or AnonymousObjectMemberDeclaratorSyntax => true,
        _ => false,
    };

    static RefusalReason? FindControlFlowProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form)
    {
        var selection = plan.Selection;
        if (selection.IsExpression)
        {
            return null;
        }

        var controlFlow = model.AnalyzeControlFlow(selection.Statements[0], selection.Statements[^1]);
        if (controlFlow is null || !controlFlow.Succeeded)
        {
            return Refuse(RefusalCodes.InvalidSelection, "Roslyn could not analyze the control flow of the selection.", selection.Statements[0], null);
        }

        if (plan.ReturnOfFunction is null && controlFlow.ExitPoints.FirstOrDefault() is { } exit)
        {
            return Refuse(
                RefusalCodes.NonLocalControlFlow,
                $"`{ShortText.CutKeepingLineBreaks(exit)}` leaves the selection, which it could not do from inside a {form.Noun}.",
                exit,
                exit is ReturnStatementSyntax
                    ? "Extend the selection so that every path through it returns, or shrink it to exclude the `return`."
                    : "Shrink the selection to exclude it, or restructure the code so control leaves only at the end.");
        }

        if (controlFlow.EntryPoints.FirstOrDefault() is { } entry)
        {
            return Refuse(RefusalCodes.NonLocalControlFlow, "A jump from outside enters the selection.", entry, null);
        }

        return null;
    }

    /// <summary>The new function returns what the function around the selection returned, so it must be able to return that type, and the call must return it unchanged.</summary>
    static RefusalReason? FindReturnProblem(ExtractionPlan plan, ExtractionForm form)
    {
        if (plan.ReturnOfFunction is not { } returnOfFunction)
        {
            return null;
        }

        var at = plan.Selection.Statements[0];
        if (returnOfFunction.Function.ReturnsByRef || returnOfFunction.Function.ReturnsByRefReadonly)
        {
            return Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"The selection returns a reference, and a {form.Noun} would return a copy of its value instead.", at, null);
        }

        if (returnOfFunction.NeedsReturnAfterCall && at.Parent is not (BlockSyntax or SwitchSectionSyntax))
        {
            return Refuse(RefusalCodes.NonLocalControlFlow, "The call would need a `return;` after it, for which the statement has no braces around it.", at, "Put braces around the statement.");
        }

        if (returnOfFunction.HasUnknownAsyncReturnType)
        {
            return Refuse(
                RefusalCodes.UnsupportedConstruct,
                $"The selection returns from an async function whose return type `{returnOfFunction.Function.ReturnType.ToDisplayString()}` is not `Task` or `ValueTask`, so the type of the value it returns is not known.",
                at,
                null);
        }

        if (returnOfFunction.ValueType is not { } valueType || UnnameableTypePart(valueType) is not { } unnameable)
        {
            return null;
        }

        return Refuse(CodeForUnnameable(unnameable), $"The selection returns a value of type `{valueType.ToDisplayString()}`, which a {form.Noun} can't return.", at, null);
    }

    static string CodeForUnnameable(ITypeSymbol unnameable) => IsRefOrPointer(unnameable) ? RefusalCodes.RefOrPointerAcrossBoundary : RefusalCodes.TypeNotNameable;

    /// <summary>An async function that is awaited goes on as the selection did, but it catches the exceptions of its code, and puts back the ambient values that its code changes, when it returns.</summary>
    static RefusalReason? FindAwaitProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        if (plan.Awaits is not { } awaits)
        {
            return null;
        }

        if (awaits.Problem is not null)
        {
            return awaits.Problem;
        }

        var function = plan.Selection.TopLevelNodes.First().Ancestors().FirstOrDefault(IsFunction);
        var symbol = function is AnonymousFunctionExpressionSyntax ? model.GetSymbolInfo(function, cancellationToken).Symbol : function is null ? null : model.GetDeclaredSymbol(function, cancellationToken);
        if (symbol is not IMethodSymbol { IsAsync: true } method || !(method.ReturnsVoid || method.IsIterator || AwaitsInSelection.IsKnownTask(model.Compilation, method.ReturnType)) || method.GetAttributes().Any(attribute => attribute.AttributeClass?.Name == "AsyncMethodBuilderAttribute"))
        {
            return Refuse(RefusalCodes.ContainsAwait, $"The selection contains `await`, and is not in an async function that returns `void`, `Task` or `ValueTask`, so a {form.Noun} might run differently.", awaits.First, null);
        }

        var filter = plan.Selection.TopLevelNodes.First().Ancestors().TakeWhile(node => node != function).OfType<TryStatementSyntax>()
            .Where(statement => statement.Block.Span.Contains(plan.Selection.Span))
            .SelectMany(statement => statement.Catches)
            .FirstOrDefault(clause => clause.Filter is not null);
        return filter is null
            ? null
            : Refuse(RefusalCodes.ContainsAwait, $"An exception in the selection runs the filter `{ShortText.CutKeepingLineBreaks(filter.Filter!)}` before the `finally` clauses inside it, and an async {form.Noun} would run them first.", awaits.First, null);
    }

    static RefusalReason? FindThisProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form)
    {
        if (!form.PassesThisAsParameter)
        {
            return null;
        }

        if (plan.UnrewritableThisUses is [var unrewritable, ..])
        {
            return Refuse(RefusalCodes.ThisNotRewritable, $"`{ShortText.CutKeepingLineBreaks(unrewritable)}` uses `this` in a way that can't be passed to a static lambda.", unrewritable, null);
        }

        if (plan.InstanceType is { IsReferenceType: false })
        {
            return Refuse(
                RefusalCodes.StructThis,
                "The selection uses `this` in a struct; passing it to a lambda would copy it.",
                plan.Selection.TopLevelNodes.First(),
                null);
        }

        var hiding = plan.ThisRewrites
            .SelectMany(rewrite => model.LookupSymbols(rewrite.Start, name: "this"))
            .FirstOrDefault(symbol => symbol is ILocalSymbol or IParameterSymbol or IRangeVariableSymbol);
        if (hiding is not null)
        {
            return Refuse(
                RefusalCodes.ThisNotRewritable,
                "`this` would become the lambda's parameter `@this`, but the selection uses it where another variable has that name.",
                plan.Selection.TopLevelNodes.First(),
                "Rename the variable `@this` first.");
        }

        return null;
    }

    static RefusalReason? FindExpressionProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        if (plan.Selection.Expression is not { } expression)
        {
            return null;
        }

        if (IsNotAValue(model, expression, cancellationToken))
        {
            return Refuse(RefusalCodes.InvalidSelection, $"`{ShortText.CutKeepingLineBreaks(expression)}` is not a value that a {form.Noun} could return.", expression, null);
        }

        var operation = model.GetOperation(expression, cancellationToken);
        if (IsVariable(operation) || IsWrittenTo(expression))
        {
            return Refuse(
                RefusalCodes.SelectionIsVariable,
                $"`{ShortText.CutKeepingLineBreaks(expression)}` denotes a variable; a {form.Noun} would return a copy of its value instead.",
                expression,
                "Select a larger expression.");
        }

        if (ImplicitIndexers.IsRangeInImplicitIndexer(model, expression, cancellationToken))
        {
            return Refuse(
                RefusalCodes.TargetTypedExpression,
                $"The compiler turns `{ShortText.CutKeepingLineBreaks(expression)}` into arguments for `Slice`; as a value that a {form.Noun} returns, it would also have to read the length.",
                expression,
                "Select a larger expression.");
        }

        if (model.GetConstantValue(expression, cancellationToken).HasValue)
        {
            return Refuse(
                RefusalCodes.TargetTypedExpression,
                $"`{ShortText.CutKeepingLineBreaks(expression)}` is a constant, which converts and combines in ways that the value a {form.Noun} returns doesn't.",
                expression,
                "Select a larger expression.");
        }

        if (plan.VariablesFromOutside.FirstOrDefault(plan.DataFlow.WrittenInside.Contains) is { } written)
        {
            return Refuse(
                RefusalCodes.ExpressionWritesVariable,
                $"The expression assigns `{written.Name}`, which the {form.Noun} would only change in its own copy.",
                expression,
                "Select whole statements instead, so the new value can be returned.");
        }

        if (plan.VariablesDeclaredInSelectionAndReturned.FirstOrDefault() is { } escaping)
        {
            return Refuse(RefusalCodes.DeclarationEscapes, $"The expression declares `{escaping.Name}`, which is used after it.", expression, null);
        }

        var typeInfo = model.GetTypeInfo(expression, cancellationToken);
        var isFunction = operation is IAnonymousFunctionOperation or IDelegateCreationOperation or IMethodReferenceOperation;
        if (typeInfo.Type is null || typeInfo.Type.SpecialType == SpecialType.System_Void || isFunction || !KeepsConversion(model, expression, typeInfo, cancellationToken))
        {
            return Refuse(
                RefusalCodes.TargetTypedExpression,
                $"The meaning of `{ShortText.CutKeepingLineBreaks(expression)}` depends on where it is used, so returning it from a {form.Noun} could change it.",
                expression,
                "Select a larger expression.");
        }

        if (expression.Parent is ArgumentSyntax { NameColon: null, Parent: TupleExpressionSyntax } or AnonymousObjectMemberDeclaratorSyntax { NameEquals: null }
            && SyntaxFacts.TryGetInferredMemberName(expression) is { } inferredName)
        {
            return Refuse(
                RefusalCodes.NameSpelledByCode,
                $"The tuple or anonymous object around `{ShortText.CutKeepingLineBreaks(expression)}` gets the member name `{inferredName}` from it, and would get another one, or none, from a call of a {form.Noun}.",
                expression,
                "Write the member's name, or select the whole tuple or object.");
        }

        if (UnnameableTypePart(typeInfo.Type) is { } unnameable)
        {
            return Refuse(RefusalCodes.TypeNotNameable, $"The expression's type `{unnameable.ToDisplayString()}` can't be written as the type a {form.Noun} returns.", expression, null);
        }

        return null;
    }

    static RefusalReason? FindStatementProblem(ExtractionPlan plan, ExtractionForm form)
    {
        var selection = plan.Selection;
        if (selection.IsExpression)
        {
            return null;
        }

        // A selection that ends its block or the function around it leaves nothing that runs between its end and the end of the block.
        var usingDeclaration = selection.Statements.OfType<LocalDeclarationStatementSyntax>().FirstOrDefault(declaration => declaration.UsingKeyword != default);
        if (usingDeclaration is not null && plan.ReturnOfFunction is null && !EndsBlock(selection.Statements[^1]))
        {
            return Refuse(
                RefusalCodes.DisposalWouldMove,
                $"A `using` declaration in the selection would be disposed at the end of the {form.Noun} instead of the end of its block.",
                usingDeclaration,
                "Extend the selection to the end of the block, or use a `using` statement.");
        }

        if (plan.VariablesDeclaredInSelectionAndReturned.FirstOrDefault(variable => variable is ILocalSymbol { IsConst: true }) is { } constant)
        {
            return Refuse(RefusalCodes.DeclarationEscapes, $"The constant `{constant.Name}` is declared in the selection and used after it, and the {form.Noun} can't return a constant.", selection.Statements[0], null);
        }

        var assignedOnExit = plan.DataFlow.DefinitelyAssignedOnExit.ToHashSet(SymbolEqualityComparer.Default);
        if (plan.VariablesDeclaredInSelectionAndReturned.FirstOrDefault(variable => !assignedOnExit.Contains(variable)) is { } unassigned)
        {
            return Refuse(
                RefusalCodes.DeclarationEscapes,
                $"`{unassigned.Name}` is declared in the selection and used after it, but is not definitely assigned at its end, so the {form.Noun} can't return it.",
                selection.Statements[0],
                null);
        }

        var usedOutside = plan.DataFlow.ReadOutside.ToHashSet(SymbolEqualityComparer.Default);
        var writesOutside = plan.VariablesFromOutside.Where(variable => plan.DataFlow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default) && usedOutside.Contains(variable)).ToList();
        var enclosingTry = selection.Statements[0].Ancestors().TakeWhile(node => !IsFunction(node)).OfType<TryStatementSyntax>().FirstOrDefault();
        if (writesOutside.Count > 0 && enclosingTry is not null)
        {
            return Refuse(
                RefusalCodes.WritesLostOnException,
                $"The selection assigns `{writesOutside[0].Name}`, which is read elsewhere. Inside a `try`, an exception thrown after that assignment would lose it, because the {form.Noun} returns new values only when it completes.",
                selection.Statements[0],
                null);
        }

        return null;
    }

    static bool EndsBlock(StatementSyntax statement) => statement.Parent is BlockSyntax block && block.Statements[^1] == statement;

    /// <summary>A block can use its local functions before it declares them, and without the declaration a name may find a method instead.</summary>
    static RefusalReason? FindLocalFunctionUsedOutside(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var declared = plan.Selection.Statements.OfType<LocalFunctionStatementSyntax>().Select(function => model.GetDeclaredSymbol(function, cancellationToken)).OfType<ISymbol>().ToHashSet(SymbolEqualityComparer.Default);
        if (declared.Count == 0)
        {
            return null;
        }

        var used = plan.Selection.Statements[0].Parent!.DescendantNodes()
            .OfType<SimpleNameSyntax>()
            .Where(name => !plan.Selection.Span.Contains(name.Span))
            .FirstOrDefault(name => model.GetSymbolInfo(name, cancellationToken).Symbol is { } symbol && declared.Contains(symbol.OriginalDefinition));
        return used is null
            ? null
            : Refuse(RefusalCodes.DeclarationEscapes, $"The local function `{used.Identifier.ValueText}` is declared in the selection and used outside it, where the {form.Noun}'s own would not be found.", used, null);
    }

    /// <summary>A nested type is written without the type that holds it where that is in scope, which is another type when the two have different type arguments, such as `Outer&lt;string&gt;.Inner` in `Outer&lt;int&gt;`.</summary>
    static RefusalReason? FindTypeWrittenAsAnother(SemanticModel model, ExtractionPlan plan, ExtractionForm form)
    {
        var position = plan.Selection.Span.Start;
        var types = plan.VariablesFromOutside.Concat(plan.VariablesReturned).Select(ExtractionPlan.TypeOf)
            .Append(plan.Selection.IsExpression ? plan.ExpressionType : null)
            .Append(plan.ReturnOfFunction?.ValueType)
            .OfType<ITypeSymbol>();
        var misnamed = types.FirstOrDefault(type => IsInConstructedType(type)
            && !SymbolEqualityComparer.Default.Equals(type, model.GetSpeculativeTypeInfo(position, SyntaxFactory.ParseTypeName(type.ToMinimalDisplayString(model, position, ExtractedCodeText.TypeFormat)), SpeculativeBindingOption.BindAsTypeOrNamespace).Type));
        return misnamed is null
            ? null
            : Refuse(RefusalCodes.TypeNotNameable, $"The {form.Noun} would have to name `{misnamed.ToDisplayString()}`, which is written like another type here.", plan.Selection.TopLevelNodes.First(), null);
    }

    static bool IsInConstructedType(ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol array => IsInConstructedType(array.ElementType),
        INamedTypeSymbol named => named.ContainingType is { IsGenericType: true } || named.TypeArguments.Any(IsInConstructedType),
        _ => false,
    };

    static RefusalReason? FindVariableProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var at = plan.Selection.TopLevelNodes.First();
        var captured = plan.DataFlow.CapturedInside.Concat(plan.DataFlow.CapturedOutside).ToHashSet(SymbolEqualityComparer.Default);
        var addressTaken = new LastingReferences(model, cancellationToken).FindVariables(OutermostFunctionAround(at));
        if (FindVariableWithSkippedInitialization(model, plan, cancellationToken) is { } unassigned)
        {
            return Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"`{unassigned.Name}` gets no value from `SkipInit`, so it keeps what was in its place before, and in the {form.Noun} it would have another place.", at, null);
        }

        foreach (var variable in plan.VariablesFromOutside.Concat(plan.VariablesReturned))
        {
            if (variable is not (ILocalSymbol or IParameterSymbol))
            {
                return Refuse(RefusalCodes.ExpressionTreeOrQuery, $"`{variable.Name}` is not a local or parameter, so it can't be passed to a {form.Noun}.", at, null);
            }

            if (variable is ILocalSymbol { RefKind: not RefKind.None } or IParameterSymbol { RefKind: not RefKind.None } or ILocalSymbol { IsFixed: true })
            {
                return Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"`{variable.Name}` is a reference to another variable; a {form.Noun} would copy its value instead.", at, null);
            }

            var isCopyOfCapturedVariableTheSame = NeverChangesAndIsCapturedUnnoticedInside(model, plan, variable, cancellationToken) || IsDeclaredForCodeAfterTheSelection(plan, variable);
            if (IsPrimaryConstructorParameter(variable))
            {
                return Refuse(RefusalCodes.CapturedVariable, $"`{variable.Name}` is a parameter of a primary constructor, which the whole type can use and change, and the {form.Noun} would get a copy of it.", at, null);
            }

            if (captured.Contains(variable) && !isCopyOfCapturedVariableTheSame)
            {
                var consequence = plan.DataFlow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default)
                    ? "which would not see the changes that the extracted code makes to its own copy"
                    : $"which can change it, and the {form.Noun} would get a copy of it";
                return Refuse(RefusalCodes.CapturedVariable, $"`{variable.Name}` is captured by a lambda or local function, {consequence}.", at, null);
            }

            if (addressTaken.Contains(variable))
            {
                return RefuseCopyOfReferenced(variable, at, form);
            }

            if (UnnameableTypePart(ExtractionPlan.TypeOf(variable)) is { } unnameable)
            {
                return Refuse(CodeForUnnameable(unnameable), $"`{variable.Name}` has type `{unnameable.ToDisplayString()}`, which can't be passed to a {form.Noun}.", at, null);
            }
        }

        if (FindDeclaredInsideWhoseAddressMayBeKept(model, plan, addressTaken, cancellationToken) is { } kept)
        {
            return RefuseDeclarationOfReferenced(kept, at, form);
        }

        if (FindPossibleStructMutation(model, plan, cancellationToken) is { } mutation)
        {
            return Refuse(
                RefusalCodes.StructMutationPossible,
                $"`{ShortText.CutKeepingLineBreaks(mutation)}` may change a struct that the {form.Noun} would only have a copy of.",
                mutation,
                null);
        }

        var parameterCount = plan.VariablesPassedIn.Count + (form.PassesThisAsParameter && plan.InstanceType is not null ? 1 : 0);
        if (form.MaxParameters is { } maxParameters && parameterCount > maxParameters)
        {
            return Refuse(RefusalCodes.TooManyVariables, $"The {form.Noun} would need {parameterCount} parameters; `Func` and `Action` allow at most {maxParameters}.", at, "Select less code.");
        }

        return null;
    }

    /// <summary>
    /// A struct can keep a pointer to itself in code that the selection does not show: its constructor, or a member of the unknown struct that a type parameter stands for.
    /// After the other checks, whose reasons are more specific.
    /// </summary>
    static RefusalReason? FindStructThatMayReferToItself(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var at = plan.Selection.TopLevelNodes.First();
        var references = new LastingReferences(model, cancellationToken);
        if (plan.Selection.Expression is { } expression && references.IsNewStructThatMayBeReferenced(expression))
        {
            return Refuse(
                RefusalCodes.RefOrPointerAcrossBoundary,
                $"`{ShortText.CutKeepingLineBreaks(expression)}` may make a struct whose constructor or setters keep a pointer to it, and the {form.Noun} would return a copy.",
                expression,
                null);
        }

        var referenced = references.FindVariablesThatMayReferToThemselves(OutermostFunctionAround(at));
        if (plan.VariablesFromOutside.Concat(plan.VariablesReturned).FirstOrDefault(referenced.Contains) is { } variable)
        {
            return RefuseCopyOfReferenced(variable, at, form);
        }

        // Refusing these too would refuse nearly every call of a member of a type parameter.
        referenced.RemoveWhere(declared => StructTypes.IsOrHoldsTypeParameter(ExtractionPlan.TypeOf(declared)) && EndsWithSelection(plan, declared, cancellationToken));
        return FindDeclaredInsideWhoseAddressMayBeKept(model, plan, referenced, cancellationToken) is { } kept ? RefuseDeclarationOfReferenced(kept, at, form) : null;
    }

    /// <summary>True if the scope of a variable that the selection declares ends where the selection does, or before, so that no reference to it can be used after the selection.</summary>
    static bool EndsWithSelection(ExtractionPlan plan, ISymbol variable, CancellationToken cancellationToken)
    {
        if (plan.Selection.IsExpression || variable.DeclaringSyntaxReferences is not [var reference])
        {
            return false;
        }

        var statement = reference.GetSyntax(cancellationToken).AncestorsAndSelf().OfType<StatementSyntax>().FirstOrDefault();
        return !plan.Selection.Statements.Contains(statement) || statement is CommonForEachStatementSyntax || EndsBlock(plan.Selection.Statements[^1]);
    }

    static RefusalReason RefuseCopyOfReferenced(ISymbol variable, SyntaxNode at, ExtractionForm form)
        => Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"`{variable.Name}` may be used through a pointer or a reference to it, which would not see the {form.Noun}'s copy.", at, null);

    static RefusalReason RefuseDeclarationOfReferenced(ISymbol variable, SyntaxNode at, ExtractionForm form)
        => Refuse(RefusalCodes.RefOrPointerAcrossBoundary, $"`{variable.Name}` is declared in the selection, and its address may be kept, but in the {form.Noun} it would stop existing when the {form.Noun} returns.", at, null);

    /// <summary>`Unsafe.SkipInit(out x)` makes the compiler take a variable for assigned that has only what its storage happens to hold.</summary>
    static ISymbol? FindVariableWithSkippedInitialization(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        var used = plan.VariablesFromOutside.Concat(plan.DataFlow.VariablesDeclared).ToHashSet(SymbolEqualityComparer.Default);
        return OutermostFunctionAround(plan.Selection.TopLevelNodes.First()).DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(call => model.GetSymbolInfo(call, cancellationToken).Symbol is IMethodSymbol { Name: "SkipInit", ContainingType.Name: "Unsafe" })
            .SelectMany(call => call.ArgumentList.DescendantNodes())
            .Select(node => node is SingleVariableDesignationSyntax ? model.GetDeclaredSymbol(node, cancellationToken) : model.GetSymbolInfo(node, cancellationToken).Symbol)
            .FirstOrDefault(variable => variable is not null && used.Contains(variable));
    }

    /// <summary>
    /// A local of the function around the selection lives in that function's frame until the function returns, so a pointer or reference to it can be used after the selection.
    /// Declared in the selection, it would live only as long as the call of the extracted function.
    /// Locals of lambdas and local functions inside the selection move with them, so their lifetime doesn't change.
    /// </summary>
    static ISymbol? FindDeclaredInsideWhoseAddressMayBeKept(SemanticModel model, ExtractionPlan plan, HashSet<ISymbol> addressTaken, CancellationToken cancellationToken)
    {
        var function = model.GetEnclosingSymbol(plan.Selection.Span.Start, cancellationToken);
        return plan.DataFlow.VariablesDeclared.FirstOrDefault(variable => addressTaken.Contains(variable) && SymbolEqualityComparer.Default.Equals(variable.ContainingSymbol, function));
    }

    /// <summary>
    /// A variable is made when its scope is entered, and a `goto` back to a label in that scope runs the selection again without entering it,
    /// so lambdas made by both runs capture one variable, and each run's assignment changes what the earlier lambda sees.
    /// In the function, each run would declare a variable of its own.
    /// A label before the selection in the block that holds it, or another section of its `switch`, is where such a `goto` would go.
    /// </summary>
    static RefusalReason? FindCaptureSharedByRunsAfterGoto(ExtractionPlan plan, ExtractionForm form)
    {
        var declaredInside = plan.DataFlow.VariablesDeclared.ToHashSet(SymbolEqualityComparer.Default);
        if (plan.DataFlow.CapturedInside.FirstOrDefault(declaredInside.Contains) is not { } captured)
        {
            return null;
        }

        var first = plan.Selection.TopLevelNodes.First();
        var blockAroundSelection = BlockOrSwitchAround(first);
        var function = OutermostFunctionAround(first);
        var labelsBefore = function.DescendantNodes()
            .OfType<LabeledStatementSyntax>()
            .Where(label => label.SpanStart < plan.Selection.Span.Start && BlockOrSwitchAround(label) == blockAroundSelection)
            .Select(label => label.Identifier.ValueText)
            .ToHashSet();
        var jumpBack = function.DescendantNodes()
            .OfType<GotoStatementSyntax>()
            .FirstOrDefault(jump => IsGotoToLabel(jump, labelsBefore) || (IsGotoCaseOrDefault(jump) && blockAroundSelection is SwitchStatementSyntax));
        return jumpBack is null
            ? null
            : Refuse(
                RefusalCodes.CapturedVariable,
                $"`{ShortText.CutKeepingLineBreaks(jumpBack)}` can run the selection again without entering the scope of `{captured.Name}` again, so the lambdas or local functions that capture it would share it; in the {form.Noun} each run would have its own.",
                first,
                null);
    }

    static bool IsGotoToLabel(GotoStatementSyntax jump, HashSet<string> labels)
        => jump.IsKind(SyntaxKind.GotoStatement) && jump.Expression is IdentifierNameSyntax name && labels.Contains(name.Identifier.ValueText);

    static bool IsGotoCaseOrDefault(GotoStatementSyntax jump) => jump.IsKind(SyntaxKind.GotoCaseStatement) || jump.IsKind(SyntaxKind.GotoDefaultStatement);

    /// <summary>The block whose labels a `goto` in it can reach, which for a `switch` section is the whole `switch`.</summary>
    static SyntaxNode? BlockOrSwitchAround(SyntaxNode node)
        => node.Ancestors().FirstOrDefault(ancestor => ancestor is BlockSyntax or SwitchSectionSyntax) switch
        {
            SwitchSectionSyntax section => section.Parent,
            var block => block,
        };

    /// <summary>
    /// A variable that is only read, and assigned only where it is declared, before the selection, has the same value in the function's copy as everywhere else while the copy exists,
    /// so code that captures it can't see the difference.
    /// Without `goto`, a declaration runs once for each time its block or `switch` is entered, and each time is a new variable.
    /// A lambda in the selection would capture the copy, in an object of its own, so one may only do that where nothing can notice.
    /// </summary>
    static bool NeverChangesAndIsCapturedUnnoticedInside(SemanticModel model, ExtractionPlan plan, ISymbol variable, CancellationToken cancellationToken)
    {
        var isOnlyPassedIn = plan.VariablesPassedIn.Contains(variable, SymbolEqualityComparer.Default)
            && !plan.VariablesReturned.Contains(variable, SymbolEqualityComparer.Default)
            && !plan.DataFlow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default);
        var isAssignedOnlyWhereDeclared = IsAssignedOnlyWhereDeclared(variable, cancellationToken);
        if (!isOnlyPassedIn || !isAssignedOnlyWhereDeclared)
        {
            return false;
        }

        var function = OutermostFunctionAround(plan.Selection.TopLevelNodes.First());
        if (function.DescendantNodes().Any(node => node is GotoStatementSyntax))
        {
            return false;
        }

        var uses = function.DescendantNodes()
            .OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == variable.Name && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
            .Select(name => model.GetOperation(name, cancellationToken));
        if (uses.Any(use => use is not (ILocalReferenceOperation or IParameterReferenceOperation) || StructCopies.MayWrite(use)))
        {
            return false;
        }

        var functions = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken).Where(operation => operation is IAnonymousFunctionOperation or ILocalFunctionOperation).ToList();
        var capturing = functions.Where(function => function.Descendants().Any(use => VariableUses.ReferencedVariable(use) is { } used && SymbolEqualityComparer.Default.Equals(used, variable))).ToList();
        return capturing.TrueForAll(function => function.Parent is IDelegateCreationOperation creation && DelegateIdentity.IsPassedToEnumerable(creation))
            || (functions is [{ Parent: IDelegateCreationOperation }] && IsOnlyCaptureOfItsScope(plan, variable, cancellationToken));
    }

    static bool IsAssignedOnlyWhereDeclared(ISymbol variable, CancellationToken cancellationToken) => variable switch
    {
        IParameterSymbol { RefKind: RefKind.None } => true,
        ILocalSymbol { RefKind: RefKind.None, IsConst: false, IsFixed: false } local
            => local.DeclaringSyntaxReferences is [var reference] && reference.GetSyntax(cancellationToken) is VariableDeclaratorSyntax { Initializer: not null, Parent.Parent: LocalDeclarationStatementSyntax } or ForEachStatementSyntax,
        _ => false,
    };

    /// <summary>
    /// The delegate of the only lambda in the selection is the same to the program when it captures the function's copy:
    /// Delegates are equal when one lambda made them with one object that holds its captured variables, and that object can be compared as their <c>Target</c>.
    /// Before, each run of the selection made a delegate with an object of its own, because it runs at most once for each time the scope of the variable is entered, and no code outside it captures a variable.
    /// In the function each call makes a new object too.
    /// </summary>
    static bool IsOnlyCaptureOfItsScope(ExtractionPlan plan, ISymbol variable, CancellationToken cancellationToken)
    {
        // An accessor has parameters that it does not declare, such as `value`.
        var isDeclaredHere = variable.DeclaringSyntaxReferences.Length == 1;
        if (!isDeclaredHere || plan.DataFlow.CapturedOutside.Any(captured => captured is not IParameterSymbol { IsThis: true }))
        {
            return false;
        }

        var declaration = variable.DeclaringSyntaxReferences.Single().GetSyntax(cancellationToken);
        var scope = declaration switch
        {
            ForEachStatementSyntax => declaration,
            ParameterSyntax => declaration.Ancestors().First(IsFunction),
            _ => declaration.Ancestors().First(ancestor => ancestor is BlockSyntax or SwitchStatementSyntax or CompilationUnitSyntax),
        };
        return !plan.Selection.TopLevelNodes.First().Ancestors()
            .TakeWhile(ancestor => ancestor != scope)
            .Any(ancestor => IsFunction(ancestor) || ancestor is CommonForEachStatementSyntax or ForStatementSyntax or WhileStatementSyntax or DoStatementSyntax);
    }

    /// <summary>
    /// A variable that the selection declares and code after it uses is declared there again, with the value that the function returns, in the same scope.
    /// Only code after the selection can capture it, because a function can't use a variable before its declaration, and nothing in the selection does,
    /// so nobody sees the variable that the function has until it returns.
    /// Without `goto`, the selection runs once for each time the scope is entered, so no earlier lambda captured the variable either.
    /// </summary>
    static bool IsDeclaredForCodeAfterTheSelection(ExtractionPlan plan, ISymbol variable)
        => plan.VariablesDeclaredInSelectionAndReturned.Contains(variable)
            && !plan.DataFlow.CapturedInside.Contains(variable, SymbolEqualityComparer.Default)
            && !OutermostFunctionAround(plan.Selection.TopLevelNodes.First()).DescendantNodes().Any(node => node is GotoStatementSyntax);

    /// <summary>
    /// A call of a <c>[Conditional]</c> method is compiled only where its symbol is defined, which can differ between configurations,
    /// and where it is left out, data-flow analysis sees nothing that its arguments do.
    /// So in another configuration, its arguments could change a variable that the function changes only in its copy,
    /// or read one that the selection assigns and the function does not return.
    /// </summary>
    static RefusalReason? FindConditionalCallProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var selection = plan.Selection;
        var crossing = plan.VariablesFromOutside.Concat(plan.VariablesReturned).ToHashSet(SymbolEqualityComparer.Default);
        foreach (var call in ExtractionPlanner.Operations(model, selection, cancellationToken).OfType<IInvocationOperation>().Where(call => ConditionalMethods.IsConditional(call.TargetMethod)))
        {
            var written = ArgumentOperations(call).FirstOrDefault(operation => VariableUses.ReferencedVariable(operation) is { } variable && crossing.Contains(variable) && StructCopies.MayWrite(operation));
            if (written is not null)
            {
                return Refuse(
                    RefusalCodes.ConditionalCall,
                    $"`{ShortText.CutKeepingLineBreaks(call.Syntax)}` calls a `[Conditional]` method, which another configuration may compile where this one leaves it out, and it may change `{VariableUses.ReferencedVariable(written)!.Name}`, which the {form.Noun} would change only in its copy.",
                    call.Syntax,
                    null);
            }
        }

        var assigned = plan.DataFlow.WrittenInside.Concat(plan.DataFlow.VariablesDeclared).ToHashSet(SymbolEqualityComparer.Default);
        var callsOutside = OutermostFunctionAround(selection.TopLevelNodes.First()).DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(invocation => !selection.Span.Contains(invocation.Span))
            .Select(invocation => model.GetOperation(invocation, cancellationToken))
            .OfType<IInvocationOperation>()
            .Where(call => ConditionalMethods.IsConditional(call.TargetMethod));
        foreach (var call in callsOutside)
        {
            var read = ArgumentOperations(call).Select(VariableUses.ReferencedVariable).FirstOrDefault(variable => variable is not null && assigned.Contains(variable));
            if (read is not null)
            {
                return Refuse(
                    RefusalCodes.ConditionalCall,
                    $"`{ShortText.CutKeepingLineBreaks(call.Syntax)}` calls a `[Conditional]` method, which another configuration may compile where this one leaves it out, and it uses `{read.Name}`, which the selection assigns, so the {form.Noun} may have to return it.",
                    call.Syntax,
                    null);
            }
        }

        return null;
    }

    static IEnumerable<IOperation> ArgumentOperations(IInvocationOperation call)
        => call.Arguments.SelectMany(argument => argument.Value.DescendantsAndSelf());

    /// <summary>
    /// Finds a use of a variable from outside that could change it although Roslyn's data-flow analysis did not count a write to it, such as calling a member of a mutable struct.
    /// The extracted function would change only its copy, and not return it.
    /// The variable of a `using` is one too, although its writes are counted, because the `Dispose` that reads it is not.
    /// </summary>
    static SyntaxNode? FindPossibleStructMutation(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        var written = plan.DataFlow.WrittenInside.ToHashSet(SymbolEqualityComparer.Default);
        var fromOutsideAndNotReturned = plan.VariablesFromOutside.Where(variable => !written.Contains(variable) || variable is ILocalSymbol { IsUsing: true }).ToHashSet(SymbolEqualityComparer.Default);
        var canChangeReadonlyFields = IsInitializing(model.GetEnclosingSymbol(plan.Selection.Span.Start, cancellationToken));
        foreach (var operation in ExtractionPlanner.Operations(model, plan.Selection, cancellationToken))
        {
            var variable = operation switch
            {
                ILocalReferenceOperation local => (ISymbol)local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };
            var isCopied = (variable is not null && fromOutsideAndNotReturned.Contains(variable))
                || (canChangeReadonlyFields && operation is IFieldReferenceOperation { Field.IsReadOnly: true });
            if (isCopied && !StructCopies.OnlyReads(operation))
            {
                return operation.Syntax.Parent ?? operation.Syntax;
            }
        }

        return null;
    }

    /// <summary>Code that can change readonly fields. In a lambda inside it, and in any method it calls, they are readonly, so calling a member of one calls it on a copy.</summary>
    static bool IsInitializing(ISymbol? member)
        => member is IFieldSymbol or IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor } or IMethodSymbol { IsInitOnly: true };

    /// <summary>Members of the type can read and write a primary constructor parameter, like a field, so a copy could go stale.</summary>
    static bool IsPrimaryConstructorParameter(ISymbol variable)
        => variable is IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor } constructor }
            && constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax() is TypeDeclarationSyntax);

    static bool KeepsConversion(SemanticModel model, ExpressionSyntax expression, TypeInfo typeInfo, CancellationToken cancellationToken)
        => PlainConversions.IsPlainImplicit(model, expression, cancellationToken)
            || (model.GetConversion(expression, cancellationToken).IsIdentity && !PlainConversions.IsTupleLiteralConvertedToAnotherTupleType(expression, typeInfo));

    static bool IsNotAValue(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
    {
        var isNamePart = expression.Parent switch
        {
            MemberAccessExpressionSyntax access => access.Name == expression,
            QualifiedNameSyntax or AliasQualifiedNameSyntax or MemberBindingExpressionSyntax or NameColonSyntax or NameEqualsSyntax => true,
            _ => false,
        };
        var symbol = model.GetSymbolInfo(expression, cancellationToken).Symbol;
        return isNamePart || symbol is ITypeSymbol or INamespaceSymbol || expression is DeclarationExpressionSyntax or RefExpressionSyntax;
    }

    static bool IsVariable(IOperation? operation) => operation switch
    {
        IArrayElementReferenceOperation element => !IsNewArrayOfRange(element),
        ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation => true,
        IInstanceReferenceOperation or IEventReferenceOperation or IInlineArrayAccessOperation => true,
        IImplicitIndexerReferenceOperation indexing => ReturnsReference(indexing.IndexerSymbol),
        IPropertyReferenceOperation property => ReturnsReference(property.Property),
        IInvocationOperation invocation => ReturnsReference(invocation.TargetMethod),
        IConditionalOperation conditional => conditional.IsRef,
        IDeclarationExpressionOperation or IDiscardOperation => true,
        _ => false,
    };

    /// <summary>A range of an array is copied to a new array; any other index gives the element itself.</summary>
    static bool IsNewArrayOfRange(IArrayElementReferenceOperation element)
        => element.Indices is [{ Type: { } index }] && index.ToDisplayString() == "System.Range";

    /// <param name="member">What gives the value: a method such as <c>Substring</c> or <c>Slice</c>, or an indexer.</param>
    static bool ReturnsReference(ISymbol member) => member switch
    {
        IMethodSymbol method => method.ReturnsByRef || method.ReturnsByRefReadonly,
        IPropertySymbol property => property.ReturnsByRef || property.ReturnsByRefReadonly,
        _ => true,
    };

    static bool IsWrittenTo(ExpressionSyntax expression) => expression.Parent switch
    {
        AssignmentExpressionSyntax assignment => assignment.Left == expression,
        PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression) || prefix.IsKind(SyntaxKind.AddressOfExpression),
        PostfixUnaryExpressionSyntax => true,
        ArgumentSyntax argument => argument.RefKindKeyword != default,
        _ => false,
    };

    /// <summary>The part of <paramref name="type"/> that can't be a type argument of <c>Func</c> or <c>Action</c>, or null if all of it can.</summary>
    static ITypeSymbol? UnnameableTypePart(ITypeSymbol type)
    {
        if (type.IsAnonymousType || IsRefOrPointer(type) || type.TypeKind == TypeKind.Error || type.SpecialType == SpecialType.System_Void)
        {
            return type;
        }

        if (type is ITypeParameterSymbol { AllowsRefLikeType: true })
        {
            return type;
        }

        var parts = type switch
        {
            INamedTypeSymbol named => named.TypeArguments,
            IArrayTypeSymbol array => [array.ElementType],
            _ => [],
        };
        return parts.Select(UnnameableTypePart).FirstOrDefault(part => part is not null);
    }

    static bool IsRefOrPointer(ITypeSymbol type) => type.IsRefLikeType || type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer;

    static bool IsUnsafeOrRefOnly(SyntaxNode node)
        => node is StackAllocArrayCreationExpressionSyntax or ImplicitStackAllocArrayCreationExpressionSyntax or FixedStatementSyntax or UnsafeStatementSyntax or PointerTypeSyntax or FunctionPointerTypeSyntax
            || node.IsKind(SyntaxKind.AddressOfExpression)
            || node.IsKind(SyntaxKind.PointerIndirectionExpression)
            || node.IsKind(SyntaxKind.PointerMemberAccessExpression)
            || node.IsKind(SyntaxKind.MakeRefExpression)
            || node.IsKind(SyntaxKind.RefTypeExpression)
            || node.IsKind(SyntaxKind.RefValueExpression)
            || node.IsKind(SyntaxKind.ArgListExpression);

    public static bool IsFunction(SyntaxNode node) => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax;

    static RefusalReason Refuse(string code, string message, SyntaxNode at, string? suggestion)
        => new(code, message, Ranges.FromSpan(at.SyntaxTree, at.Span), suggestion);

    static RefusalReason Refuse(string code, string message, SyntaxTree tree, Microsoft.CodeAnalysis.Text.TextSpan span)
        => new(code, message, Ranges.FromSpan(tree, span), null);
}
