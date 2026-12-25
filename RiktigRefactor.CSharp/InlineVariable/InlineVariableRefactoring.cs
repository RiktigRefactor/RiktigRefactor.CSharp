using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.InlineVariable;

/// <summary>
/// Inline Variable: replaces every use of a local that is declared with an initializer and never assigned again with the initializer, and deletes the declaration.
/// With one use, in the statement right after the declaration and not in one inside it, any initializer is accepted when moving its evaluation into that statement can't be observed.
/// With more uses, the initializer must be stable: a literal, a constant, or a read of a local or parameter that nothing writes.
/// </summary>
public static class InlineVariableRefactoring
{
    public static Task<RefactoringResult> InlineAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Inline Variable", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => InlineInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> InlineInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol is not ILocalSymbol { IsConst: false, IsRef: false, IsFixed: false } local || local.DeclaringSyntaxReferences.Length != 1)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on a local variable or a use of one.");
        }

        if (local.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) is not VariableDeclaratorSyntax { Initializer: { } initializer, Parent: VariableDeclarationSyntax { Variables.Count: 1, Parent: LocalDeclarationStatementSyntax { Parent: BlockSyntax scope } declaration } }
            || declaration.Modifiers.Count > 0 || declaration.UsingKeyword.RawKind != 0)
        {
            return Refuse(RefusalCodes.NotAssignedOnce, "The variable is not declared by a plain declaration with an initializer, alone in its statement.");
        }

        var value = initializer.Value;
        if (FindProblemWithType(model, value, local, cancellationToken) is { } typeProblem)
        {
            return Refuse(RefusalCodes.TargetTypedExpression, typeProblem);
        }

        var uses = scope.DescendantNodes().OfType<IdentifierNameSyntax>().Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, local)).ToList();
        if (uses.Count == 0)
        {
            return Refuse(RefusalCodes.NoSymbol, "The variable is never used.");
        }

        if (uses.Select(use => FindProblemWithUse(model, use)).FirstOrDefault(problem => problem is not null) is { } useProblem)
        {
            return Refuse(useProblem.Code, useProblem.Message);
        }

        if (model.GetConstantValue(value, cancellationToken).HasValue && uses.Any(use => RunTimeBinding.SeesWhetherConstant(model, use, cancellationToken)))
        {
            return Refuse(RefusalCodes.BindingWouldChange, "The initializer is a constant and a use is in a dynamic operation, which converts a constant in more ways than a variable at run time.");
        }

        var effects = new OperationEffects(model, document.Project.Solution, cancellationToken);
        if (FindProblemWithTiming(model, effects, scope, declaration, value, uses, cancellationToken) is { } timingProblem)
        {
            return Refuse(timingProblem.Code, timingProblem.Message);
        }

        if (LostCaptures.FindDelegate(model, scope, [.. uses], value, cancellationToken) is { } delegateThatChanges)
        {
            return Refuse(RefusalCodes.MethodIdentityObservable, $"`{delegateThatChanges}` captures the variable, and without it, delegates made at different times could be equal.");
        }

        var deletion = StatementDeletion.LinesOf(text, declaration);
        if (deletion is null)
        {
            return Refuse(RefusalCodes.UnsupportedLayout, "The declaration shares its line with other code, or has a directive.");
        }

        var edits = WriteUses(model, documentId, value, uses, deletion.Value, cancellationToken);
        var declarationSpan = declaration.Span;
        if (edits is null)
        {
            return Refuse(RefusalCodes.UnsupportedConstruct, "The initializer has a construct that can't be copied and checked.");
        }

        var tree = root.SyntaxTree;
        var useSpans = uses.Select(use => use.Identifier.Span).ToHashSet();
        if ((ConfigurationDependentCode.FindInMember(declaration, document.Project.Solution) ?? await ConfigurationDependentCode.FindRefusalAsync(document.Project, "the inlined value might convert differently there", cancellationToken).ConfigureAwait(false)) is { } configurationProblem)
        {
            return RefactoringResult.Refuse(configurationProblem);
        }

        var initializerOperation = WrittenOperations.Of(model, value, cancellationToken)!;
        var checks = RewriteAndVerify.NoFurtherChecks with
        {
            FindProblemAsync = (rewrite, token) => FindOtherChoiceAsync(rewrite, declaration, local, initializerOperation, token),
        };
        return await RewriteAndVerify.RunAsync(solution, edits, (name, _) => name.SyntaxTree == tree && (useSpans.Contains(name.Identifier.Span) || declarationSpan.Contains(name.Identifier.Span)), allowCallerInfoChanges, checks, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The compiler converts a constant in more ways than a variable of its type, such as `0` to any enum, and can join constant strings.
    /// So this compares everything it chose with what it chose before, where each use stands for the initializer.
    /// </summary>
    static Task<RefusalReason?> FindOtherChoiceAsync(RewrittenSolution rewrite, LocalDeclarationStatementSyntax declaration, ILocalSymbol local, IOperation initializer, CancellationToken cancellationToken)
    {
        IEnumerable<IOperation> WithoutDeclaration(IOperation operation)
            => operation.ChildOperations
                .Where(child => child.Syntax != declaration)
                .Select(child => child is ILocalReferenceOperation use && SymbolEqualityComparer.Default.Equals(use.Local, local) ? initializer : child);

        return OperationVerifier.FindChangeAsync(
            rewrite.OldSolution,
            rewrite.NewSolution,
            rewrite.MapOld,
            new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, compareOtherConstants: false),
            new OperationDescriber(rewrite.NewSolution, (document, start) => (document, start), compareOtherConstants: false),
            root => OperationDescriber.Flatten(root, WithoutDeclaration),
            OperationDescriber.Flatten,
            cancellationToken);
    }

    static string? FindProblemWithType(SemanticModel model, ExpressionSyntax value, ILocalSymbol local, CancellationToken cancellationToken)
    {
        var info = model.GetTypeInfo(value, cancellationToken);
        var isSameType = SymbolEqualityComparer.Default.Equals(info.Type, local.Type) && SymbolEqualityComparer.Default.Equals(info.ConvertedType, local.Type);
        var isStruct = !local.Type.IsReferenceType && local.Type.SpecialType == SpecialType.None;
        return info.Type is null || !isSameType || local.Type.IsRefLikeType || isStruct
            ? "The initializer is converted to the variable's type, has no type of its own, or the variable is a struct or of a type parameter that may be one, so using it directly could mean something else."
            : null;
    }

    static List<SourceEdit>? WriteUses(SemanticModel model, DocumentId documentId, ExpressionSyntax value, List<IdentifierNameSyntax> uses, TextSpan deletion, CancellationToken cancellationToken)
    {
        var edits = new List<SourceEdit> { SourceEdit.Delete(documentId, deletion) };
        for (var index = 0; index < uses.Count; index++)
        {
            var use = uses[index];
            var needsParentheses = NeedsParentheses(value, use);
            var pieces = new List<SourcePiece>();
            if (needsParentheses)
            {
                pieces.Add(new LiteralPiece("("));
            }

            if (index == 0)
            {
                pieces.Add(new CopyPiece(documentId, value.Span));
            }
            else if (RepeatedCode.Pieces([.. value.DescendantTokens()], model, value, DeclaredInValue, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken) is { } repeated)
            {
                pieces.AddRange(repeated);
            }
            else
            {
                return null;
            }

            if (needsParentheses)
            {
                pieces.Add(new LiteralPiece(")"));
            }

            edits.Add(SourceEdit.Replace(documentId, use.Span, [.. pieces]));
        }

        return edits;
    }

    static string DeclaredInValue(ISymbol symbol) => throw new InvalidOperationException("A pure initializer declares nothing, but declares " + symbol.Name);

    static (string Code, string Message)? FindProblemWithUse(SemanticModel model, IdentifierNameSyntax use)
    {
        if (use.Ancestors().OfType<AssignmentExpressionSyntax>().Any(assignment => assignment.Left.Span.Contains(use.Span)))
        {
            return (RefusalCodes.NotAssignedOnce, "The variable is assigned, or is in the target of an assignment.");
        }

        if (ReferencesPassed.IsWrittenOrReferenced(use)
            || (model.GetOperation(use) is { } read && (UnwrittenReferences.MayPassReference(read) || UnwrittenReferences.PassesVariableToWrite(read))))
        {
            return (RefusalCodes.NotAssignedOnce, "The variable is changed or passed by reference.");
        }

        if (use.Ancestors().OfType<InvocationExpressionSyntax>().Any(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" } && invocation.ArgumentList.Span.Contains(use.Span)))
        {
            return (RefusalCodes.UnsupportedConstruct, "The variable is named in `nameof`, which would have no name to give.");
        }

        return use.Ancestors().Any(ancestor => ancestor is QueryExpressionSyntax) ? (RefusalCodes.ExpressionTreeOrQuery, "The variable is used in a query expression.") : null;
    }

    static (string Code, string Message)? FindProblemWithTiming(SemanticModel model, OperationEffects effects, BlockSyntax scope, LocalDeclarationStatementSyntax declaration, ExpressionSyntax value, List<IdentifierNameSyntax> uses, CancellationToken cancellationToken)
    {
        if (IsValueStable(model, effects, value, declaration, scope, uses, cancellationToken))
        {
            return uses.Any(use => ExpressionTrees.IsInsideExpressionTreeOrQuery(model, use, cancellationToken))
                ? (RefusalCodes.ExpressionTreeOrQuery, "A use is inside an expression tree.")
                : null;
        }

        if (uses.Count != 1)
        {
            return (RefusalCodes.ValueNotStable, "The initializer has an effect or may change, so it can only be inlined into a single use.");
        }

        var use = uses[0];
        var next = FirstStatementIn(scope.Statements.ElementAtOrDefault(scope.Statements.IndexOf(declaration) + 1));
        if (next is null || !next.Span.Contains(use.Span))
        {
            return (RefusalCodes.ValueNotStable, "The initializer has an effect or may change, so it can only be inlined into the statement right after the declaration.");
        }

        if (UnwrittenReferences.IsVariable(model.GetOperation(value, cancellationToken)) && UnwrittenReferences.PassesVariable(model.GetOperation(use, cancellationToken)!))
        {
            return (RefusalCodes.ValueNotStable, "The use passes the variable itself, and not only its value, so with the initializer in its place, a later change of what the initializer reads would show.");
        }

        var location = Ranges.FromSpan(use.SyntaxTree, use.Span);
        var placement = PlacementChecks.Find(model, effects, use, value, location);
        if (placement is not null)
        {
            return (placement.Code, placement.Message);
        }

        // Inside a compound statement, the use can come after code in its header, or run never or several times.
        return use.Ancestors().OfType<StatementSyntax>().First() == next
            ? null
            : (RefusalCodes.ValueNotStable, "The initializer has an effect or may change, and the use is in a statement inside the one right after the declaration, so it may run after other code, never, or several times.");
    }

    /// <summary>Entering a plain block runs nothing, so its first statement runs right after what is before the block.</summary>
    static StatementSyntax? FirstStatementIn(StatementSyntax? statement)
        => statement is BlockSyntax { Statements: [var first, ..] } ? FirstStatementIn(first) : statement;

    /// <summary>
    /// True if the initializer gives the same value at each use as where the variable is declared: a constant, `this`, or a variable that nothing writes meanwhile.
    /// A use in a lambda or local function can run at any later time.
    /// </summary>
    static bool IsValueStable(SemanticModel model, OperationEffects effects, ExpressionSyntax value, LocalDeclarationStatementSyntax declaration, BlockSyntax scope, List<IdentifierNameSyntax> uses, CancellationToken cancellationToken)
    {
        if (!IsPure(value) || WrittenOperations.Of(model, value, cancellationToken) is not { } operation)
        {
            return false;
        }

        var isUsedInFunction = uses.Any(use => use.Ancestors().TakeWhile(ancestor => ancestor != scope).Any(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax));
        return operation switch
        {
            { ConstantValue.HasValue: true } => true,
            ILocalReferenceOperation { Local: { IsRef: false } local } => effects.UsesOf(local).KeepsValueIn(scope, declaration, isUsedInFunction),
            IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter } => effects.UsesOf(parameter).KeepsValueIn(scope, declaration, isUsedInFunction),
            IFieldReferenceOperation or IPropertyReferenceOperation or IDelegateCreationOperation or IMethodReferenceOperation => false,
            _ => effects.Of(operation, value) == Effects.None,
        };
    }

    static bool IsPure(ExpressionSyntax value)
        => value switch
        {
            LiteralExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax or ThisExpressionSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax => true,
            ParenthesizedExpressionSyntax parenthesized => IsPure(parenthesized.Expression),
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax } => true,
            _ => false,
        };

    static bool NeedsParentheses(ExpressionSyntax value, IdentifierNameSyntax use)
    {
        if (value is LiteralExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax or InvocationExpressionSyntax or ParenthesizedExpressionSyntax or ThisExpressionSyntax or ElementAccessExpressionSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax)
        {
            return false;
        }

        return use.Parent is not (ArgumentSyntax or EqualsValueClauseSyntax or ReturnStatementSyntax or ArrowExpressionClauseSyntax or ExpressionStatementSyntax or ParenthesizedExpressionSyntax);
    }
}
