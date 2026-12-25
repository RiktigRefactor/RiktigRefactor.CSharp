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
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Extract Variable", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => ExtractInOneProjectAsync(oneProject, copy, selectedSpan, newName, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ExtractInOneProjectAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string newName, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, selectedSpan);

        if (!NewNameLookups.IsPlainIdentifier(newName))
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidIdentifier, $"`{newName}` is not a valid identifier, or is a keyword.", location);
        }

        var expression = root.DescendantNodesAndSelf(node => node.Span.Contains(selectedSpan)).OfType<ExpressionSyntax>().FirstOrDefault(node => node.Span == selectedSpan);
        if (expression is null)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The selection is not exactly one expression.", location, "Select a complete expression.");
        }

        if ((FindProblemWithValue(model, expression, location) ?? FindProblemWithUse(model, expression, location)) is { } valueProblem)
        {
            return RefactoringResult.Refuse(valueProblem);
        }

        var placement = PlacementChecks.FindPlacement(model, expression, location);
        if (placement.Problem is { } placementProblem)
        {
            return RefactoringResult.Refuse(placementProblem);
        }

        if (PlacementChecks.FindCodeThatMaySkip(model, expression, location) is { } skipping)
        {
            return RefactoringResult.Refuse(skipping);
        }

        var statement = placement.Statement!;
        if (PlacementChecks.FindOrderProblem(model, new OperationEffects(model, document.Project.Solution, cancellationToken), expression, expression, statement, location) is { } orderProblem)
        {
            return RefactoringResult.Refuse(orderProblem);
        }

        if (ConfigurationDependentCode.FindInMember(expression, document.Project.Solution) is { } configurationProblem)
        {
            return RefactoringResult.Refuse(configurationProblem);
        }

        var line = text.Lines.GetLineFromPosition(statement.SpanStart);
        var indentation = text.ToString(TextSpan.FromBounds(line.Start, statement.SpanStart));
        if (indentation.Trim().Length > 0)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The statement shares its line with other code, so there is no line to put the new variable on.", location);
        }

        var lineBreak = line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        var spaceBefore = selectedSpan.Start > 0 && IsIdentifierCharacter(text[selectedSpan.Start - 1]) ? " " : string.Empty;
        var declaration = new SourcePiece[]
        {
            new TypePiece("var", TypeOfVar(model, expression, cancellationToken)),
            new LiteralPiece(" "),
            new DeclarationPiece(newName, Anchor),
            new LiteralPiece(" = "),
            new CopyPiece(documentId, selectedSpan),
            new LiteralPiece(";" + lineBreak + indentation),
        };
        var use = new NamePiece(newName, new BindsToDeclaration(Anchor));
        var edits = new List<SourceEdit>();
        if (selectedSpan.Start == statement.SpanStart)
        {
            edits.Add(SourceEdit.Replace(documentId, selectedSpan, [.. declaration, use]));
        }
        else
        {
            edits.Add(SourceEdit.Insert(documentId, statement.SpanStart, declaration));
            edits.Add(SourceEdit.Replace(documentId, selectedSpan, new LiteralPiece(spaceBefore), use));
        }

        return await RewriteAndVerify.RunAsync(solution, edits, (_, _) => false, new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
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

    static RefusalReason? FindProblemWithUse(SemanticModel model, ExpressionSyntax expression, FileRange location)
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

    static RefusalReason? FindProblemWithValue(SemanticModel model, ExpressionSyntax expression, FileRange location)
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
}
