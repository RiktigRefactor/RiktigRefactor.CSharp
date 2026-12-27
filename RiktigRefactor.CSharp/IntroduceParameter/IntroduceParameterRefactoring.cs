using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IntroduceParameter;

/// <summary>
/// Introduce Parameter: turns an expression in a function's body into a parameter, and passes the expression at every call, or gives it to the parameter as its default value.
/// The expression is a constant, or the function evaluates it once in each call before everything else it does, which is what its evaluation as the last argument does (<see cref="IntroducedExpression"/>).
/// </summary>
public static class IntroduceParameterRefactoring
{
    public const string Anchor = "introduce-parameter-new-parameter";

    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0111"] = RefusalCodes.ConflictingDeclaration,
        ["CS0100"] = RefusalCodes.NameCollision,
        ["CS0128"] = RefusalCodes.NameCollision,
        ["CS0136"] = RefusalCodes.NameCollision,
        ["CS0122"] = RefusalCodes.Inaccessible,
    };

    public static async Task<RefactoringResult> IntroduceAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        string newName,
        bool useDefaultValue = false,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Introduce Parameter", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => IntroduceInOneCopyAsync(separated, copies[0], new Request(selectedSpan, newName, useDefaultValue, allowCallerInfoChanges), cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> IntroduceInOneCopyAsync(Solution solution, DocumentId documentId, Request request, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, request.Selection);
        if (!NewNameLookups.IsPlainIdentifier(request.NewName))
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidIdentifier, $"`{request.NewName}` is not a valid identifier, or is a keyword.", location);
        }

        if (ExpressionAt(root, request.Selection) is not { } selected)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The selection is not exactly one expression.", location, "Select a complete expression.");
        }

        var (expression, problem) = await IntroducedExpression.FindAsync(new Selection(solution, model, selected, location), request.NewName, request.UseDefaultValue, cancellationToken).ConfigureAwait(false);
        if (expression is null)
        {
            return RefactoringResult.Refuse(problem!);
        }

        var (references, referenceProblem) = await FunctionReferences.FindAsync(ReorderedFunction.Create(solution, expression.Function), cancellationToken).ConfigureAwait(false);
        if (referenceProblem is not null)
        {
            return RefactoringResult.Refuse(referenceProblem);
        }

        var edits = new List<SourceEdit>();
        if (WriteParameter(document.Id, expression, request) is not { } parameter || WriteUse(text, document.Id, expression, request.NewName) is not { } use)
        {
            return RefactoringResult.Refuse(RefusalCodes.UnsupportedLayout, "Other code or a directive is on the line of the declaration that the parameter replaces, or in the parameter list.", location);
        }

        edits.Add(parameter);
        edits.Add(use);
        if (!request.UseDefaultValue)
        {
            var arguments = references!.Calls.Select(call => IntroducedArgument.Write(call, expression, request.NewName, cancellationToken)).ToList();
            if (arguments.Exists(argument => argument.Problem is not null))
            {
                return RefactoringResult.Refuse(arguments.Select(argument => argument.Problem).OfType<RefusalReason>());
            }

            edits.AddRange(arguments.Select(argument => argument.Edit!));
        }

        var checks = new FurtherChecks(
            new IntroducedParameterCheck(expression).FindProblemAsync,
            (_, _) => Task.FromResult<IReadOnlyList<CallerInfoChange>>([]));
        TextSpan[] deleted = [expression.Selected.Span, .. expression.ReplacedDeclaration is { } declaration ? [declaration.Span] : Array.Empty<TextSpan>()];
        var result = await RewriteAndVerify.RunAsync(
            solution,
            edits,
            [],
            (name, _) => name.SyntaxTree == model.SyntaxTree && deleted.Any(span => span.Contains(name.Span)),
            expression.ReplacedLocal is { } local ? [(local, Anchor)] : [],
            RefusalCodesForErrors,
            request.AllowCallerInfoChanges,
            [],
            checks,
            cancellationToken).ConfigureAwait(false);
        return result
            .WithWarnings(FrameworkUse.FindWarnings(expression.Function))
            .WithWarnings(OutsideVisibility.FindWarnings([expression.Function], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }

    static ExpressionSyntax? ExpressionAt(SyntaxNode root, TextSpan span)
        => root.FullSpan.Contains(span) ? root.DescendantNodesAndSelf(node => node.Span.Contains(span)).OfType<ExpressionSyntax>().FirstOrDefault(node => node.Span == span) : null;

    static SourceEdit? WriteParameter(DocumentId document, IntroducedExpression expression, Request request)
    {
        var list = expression.ParameterList;
        if (list.ContainsDirectives)
        {
            return null;
        }

        var position = list.OpenParenToken.Span.End;
        var isMaybeNull = expression.Type is { IsReferenceType: true, NullableAnnotation: NullableAnnotation.Annotated };
        var type = isMaybeNull ? expression.Type.WithNullableAnnotation(NullableAnnotation.NotAnnotated) : expression.Type;
        SourcePiece[] pieces =
        [
            new TypePiece(type.ToMinimalDisplayString(expression.Model, position, ExtractedCodeText.TypeFormat), type),
            new LiteralPiece(isMaybeNull ? "? " : " "),
            new DeclarationPiece(request.NewName, Anchor),
            .. request.UseDefaultValue ? [new LiteralPiece(" = " + expression.Selected)] : Array.Empty<SourcePiece>(),
        ];
        var ordinal = expression.Ordinal;
        return list.Parameters.Count == 0 ? SourceEdit.Insert(document, position, pieces)
            : ordinal == 0 ? SourceEdit.Insert(document, list.Parameters[0].SpanStart, [.. pieces, new LiteralPiece(", ")])
            : SourceEdit.Insert(document, list.Parameters[ordinal - 1].Span.End, [new LiteralPiece(IntroducedArgument.Separator(list.Parameters[ordinal - 1], list.Parameters.Count > 1)), .. pieces]);
    }

    /// <summary>The name in place of the expression, or nothing in place of the declaration that has it as its value.</summary>
    static SourceEdit? WriteUse(SourceText text, DocumentId document, IntroducedExpression expression, string newName)
    {
        if (expression.ReplacedDeclaration is not { } declaration)
        {
            var span = expression.Selected.Span;
            var before = span.Start > 0 && IsIdentifierCharacter(text[span.Start - 1]) ? " " : string.Empty;
            var after = span.End < text.Length && IsIdentifierCharacter(text[span.End]) ? " " : string.Empty;
            return SourceEdit.Replace(document, span, new LiteralPiece(before), new NamePiece(newName, new BindsToDeclaration(Anchor)), new LiteralPiece(after));
        }

        var (first, last) = (text.Lines.GetLineFromPosition(declaration.SpanStart), text.Lines.GetLineFromPosition(declaration.Span.End));
        var isAlone = text.ToString(TextSpan.FromBounds(first.Start, declaration.SpanStart)).Trim().Length == 0
            && text.ToString(TextSpan.FromBounds(declaration.Span.End, last.End)).Trim().Length == 0
            && !declaration.ContainsDirectives;
        return isAlone ? SourceEdit.Delete(document, TextSpan.FromBounds(first.Start, last.EndIncludingLineBreak)) : null;
    }

    static bool IsIdentifierCharacter(char character) => char.IsLetterOrDigit(character) || character == '_';

    record Request(TextSpan Selection, string NewName, bool UseDefaultValue, bool AllowCallerInfoChanges);
}
