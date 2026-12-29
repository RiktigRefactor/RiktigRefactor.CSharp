using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractConstant;

/// <summary>
/// Extract Constant: moves a selected number, string, character or boolean literal to a new private <c>const</c> field, or a collection of constants that is only read to a <c>static readonly</c> one, as the first member of the innermost type that holds every occurrence, and writes the constant's name in its place.
/// The caller may name further occurrences of the same literal, in the same file, to replace too.
/// </summary>
public static class ExtractConstantRefactoring
{
    const string Anchor = "extract-constant-new-field";

    public static Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        TextSpan selectedSpan,
        string newName,
        IReadOnlyList<TextSpan>? additionalOccurrences = null,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Extract Constant", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => ExtractInOneProjectAsync(oneProject, copy, selectedSpan, newName, additionalOccurrences, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ExtractInOneProjectAsync(Solution solution, DocumentId documentId, TextSpan selectedSpan, string newName, IReadOnlyList<TextSpan>? additionalOccurrences, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        FileRange Where(TextSpan span) => Ranges.FromSpan(document.FilePath ?? document.Name, text, span);

        if (!NewNameLookups.IsPlainIdentifier(newName))
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidIdentifier, $"`{newName}` is not a valid identifier, or is a keyword.", Where(selectedSpan));
        }

        var spans = new List<TextSpan> { selectedSpan };
        spans.AddRange(additionalOccurrences ?? []);
        var occurrences = new List<ExpressionSyntax>();
        foreach (var span in spans)
        {
            var found = FindLiteral(root, model, span, cancellationToken);
            if (found.Problem is { } problem)
            {
                return RefactoringResult.Refuse(problem with { Location = Where(span) });
            }

            occurrences.Add(found.Literal!);
        }

        var type = model.GetTypeInfo(occurrences[0], cancellationToken).Type!;
        var sameAsSelection = occurrences.Skip(1).FirstOrDefault(other => other.ToString() != occurrences[0].ToString() || !SymbolEqualityComparer.Default.Equals(model.GetTypeInfo(other, cancellationToken).Type, type));
        if (sameAsSelection is not null)
        {
            return RefactoringResult.Refuse(RefusalCodes.OccurrenceDiffers, "An additional occurrence is not written the same as the selection, or has another type.", Where(sameAsSelection.Span));
        }

        if (spans.Distinct().Count() != spans.Count)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidSelection, "The same occurrence is named twice.", Where(selectedSpan));
        }

        var containing = InnermostTypeHoldingEvery(occurrences);
        if (containing is null or InterfaceDeclarationSyntax || containing.OpenBraceToken.IsKind(SyntaxKind.None))
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidTarget, "No class, struct or record with a body holds every occurrence.", Where(selectedSpan));
        }

        var isCollection = CollectionLiteral.IsWrittenLikeOne(occurrences[0]);
        if (isCollection && FindProblemWithField(containing, model, document.Project.Solution, cancellationToken) is { } initialization)
        {
            return RefactoringResult.Refuse(initialization with { Location = Where(selectedSpan) });
        }

        if (await NewNameLookups.FindAsync(solution, newName, cancellationToken).ConfigureAwait(false) is { } lookup)
        {
            return RefactoringResult.Refuse(lookup);
        }

        var layout = new Reindentation(await CursorContext.ReadAsync(solution, documentId, selectedSpan.Start, cancellationToken).ConfigureAwait(false));
        SourcePiece[] declaration = isCollection
            ? [new LiteralPiece("private static readonly "), new TypePiece(type.ToMinimalDisplayString(model, containing.OpenBraceToken.Span.End, ExtractedCodeText.TypeFormat), type)]
            : [new LiteralPiece("private const " + KeywordFor(type))];
        var edits = new List<SourceEdit> { InsertField(text, documentId, containing, declaration, newName, selectedSpan, layout) };
        var use = new NamePiece(newName, new BindsToDeclaration(Anchor));
        foreach (var occurrence in occurrences)
        {
            var needsSpace = ComesRightAfterWord(occurrence, text);
            edits.Add(SourceEdit.Replace(documentId, occurrence.Span, needsSpace ? [new LiteralPiece(" "), use] : [use]));
        }

        return await RewriteAndVerify.RunAsync(solution, edits, (name, _) => name.SyntaxTree == root.SyntaxTree && occurrences.Skip(1).Any(other => other.Span.Contains(name.Span)), new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }

    private static bool ComesRightAfterWord(ExpressionSyntax occurrence, SourceText text) => occurrence.SpanStart > 0 && (char.IsLetterOrDigit(text[occurrence.SpanStart - 1]) || text[occurrence.SpanStart - 1] == '_');

    /// <summary>
    /// A constant needs no initialization, but reading a <c>static readonly</c> field runs every static initializer of its type, and its static constructor, which might not have run then.
    /// The field comes first, but in a type with several parts that is not for all of them.
    /// </summary>
    static RefusalReason? FindProblemWithField(TypeDeclarationSyntax containing, SemanticModel model, Solution solution, CancellationToken cancellationToken)
    {
        var type = model.GetDeclaredSymbol(containing, cancellationToken)!;
        if (type.DeclaringSyntaxReferences.Any(part => ConfigurationDependentCode.IsIn(part.SyntaxTree, solution, cancellationToken)))
        {
            return new RefusalReason(RefusalCodes.PreprocessorRegion, $"A file of `{containing.Identifier.Text}` has code that another configuration may compile differently, so the type could have a static initializer there, which reading the new field would run.", null, null);
        }

        return StaticInitialization.FindNonConstant(type, null, model.Compilation, cancellationToken, (value, valueModel) => CollectionLiteral.IsHarmlessInitializer(value, valueModel, cancellationToken)) is null
            ? null
            : new RefusalReason(RefusalCodes.InitializationOrder, $"`{containing.Identifier.Text}` has a static constructor or a static initializer that is not a constant, and reading the new field could run it at another time.", null, null);
    }

    static SourceEdit InsertField(SourceText text, DocumentId documentId, TypeDeclarationSyntax containing, SourcePiece[] declaration, string newName, TextSpan selectedSpan, Reindentation layout)
    {
        var typeLine = text.Lines.GetLineFromPosition(containing.SpanStart);
        var lineBreak = typeLine.EndIncludingLineBreak == typeLine.End ? "\n" : text.ToString(TextSpan.FromBounds(typeLine.End, typeLine.EndIncludingLineBreak));
        var indentation = FirstMemberIndentation(text, containing) ?? LineIndentation(text, typeLine) + "    ";
        return SourceEdit.Insert(
            documentId,
            containing.OpenBraceToken.Span.End,
            [new LiteralPiece(lineBreak + indentation), .. declaration, new LiteralPiece(" "), new DeclarationPiece(newName, Anchor), new LiteralPiece(" = "), .. ValueAt(indentation), new LiteralPiece(";")]);

        // The lines after the first are indented like the line that the literal starts in.
        IEnumerable<SourcePiece> ValueAt(string to)
        {
            var firstLine = text.Lines.GetLineFromPosition(selectedSpan.Start);
            return firstLine.EndIncludingLineBreak >= selectedSpan.End
                ? [new CopyPiece(documentId, selectedSpan)]
                : [new CopyPiece(documentId, TextSpan.FromBounds(selectedSpan.Start, firstLine.EndIncludingLineBreak)), .. layout.MovedTo(TextSpan.FromBounds(firstLine.EndIncludingLineBreak, selectedSpan.End), layout.IndentationAt(selectedSpan.Start), to)];
        }
    }

    static string? FirstMemberIndentation(SourceText text, TypeDeclarationSyntax containing)
    {
        if (containing.Members.Count == 0)
        {
            return null;
        }

        var first = containing.Members[0];
        var line = text.Lines.GetLineFromPosition(first.SpanStart);
        var before = text.ToString(TextSpan.FromBounds(line.Start, first.SpanStart));
        return before.Trim().Length == 0 ? before : null;
    }

    static string LineIndentation(SourceText text, TextLine line)
    {
        var lineText = text.ToString(line.Span);
        return lineText[..(lineText.Length - lineText.TrimStart().Length)];
    }

    static TypeDeclarationSyntax? InnermostTypeHoldingEvery(IReadOnlyList<ExpressionSyntax> occurrences)
    {
        var common = occurrences[0].Ancestors().OfType<TypeDeclarationSyntax>().ToList();
        foreach (var occurrence in occurrences.Skip(1))
        {
            var other = occurrence.Ancestors().OfType<TypeDeclarationSyntax>().ToHashSet();
            common = [.. common.Where(other.Contains)];
        }

        return common.FirstOrDefault();
    }

    static string KeywordFor(ITypeSymbol type) => type.SpecialType switch
    {
        SpecialType.System_Int32 => "int",
        SpecialType.System_UInt32 => "uint",
        SpecialType.System_Int64 => "long",
        SpecialType.System_UInt64 => "ulong",
        SpecialType.System_Single => "float",
        SpecialType.System_Double => "double",
        SpecialType.System_Decimal => "decimal",
        SpecialType.System_Char => "char",
        SpecialType.System_String => "string",
        SpecialType.System_Boolean => "bool",
        _ => throw new InvalidOperationException($"Unexpected literal type {type}."),
    };

    static bool IsSupportedType(ITypeSymbol? type) => type?.SpecialType is
        SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
        or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal
        or SpecialType.System_Char or SpecialType.System_String or SpecialType.System_Boolean;

    static Found FindLiteral(SyntaxNode root, SemanticModel model, TextSpan span, CancellationToken cancellationToken)
    {
        static Found Refuse(string code, string message) => new(null, new RefusalReason(code, message, null, null));
        var expression = root.DescendantNodesAndSelf(node => node.Span.Contains(span)).OfType<ExpressionSyntax>().FirstOrDefault(node => node.Span == span);
        var isLiteral = expression is LiteralExpressionSyntax { RawKind: not ((int)SyntaxKind.NullLiteralExpression or (int)SyntaxKind.DefaultLiteralExpression) }
            or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } };
        if (expression is not null && CollectionLiteral.IsWrittenLikeOne(expression))
        {
            return CollectionLiteral.FindProblemWithValue(expression, model, cancellationToken) is { } problem ? Refuse(RefusalCodes.InvalidSelection, problem)
                : CollectionLiteral.IsOnlyRead(expression, model, cancellationToken) ? new Found(expression, null)
                : Refuse(RefusalCodes.MutableLiteralMayEscape, "Each run makes a collection of its own here, and this use could change it or keep it, so it can't be one object. Only reading an element, a count, or whether it has an element is accepted.");
        }

        if (expression is null || !isLiteral)
        {
            return Refuse(RefusalCodes.InvalidSelection, "The selection is not exactly one number, string, character or boolean literal, or a collection of constants.");
        }

        if (!IsSupportedType(model.GetTypeInfo(expression, cancellationToken).Type))
        {
            return Refuse(RefusalCodes.InvalidSelection, "The literal does not have a type that a constant can have, such as a UTF-8 string literal.");
        }

        if (expression.Parent is ExpressionSyntax parent && model.GetConstantValue(parent, cancellationToken).HasValue)
        {
            return Refuse(RefusalCodes.LiteralInConstantExpression, "The literal is part of a larger constant expression, which the compiler computes once.");
        }

        return new Found(expression, null);
    }

    record Found(ExpressionSyntax? Literal, RefusalReason? Problem);
}
