using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.UnrollLoop;

/// <summary>
/// Unroll Loop: replaces a <c>foreach</c> over a literal array of literals, or a <c>for</c> that counts between int literals, with one copy of the body per iteration, in a block.
/// A <c>foreach</c> copy declares the iteration variable afresh, as each iteration does; a <c>for</c> declares its one variable once and assigns it before each copy.
/// </summary>
public static class UnrollLoopRefactoring
{
    public const int MaximumIterations = 10;

    public static Task<RefactoringResult> UnrollAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Unroll Loop", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => UnrollInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> UnrollInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));

        var loop = FindLoop(root, position);
        if (loop is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.NoSymbol, "The cursor is not on the header of a `for` or `foreach` loop.", location);
        }

        var plan = loop switch
        {
            ForEachStatementSyntax forEach => PlanForEach(model, forEach, cancellationToken),
            _ => PlanFor(model, (ForStatementSyntax)loop, cancellationToken),
        };
        if (plan.Problem is { } problem)
        {
            return RefactoringResult.Refuse(problem.Code, problem.Message, location);
        }

        if (FindDelegateSharedByIterations(model, loop, plan, cancellationToken) is { } shared)
        {
            return RefactoringResult.Refuse(RefusalCodes.MethodIdentityObservable, $"The delegates that each iteration makes of `{shared}` are equal, and those of the copies would not be.", location);
        }

        var line = text.Lines.GetLineFromPosition(loop.SpanStart);
        var lineBreak = line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        var lineText = text.ToString(line.Span);
        var indentation = lineText[..(lineText.Length - lineText.TrimStart().Length)];
        var pieces = loop is ForEachStatementSyntax forEachLoop
            ? WriteForEach(model, forEachLoop, plan, indentation, lineBreak, cancellationToken)
            : WriteFor(model, (ForStatementSyntax)loop, plan, indentation, lineBreak, cancellationToken);
        if (pieces is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.UnsupportedConstruct, "The loop's body has a construct that can't be copied and checked, such as a query expression, an anonymous type, a label or a preprocessor directive.", location);
        }

        var edit = SourceEdit.Replace(documentId, loop.Span, [.. pieces]);
        var loopTree = loop.SyntaxTree;
        var checks = RewriteAndVerify.NoFurtherChecks with
        {
            FindCallerInfoChangesInCopiesAsync = (rewrite, token) => FindCallerInfoChangesAsync(rewrite, documentId, model, loop, plan.Body!, token),
        };
        return await RewriteAndVerify.RunAsync(solution, [edit], (name, _) => name.SyntaxTree == loopTree && loop.Span.Contains(name.Identifier.Span), allowCallerInfoChanges, checks, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The copies have no original text to compare their calls by, and a `for` loop's have another indentation, which is part of an argument that spans lines.</summary>
    static async Task<IReadOnlyList<CallerInfoChange>> FindCallerInfoChangesAsync(RewrittenSolution rewrite, DocumentId documentId, SemanticModel model, StatementSyntax loop, StatementSyntax body, CancellationToken cancellationToken)
    {
        var (document, start) = rewrite.MapOld(documentId, loop.GetLastToken().GetNextToken().SpanStart)!.Value;
        var newModel = (await rewrite.NewSolution.GetDocument(document)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var last = (await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false)).FindToken(start).GetPreviousToken().Parent!;

        // Every iteration has the same text, so the last copy stands for all.
        var copy = loop is ForStatementSyntax ? last.ChildNodes().OfType<BlockSyntax>().Last() : last;
        return CallerInfoChanges.FindInReplacedCode(model, body, newModel, copy, cancellationToken);
    }

    /// <summary>
    /// Delegates of one lambda or local function are equal when they have the same target, and each copy of the body has a lambda and a local function of its own.
    /// A lambda that captures a variable that each iteration makes anew has a target of its own in each iteration, so its delegates are different already.
    /// </summary>
    static SyntaxNode? FindDelegateSharedByIterations(SemanticModel model, StatementSyntax loop, Plan plan, CancellationToken cancellationToken)
    {
        if (plan.Values!.Count == 1)
        {
            return null;
        }

        return model.GetOperation(plan.Body!, cancellationToken)?.DescendantsAndSelf()
            .OfType<IDelegateCreationOperation>()
            .Where(creation => !DelegateIdentity.IsPassedToEnumerable(creation))
            .FirstOrDefault(creation => creation.Target switch
            {
                IAnonymousFunctionOperation lambda => !CapturesVariableOfIteration(lambda, loop, plan),
                IMethodReferenceOperation { Method: { MethodKind: MethodKind.LocalFunction } function } => IsDeclaredIn(function.OriginalDefinition, plan.Body!),
                _ => false,
            })?.Syntax;
    }

    static bool CapturesVariableOfIteration(IAnonymousFunctionOperation lambda, StatementSyntax loop, Plan plan)
        => OperationDescriber.Flatten(lambda.Body, operation => operation is INameOfOperation ? [] : operation.ChildOperations)
            .Select(operation => operation switch
            {
                ILocalReferenceOperation { Local.IsConst: false } local => (ISymbol)local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            })
            .OfType<ISymbol>()
            .Any(variable => !IsDeclaredIn(variable, lambda.Syntax)
                && (IsDeclaredIn(variable, plan.Body!) || (loop is ForEachStatementSyntax && SymbolEqualityComparer.Default.Equals(variable, plan.Variable))));

    static bool IsDeclaredIn(ISymbol symbol, SyntaxNode node)
        => symbol.DeclaringSyntaxReferences.Any(reference => reference.SyntaxTree == node.SyntaxTree && node.Span.Contains(reference.Span));

    static StatementSyntax? FindLoop(SyntaxNode root, int position)
    {
        var token = root.FindToken(position);
        foreach (var node in token.Parent!.AncestorsAndSelf())
        {
            if (node is ForStatementSyntax forStatement && position <= forStatement.CloseParenToken.Span.End)
            {
                return forStatement;
            }

            if (node is ForEachStatementSyntax forEach && position <= forEach.CloseParenToken.Span.End)
            {
                return forEach;
            }
        }

        return null;
    }

    static Plan PlanForEach(SemanticModel model, ForEachStatementSyntax forEach, CancellationToken cancellationToken)
    {
        if (forEach.AwaitKeyword.RawKind != 0)
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, "An `await foreach` is not unrolled.");
        }

        if (forEach.Parent is not (BlockSyntax or SwitchSectionSyntax or GlobalStatementSyntax))
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, "The loop is the body of another statement without braces, which can hold only the first copy.");
        }

        var elements = forEach.Expression switch
        {
            ArrayCreationExpressionSyntax { Initializer: { } initializer } => initializer.Expressions,
            ImplicitArrayCreationExpressionSyntax { Initializer: { } initializer } => initializer.Expressions,
            _ => (IReadOnlyList<ExpressionSyntax>?)null,
        };
        if (elements is null || model.GetTypeInfo(forEach.Expression, cancellationToken).Type is not IArrayTypeSymbol { Rank: 1 } arrayType)
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, "The loop is not over an array written out with literal elements.");
        }

        if (elements.Count is 0 or > MaximumIterations)
        {
            return Plan.Refused(RefusalCodes.IterationCount, $"The loop runs {elements.Count} times; it must run between 1 and {MaximumIterations} times.");
        }

        if (elements.Any(element => !IsLiteral(element) || !SymbolEqualityComparer.Default.Equals(model.GetTypeInfo(element, cancellationToken).Type, arrayType.ElementType)))
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, "An element is not a literal, or its type is not the array's element type.");
        }

        if (model.GetDeclaredSymbol(forEach, cancellationToken) is not { } variable || !SymbolEqualityComparer.Default.Equals(variable.Type, arrayType.ElementType))
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, "The iteration variable does not have the array's element type, so `foreach` would convert each element.");
        }

        return Plan.For(forEach.Statement, [.. elements.Select(element => element.ToString())], variable, null, forEach.ForEachKeyword, forEach.CloseParenToken, model, cancellationToken);
    }

    static Plan PlanFor(SemanticModel model, ForStatementSyntax forStatement, CancellationToken cancellationToken)
    {
        const string Unsupported = "The loop is not `for (int i = A; i < B; i++)` with int literals (or `<=`, `>`, `>=`, `--`, `+=` or `-=` with a literal).";
        if (forStatement.Declaration is not { Variables: [{ Initializer.Value: { } start } declarator] } declaration
            || forStatement.Initializers.Count > 0
            || forStatement.Condition is not BinaryExpressionSyntax { Left: IdentifierNameSyntax conditionVariable, Right: { } limit } condition
            || forStatement.Incrementors is not [{ } incrementor]
            || model.GetDeclaredSymbol(declarator, cancellationToken) is not ILocalSymbol { Type.SpecialType: SpecialType.System_Int32 } variable
            || conditionVariable.Identifier.ValueText != variable.Name
            || !TryReadInt(start, model, cancellationToken, out var first)
            || !TryReadInt(limit, model, cancellationToken, out var bound)
            || !TryReadStep(incrementor, variable.Name, model, cancellationToken, out var step))
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, Unsupported);
        }

        _ = declaration;
        var holds = condition.Kind() switch
        {
            SyntaxKind.LessThanExpression => (Func<long, bool>)(value => value < bound),
            SyntaxKind.LessThanOrEqualExpression => value => value <= bound,
            SyntaxKind.GreaterThanExpression => value => value > bound,
            SyntaxKind.GreaterThanOrEqualExpression => value => value >= bound,
            _ => null,
        };
        if (holds is null)
        {
            return Plan.Refused(RefusalCodes.UnsupportedLoop, Unsupported);
        }

        var values = new List<long>();
        var current = first;
        while (holds(current) && values.Count <= MaximumIterations)
        {
            values.Add(current);
            current += step;
        }

        if (values.Count is 0 or > MaximumIterations || values.Any(value => value is < int.MinValue or > int.MaxValue) || current is < int.MinValue or > int.MaxValue)
        {
            return Plan.Refused(RefusalCodes.IterationCount, $"The loop must run between 1 and {MaximumIterations} times, without overflowing.");
        }

        var flow = forStatement.Statement is BlockSyntax block ? model.AnalyzeDataFlow(block) : model.AnalyzeDataFlow(forStatement.Statement);
        if (flow is null || !flow.Succeeded || flow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default))
        {
            return Plan.Refused(RefusalCodes.LoopVariableAssigned, "The body assigns the loop variable, so the next value depends on the body.");
        }

        if (forStatement.Statement.DescendantNodes().OfType<IdentifierNameSyntax>().Any(name => MayBeChanged(name, variable, model, cancellationToken)))
        {
            return Plan.Refused(RefusalCodes.LoopVariableAssigned, "The body passes the loop variable by reference, so the next value may depend on the body.");
        }

        return Plan.For(forStatement.Statement, [.. values.Select(value => value.ToString(System.Globalization.CultureInfo.InvariantCulture))], variable, current, forStatement.ForKeyword, forStatement.CloseParenToken, model, cancellationToken);
    }

    /// <summary>Data flow analysis does not count a write through an extension that takes its receiver by reference.</summary>
    static bool MayBeChanged(IdentifierNameSyntax name, ILocalSymbol variable, SemanticModel model, CancellationToken cancellationToken)
        => name.Identifier.ValueText == variable.Name
            && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable)
            && (ReferencesPassed.IsReferenceTaken(name)
                || (model.GetOperation(name, cancellationToken) is { } use && (UnwrittenReferences.MayPassReference(use) || UnwrittenReferences.PassesVariableToWrite(use))));

    static bool IsLiteral(ExpressionSyntax element)
        => element is LiteralExpressionSyntax { RawKind: not ((int)SyntaxKind.NullLiteralExpression or (int)SyntaxKind.DefaultLiteralExpression) }
            or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression, Operand: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } };

    static bool TryReadInt(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken, out long value)
    {
        value = 0;
        if (!IsLiteral(expression) || model.GetConstantValue(expression, cancellationToken) is not { HasValue: true, Value: int number })
        {
            return false;
        }

        value = number;
        return true;
    }

    static bool TryReadStep(ExpressionSyntax incrementor, string variableName, SemanticModel model, CancellationToken cancellationToken, out long step)
    {
        step = 0;
        switch (incrementor)
        {
            case PostfixUnaryExpressionSyntax { Operand: IdentifierNameSyntax name } postfix when name.Identifier.ValueText == variableName:
                step = postfix.IsKind(SyntaxKind.PostIncrementExpression) ? 1 : -1;
                return true;
            case PrefixUnaryExpressionSyntax { Operand: IdentifierNameSyntax name } prefix when name.Identifier.ValueText == variableName && prefix.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression:
                step = prefix.IsKind(SyntaxKind.PreIncrementExpression) ? 1 : -1;
                return true;
            case AssignmentExpressionSyntax { Left: IdentifierNameSyntax name, Right: var right } assignment when name.Identifier.ValueText == variableName && assignment.Kind() is SyntaxKind.AddAssignmentExpression or SyntaxKind.SubtractAssignmentExpression:
                if (!TryReadInt(right, model, cancellationToken, out var amount) || amount <= 0)
                {
                    return false;
                }

                step = assignment.IsKind(SyntaxKind.AddAssignmentExpression) ? amount : -amount;
                return true;
            default:
                return false;
        }
    }

    static List<SourcePiece>? WriteForEach(SemanticModel model, ForEachStatementSyntax forEach, Plan plan, string indentation, string lineBreak, CancellationToken cancellationToken)
    {
        var start = forEach.SpanStart;
        var pieces = new List<SourcePiece>();
        for (var copy = 0; copy < plan.Values!.Count; copy++)
        {
            var thisCopy = copy;
            string AnchorFor(ISymbol symbol) => $"unroll-{start}-{thisCopy}-{symbol.DeclaringSyntaxReferences[0].Span.Start}";
            if (copy > 0)
            {
                pieces.Add(new LiteralPiece(lineBreak + indentation));
            }

            pieces.Add(new LiteralPiece("{" + lineBreak + indentation + "    "));
            var typePieces = RepeatedCode.Pieces([.. forEach.Type.DescendantTokens()], model, forEach, AnchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken);
            if (typePieces is null)
            {
                return null;
            }

            pieces.AddRange(typePieces);
            pieces.Add(new LiteralPiece(" "));
            pieces.Add(new DeclarationPiece(forEach.Identifier.Text, AnchorFor(plan.Variable!)));
            pieces.Add(new LiteralPiece(" = " + plan.Values[copy] + ";"));
            if (!AddBody(pieces, model, forEach, plan.Body!, AnchorFor, 0, indentation, lineBreak, cancellationToken))
            {
                return null;
            }
        }

        return pieces;
    }

    static List<SourcePiece>? WriteFor(SemanticModel model, ForStatementSyntax forStatement, Plan plan, string indentation, string lineBreak, CancellationToken cancellationToken)
    {
        var start = forStatement.SpanStart;
        var variableAnchor = $"unroll-{start}-variable";
        var pieces = new List<SourcePiece>
        {
            new LiteralPiece("{" + lineBreak + indentation + "    int "),
            new DeclarationPiece(plan.Variable!.Name, variableAnchor),
            new LiteralPiece(" = " + plan.Values![0] + ";"),
        };
        for (var copy = 0; copy < plan.Values.Count; copy++)
        {
            var thisCopy = copy;
            string AnchorFor(ISymbol symbol)
                => SymbolEqualityComparer.Default.Equals(symbol, plan.Variable) ? variableAnchor : $"unroll-{start}-{thisCopy}-{symbol.DeclaringSyntaxReferences[0].Span.Start}";
            if (copy > 0)
            {
                pieces.Add(new LiteralPiece(lineBreak + indentation + "    "));
                pieces.Add(new NamePiece(plan.Variable.Name, new BindsToDeclaration(variableAnchor)));
                pieces.Add(new LiteralPiece(" = " + plan.Values[copy] + ";"));
            }

            if (!AddBody(pieces, model, forStatement, plan.Body!, AnchorFor, 4, indentation, lineBreak, cancellationToken))
            {
                return null;
            }
        }

        if (plan.ClosuresShareVariable)
        {
            pieces.Add(new LiteralPiece(lineBreak + indentation + "    "));
            pieces.Add(new NamePiece(plan.Variable.Name, new BindsToDeclaration(variableAnchor)));
            pieces.Add(new LiteralPiece(" = " + plan.FinalValue + ";"));
        }

        pieces.Add(new LiteralPiece(lineBreak + indentation + "}"));
        return pieces;
    }

    /// <summary>Writes the body as a block at the current position, on a new line when it follows a declaration or assignment.</summary>
    static bool AddBody(List<SourcePiece> pieces, SemanticModel model, SyntaxNode loop, StatementSyntax body, Func<ISymbol, string> anchorFor, int extraIndentation, string indentation, string lineBreak, CancellationToken cancellationToken)
    {
        var isInsideWrapper = extraIndentation > 0;
        if (body is BlockSyntax block)
        {
            pieces.Add(new LiteralPiece(isInsideWrapper ? lineBreak + indentation + "    {" : string.Empty));
            var tokens = block.DescendantTokens().Skip(1).ToList();
            pieces.Add(new LiteralPiece(string.Concat(block.OpenBraceToken.TrailingTrivia.Select(trivia => trivia.ToString()))));
            var inner = RepeatedCode.Pieces(tokens, model, loop, anchorFor, extraIndentation, new RepeatedCode.CopyOptions(block.OpenBraceToken.TrailingTrivia.Any(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)), false, true), cancellationToken);
            if (inner is null)
            {
                return false;
            }

            pieces.AddRange(inner);
            return true;
        }

        var wrapperIndentation = indentation + (isInsideWrapper ? "    " : string.Empty);
        pieces.Add(new LiteralPiece(isInsideWrapper ? lineBreak + wrapperIndentation + "{" : string.Empty));
        pieces.Add(new LiteralPiece(lineBreak + wrapperIndentation + "    "));
        var statement = RepeatedCode.Pieces([.. body.DescendantTokens()], model, loop, anchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken);
        if (statement is null)
        {
            return false;
        }

        pieces.AddRange(statement);
        pieces.Add(new LiteralPiece(lineBreak + wrapperIndentation + "}"));
        return true;
    }

    record Problem(string Code, string Message);

    record Plan(Problem? Problem, StatementSyntax? Body, IReadOnlyList<string>? Values, ILocalSymbol? Variable, long? FinalValue, bool ClosuresShareVariable)
    {
        public static Plan Refused(string code, string message) => new(new Problem(code, message), null, null, null, null, false);

        /// <summary>Checks everything the two kinds of loop share: no jumps out of or back into the loop, and no directives in the header.</summary>
        public static Plan For(StatementSyntax body, IReadOnlyList<string> values, ILocalSymbol variable, long? finalValue, SyntaxToken firstToken, SyntaxToken lastHeaderToken, SemanticModel model, CancellationToken cancellationToken)
        {
            var loop = body.Parent!;
            if (loop.Parent is LabeledStatementSyntax)
            {
                return Refused(RefusalCodes.UnsupportedLoop, "The loop is labeled.");
            }

            if (body.DescendantNodesAndSelf().Any(node => node is GotoStatementSyntax or LabeledStatementSyntax))
            {
                return Refused(RefusalCodes.NonLocalControlFlow, "The body has a `goto` or a label.");
            }

            if (body.DescendantNodes().Any(node => TargetsLoop(node, body)))
            {
                return Refused(RefusalCodes.NonLocalControlFlow, "A `break` or `continue` in the body leaves or restarts the loop.");
            }

            var header = loop.DescendantTokens().TakeWhile(token => token != body.GetFirstToken()).ToList();
            if (header.Select((token, index) => (token, index)).Any(pair => (pair.index > 0 && HasDirective(pair.token.LeadingTrivia)) || HasDirective(pair.token.TrailingTrivia)))
            {
                return Refused(RefusalCodes.PreprocessorRegion, "The loop header has a directive.");
            }

            if (body.DescendantNodesAndSelf().Any(ReadsUnassignedStorage))
            {
                return Refused(RefusalCodes.UnsupportedConstruct, "The body takes the address of a variable or skips its initialization, so it can read what an earlier iteration left there, which each copy would have elsewhere.");
            }

            _ = (firstToken, lastHeaderToken);
            var closures = body.DescendantNodes().Where(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
                .SelectMany(node => node.DescendantNodes().OfType<IdentifierNameSyntax>())
                .Any(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable));
            return new Plan(null, body, values, variable, finalValue, closures && finalValue is not null);
        }

        static bool ReadsUnassignedStorage(SyntaxNode node)
            => node is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } or IdentifierNameSyntax { Identifier.ValueText: "SkipInit" };

        static bool HasDirective(SyntaxTriviaList trivia) => trivia.Any(item => item.IsDirective);

        static bool TargetsLoop(SyntaxNode node, StatementSyntax body)
        {
            if (node is not (BreakStatementSyntax or ContinueStatementSyntax))
            {
                return false;
            }

            var isBreak = node is BreakStatementSyntax;
            foreach (var ancestor in node.Ancestors())
            {
                if (ancestor == body.Parent)
                {
                    return true;
                }

                if (ancestor is ForStatementSyntax or ForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax || (isBreak && ancestor is SwitchStatementSyntax))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
