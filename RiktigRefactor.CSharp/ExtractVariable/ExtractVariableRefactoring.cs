using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>
/// Extract Variable: assigns a selected expression to a new local, declared just before the statement that holds the expression, and uses the local in its place.
/// It refuses unless the expression is evaluated exactly once whenever its statement runs, and everything the statement evaluates before it is stable.
/// It can replace other occurrences of the expression too, when the one evaluation gives what each of theirs would: see <see cref="VariableOccurrences"/>.
/// </summary>
public static class ExtractVariableRefactoring
{
    const string Anchor = "extract-variable-new-local";

    public static Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        string newName,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        OccurrenceOptions? occurrences = null,
        CancellationToken cancellationToken = default)
        => occurrences is { All: true, Additional.Count: > 0 }
            ? throw new ArgumentException("`allOccurrences` replaces every occurrence, so `additionalOccurrences` can't be given with it.")
            : ExperimentalRefactorings.FindRefusal("Extract Variable", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => ExtractInOneProjectAsync(oneProject, copy, new Request(selectedSpan, newName, allowCallerInfoChanges, occurrences ?? new OccurrenceOptions()), cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ExtractInOneProjectAsync(Solution solution, DocumentId documentId, Request request, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var code = new Code(document, (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!, text, cancellationToken);
        if (!NewNameLookups.IsPlainIdentifier(request.NewName))
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidIdentifier, $"`{request.NewName}` is not a valid identifier, or is a keyword.", code.Where(request.Selection));
        }

        if (ExpressionAt(root, request.Selection) is not { } selection)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The selection is not exactly one expression.", code.Where(request.Selection), "Select a complete expression.");
        }

        var (first, others) = request.Occurrences.All ? FindAll(code, selection) : (selection, []);
        foreach (var span in request.Occurrences.Additional ?? [])
        {
            if (ExpressionAt(root, span) is not { } other || !new SameExpressions(code.Model, cancellationToken).AreSame(first, other))
            {
                return RefactoringResult.Refuse(RefusalCodes.OccurrenceDiffers, "An additional occurrence is not exactly one expression that is the same as the selection, with names that mean the same.", code.Where(span));
            }

            if (others.Append(first).Any(known => known.Span.OverlapsWith(span)))
            {
                return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The same occurrence is named twice.", code.Where(span));
            }

            others = [.. others, SameExpressions.WithoutParentheses(other)];
        }

        var placement = FindStatement(code, first);
        if (placement.Problem is { } placementProblem)
        {
            return RefactoringResult.Refuse(placementProblem);
        }

        var isAssumed = false;
        if (others.Count > 0)
        {
            var answer = code.Occurrences(request.Occurrences).Check(first, placement.Statement!, others);
            if (answer.Reasons.Count > 0)
            {
                var suggestion = request.IsTrial ? null : await SuggestAsync(solution, code, request, first, placement.Statement!, others).ConfigureAwait(false);
                return RefactoringResult.Refuse(answer.Reasons.Select(reason => reason with { Suggestion = suggestion }));
            }

            isAssumed = answer.IsAssumed;
        }

        var result = await ReplaceAsync(solution, code, request, first, placement.Statement!, others).ConfigureAwait(false);
        if (result.Status != RefactoringStatus.Success)
        {
            return result;
        }

        var warning = new Warning(WarningCodes.FewerEvaluations, "The expression is evaluated once now, instead of at each occurrence, and the tool can't tell that each evaluation gave the same.", code.Where(first.Span));
        var resembling = request.Occurrences.All ? code.Occurrences(request.Occurrences).WarnAboutResembling(selection) : [];
        return result.WithWarnings(isAssumed ? [warning] : []).WithWarnings(resembling) with { ReplacedOccurrences = request.Occurrences.All ? others.Count + 1 : null };
    }

    /// <summary>Every occurrence, and the one to evaluate the expression at: the first, or in a statement with several, the first whose evaluation can be moved to before the statement.</summary>
    static (ExpressionSyntax First, IReadOnlyList<ExpressionSyntax> Others) FindAll(Code code, ExpressionSyntax selection)
    {
        // The selection may be a place that has no value to replace, which its own checks say.
        var all = VariableOccurrences.FindAll(selection, code.Model, code.CancellationToken);
        var inFunction = all.Where(match => !NestedFunctions.IsInsideOne(match, VariableOccurrences.ScopeOf(selection)!)).ToList();
        if (inFunction.Count == 0)
        {
            return (selection, [.. all.Where(match => match.Span != SameExpressions.WithoutParentheses(selection).Span)]);
        }

        var statement = inFunction[0].FirstAncestorOrSelf<StatementSyntax>();
        var first = inFunction.TakeWhile(match => match.FirstAncestorOrSelf<StatementSyntax>() == statement).FirstOrDefault(match => FindStatement(code, match).Problem is null) ?? inFunction[0];
        return (first, [.. all.Where(match => match != first)]);
    }

    /// <summary>Suggests another request that succeeds, or nothing.</summary>
    static async Task<string?> SuggestAsync(Solution solution, Code code, Request request, ExpressionSyntax first, StatementSyntax statement, IReadOnlyList<ExpressionSyntax> others)
    {
        async Task<bool> IsSuccessAsync(Request trial)
            => (await ExtractInOneProjectAsync(solution, code.Document.Id, trial with { IsTrial = true }, code.CancellationToken).ConfigureAwait(false)).Status == RefactoringStatus.Success;

        if (!request.Occurrences.AllowFewerEvaluations && await IsSuccessAsync(request with { Occurrences = request.Occurrences with { AllowFewerEvaluations = true } }).ConfigureAwait(false))
        {
            return "`--allow-fewer-evaluations` (`allowFewerEvaluations`) evaluates it once all the same, which can change behavior.";
        }

        if (!request.Occurrences.All)
        {
            return null;
        }

        // The option accepts more for occurrences that are named, so it is left out here.
        var named = new OccurrenceOptions();
        var safe = new List<ExpressionSyntax>();
        foreach (var other in others)
        {
            if (code.Occurrences(named).Check(first, statement, [.. safe, other]).Reasons.Count == 0)
            {
                safe.Add(other);
            }
        }

        if (safe.Count == 0 || !await IsSuccessAsync(request with { Selection = first.Span, Occurrences = named with { Additional = [.. safe.Select(other => other.Span)] } }).ConfigureAwait(false))
        {
            return null;
        }

        var (start, end) = (code.Where(first.Span).Start, code.Where(first.Span).End);
        var also = string.Concat(safe.Select(other => code.Where(other.Span)).Select(range => $" --also {range.Start.Line}:{range.Start.Column}-{range.End.Line}:{range.End.Column}"));
        return $"To replace only some occurrences, give `--from {start.Line}:{start.Column} --to {end.Line}:{end.Column}{also}` (`additionalOccurrences`) instead of `--all` (`allOccurrences`); the others then stay as they are.";
    }

    static ExpressionSyntax? ExpressionAt(SyntaxNode root, TextSpan span)
        => root.FullSpan.Contains(span) ? root.DescendantNodesAndSelf(node => node.Span.Contains(span)).OfType<ExpressionSyntax>().FirstOrDefault(node => node.Span == span) : null;

    /// <summary>Finds the statement that the variable can be declared before, unless the expression can't be evaluated there.</summary>
    static PlacementChecks.Placement FindStatement(Code code, ExpressionSyntax expression)
    {
        var (model, location, solution) = (code.Model, code.Where(expression.Span), code.Document.Project.Solution);
        if ((FindProblemWithValue(model, expression, location) ?? FindProblemWithUse(model, expression, location)) is { } valueProblem)
        {
            return new(null, valueProblem);
        }

        var placement = PlacementChecks.FindPlacement(model, expression, location);
        if (placement.Problem is not null)
        {
            return placement;
        }

        var problem = PlacementChecks.FindCodeThatMaySkip(model, expression, location)
            ?? PlacementChecks.FindOrderProblem(model, new OperationEffects(model, solution, code.CancellationToken), expression, expression, placement.Statement!, location)
            ?? ConfigurationDependentCode.FindInMember(expression, solution);
        return problem is null ? placement : new(null, problem);
    }

    static async Task<RefactoringResult> ReplaceAsync(Solution solution, Code code, Request request, ExpressionSyntax first, StatementSyntax statement, IReadOnlyList<ExpressionSyntax> others)
    {
        var (text, documentId) = (code.Text, code.Document.Id);
        var line = text.Lines.GetLineFromPosition(statement.SpanStart);
        var indentation = text.ToString(TextSpan.FromBounds(line.Start, statement.SpanStart));
        if (indentation.Trim().Length > 0)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The statement shares its line with other code, so there is no line to put the new variable on.", code.Where(first.Span));
        }

        var lineBreak = line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        var declaration = new SourcePiece[]
        {
            new TypePiece("var", TypeOfVar(code.Model, first, code.CancellationToken)),
            new LiteralPiece(" "),
            new DeclarationPiece(request.NewName, Anchor),
            new LiteralPiece(" = "),
            new CopyPiece(documentId, first.Span),
            new LiteralPiece(";" + lineBreak + indentation),
        };
        var use = new NamePiece(request.NewName, new BindsToDeclaration(Anchor));
        SourcePiece[] UseAt(TextSpan span)
        {
            var before = span.Start > 0 && IsIdentifierCharacter(text[span.Start - 1]) ? " " : string.Empty;
            var after = span.End < text.Length && IsIdentifierCharacter(text[span.End]) ? " " : string.Empty;
            return [new LiteralPiece(before), use, new LiteralPiece(after)];
        }

        var place = request.Occurrences.All ? WithPlainParentheses(first) : first.Span;
        List<SourceEdit> edits = place.Start == statement.SpanStart
            ? [SourceEdit.Replace(documentId, place, [.. declaration, use])]
            : [SourceEdit.Insert(documentId, statement.SpanStart, declaration), SourceEdit.Replace(documentId, place, UseAt(place))];
        edits.AddRange(others.Select(WithPlainParentheses).Select(span => SourceEdit.Replace(documentId, span, UseAt(span))));
        return await RewriteAndVerify.RunAsync(
            solution,
            edits,
            (name, _) => name.SyntaxTree == first.SyntaxTree && others.Any(other => other.Span.Contains(name.Span)),
            new Dictionary<string, string>(),
            request.AllowCallerInfoChanges,
            code.CancellationToken).ConfigureAwait(false);
    }

    /// <summary>The expression with the parentheses around it, which a name does not need, unless they hold a comment.</summary>
    static TextSpan WithPlainParentheses(ExpressionSyntax expression)
    {
        var outer = ReferencesPassed.WithParenthesesAround(expression);
        return outer.DescendantTrivia().Any(trivia => Comments.IsComment(trivia) && outer.Span.Contains(trivia.Span) && !expression.Span.Contains(trivia.Span)) ? expression.Span : outer.Span;
    }

    /// <summary>The type `var` denotes: a reference type is annotated as maybe null where nullable annotations are on.</summary>
    static ITypeSymbol TypeOfVar(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
    {
        var type = model.GetTypeInfo(expression, cancellationToken).Type!;
        return type.IsReferenceType && model.GetNullableContext(expression.SpanStart).AnnotationsEnabled() ? type.WithNullableAnnotation(NullableAnnotation.Annotated) : type;
    }

    static bool IsIdentifierCharacter(char character) => char.IsLetterOrDigit(character) || character == '_';

    /// <summary>True for a variable, an element or what a pointer refers to, also in parentheses, so that a member called on it can change it.</summary>
    static bool IsVariable(ExpressionSyntax expression, ISymbol? symbol)
        => expression is ParenthesizedExpressionSyntax parenthesized
            ? IsVariable(parenthesized.Expression, symbol)
            : symbol is ILocalSymbol or IParameterSymbol or IFieldSymbol { IsConst: false }
                || expression is ElementAccessExpressionSyntax or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PointerIndirectionExpression };

    internal static RefusalReason? FindProblemWithUse(SemanticModel model, ExpressionSyntax expression, FileRange location)
    {
        if (model.GetOperation(expression) is { } operation && UnwrittenReferences.IsVariable(operation) && UnwrittenReferences.PassesVariable(operation))
        {
            return new RefusalReason(RefusalCodes.SelectionIsVariable, "The variable itself is passed here, and not only its value, so a local would hide a change to it, or be changed instead.", location, null);
        }

        if (model.GetConstantValue(expression).HasValue && RunTimeBinding.SeesWhetherConstant(model, expression, CancellationToken.None))
        {
            return new RefusalReason(RefusalCodes.BindingWouldChange, "The expression is a constant in a dynamic operation, which converts a constant in more ways than a variable at run time.", location, null);
        }

        return null;
    }

    internal static RefusalReason? FindProblemWithValue(SemanticModel model, ExpressionSyntax expression, FileRange location)
    {
        if (expression is AnonymousFunctionExpressionSyntax or ThrowExpressionSyntax or SwitchExpressionSyntax or DefaultExpressionSyntax || expression.IsKind(SyntaxKind.DefaultLiteralExpression))
        {
            return new RefusalReason(RefusalCodes.TargetTypedExpression, "The meaning of this expression depends on the type it is converted to.", location, null);
        }

        if (ImplicitIndexers.IsRangeInImplicitIndexer(model, expression, CancellationToken.None))
        {
            return new RefusalReason(RefusalCodes.TargetTypedExpression, "The compiler turns this range into arguments for `Slice`; with a local in its place, it would also have to read the length.", location, null);
        }

        var info = model.GetTypeInfo(expression);
        if (info.Type is null || info.Type.SpecialType == SpecialType.System_Void || info.Type.TypeKind == TypeKind.Pointer || info.Type.IsRefLikeType || info.Type.TypeKind == TypeKind.Error)
        {
            return new RefusalReason(RefusalCodes.TargetTypedExpression, "The expression has no type that a `var` local could have.", location, null);
        }

        var isSameType = SymbolEqualityComparer.IncludeNullability.Equals(info.Type.WithNullableAnnotation(NullableAnnotation.None), info.ConvertedType?.WithNullableAnnotation(NullableAnnotation.None));
        if (!isSameType && !PlainConversions.IsPlainImplicit(model, expression, CancellationToken.None))
        {
            return new RefusalReason(RefusalCodes.TargetTypedExpression, "The expression is implicitly converted where it is used, and a `var` local would not convert it the same way.", location, null);
        }

        var symbol = model.GetSymbolInfo(expression).Symbol;
        if (symbol is IMethodSymbol { ReturnsByRef: true } or IMethodSymbol { ReturnsByRefReadonly: true } or IPropertySymbol { ReturnsByRef: true } or IPropertySymbol { ReturnsByRefReadonly: true })
        {
            return new RefusalReason(RefusalCodes.RefOrPointerAcrossBoundary, "The expression is a reference, and a local would copy its value.", location, null);
        }

        if (WrittenOperations.Of(model, expression, CancellationToken.None) is IConditionalOperation { IsRef: true } or ISimpleAssignmentOperation { IsRef: true })
        {
            return new RefusalReason(RefusalCodes.RefOrPointerAcrossBoundary, "The expression is a reference to a variable, and a local would copy its value.", location, null);
        }

        if (IsVariable(expression, symbol) && !info.Type.IsReferenceType && info.Type.SpecialType == SpecialType.None)
        {
            return new RefusalReason(RefusalCodes.SelectionIsVariable, "The expression is a variable of a struct type, or of a type parameter that may be one, and a local would hold a copy.", location, null);
        }

        if (ReferencesPassed.IsWrittenOrReferenced(expression))
        {
            return new RefusalReason(RefusalCodes.InvalidSelection, "The selection is written to, or is a `ref`, `out` or `in` argument, and not only a value.", location, null);
        }

        if (symbol is ITypeSymbol or INamespaceSymbol || (symbol is IMethodSymbol && expression is IdentifierNameSyntax or MemberAccessExpressionSyntax or GenericNameSyntax))
        {
            return new RefusalReason(RefusalCodes.InvalidSelection, "The selection is not a value.", location, null);
        }

        return null;
    }

    /// <param name="IsTrial">Whether only the success counts, because the result becomes a suggestion.</param>
    record Request(TextSpan Selection, string NewName, bool AllowCallerInfoChanges, OccurrenceOptions Occurrences, bool IsTrial = false);

    /// <summary>The file that is refactored.</summary>
    record Code(Document Document, SemanticModel Model, SourceText Text, CancellationToken CancellationToken)
    {
        public FileRange Where(TextSpan span) => Ranges.FromSpan(Document.FilePath ?? Document.Name, Text, span);

        public VariableOccurrences Occurrences(OccurrenceOptions options) => new(Model, Document.Project.Solution, options, node => Where(node.Span), CancellationToken);
    }
}
