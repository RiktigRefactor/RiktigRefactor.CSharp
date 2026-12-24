using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IntroduceGuardClause;

/// <summary>
/// Introduce Guard Clause: an <c>if</c> without <c>else</c> that is the last statement of a void method body, or of a loop body, is inverted and leaves early with <c>return</c> or <c>continue</c>,
/// and what was its body follows it, one level less nested.
/// </summary>
public static class IntroduceGuardClauseRefactoring
{
    public static Task<RefactoringResult> IntroduceAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Introduce Guard Clause", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => IntroduceInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> IntroduceInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var ifStatement = root.FindToken(position).Parent?.AncestorsAndSelf().OfType<IfStatementSyntax>().FirstOrDefault(candidate => position <= candidate.CloseParenToken.Span.End);
        if (ifStatement is null || ifStatement.Else is not null || ifStatement.Parent is not BlockSyntax block || block.Statements.Last() != ifStatement)
        {
            return Refuse(RefusalCodes.NoGuardForm, "The cursor is not on an `if` without `else` that is the last statement of a block.");
        }

        var exit = FindExit(model, block, cancellationToken);
        if (exit is null)
        {
            return Refuse(RefusalCodes.NoGuardForm, "The block is not the body of a void method, constructor, accessor or local function, or of a loop, so the guard has nowhere to leave to.");
        }

        if (!IsInvertedByPredefinedNegation(model, ifStatement.Condition, cancellationToken))
        {
            return Refuse(RefusalCodes.UnsupportedCondition, "The condition, or what its `!` negates, is not a `bool` itself, so an operator or a conversion decides whether it is true, and inverting it could call another one.");
        }

        if (KeepsVariablesInRepeatedBody(model, block, ifStatement.Statement, cancellationToken))
        {
            return Refuse(RefusalCodes.NonLocalControlFlow, "A `goto` in the body jumps to a label in the block around the `if`, and a lambda or local function captures variables, which each run of the body makes anew, but the block would not.");
        }

        var region = BodyLines(text, ifStatement);
        if (region is null)
        {
            return Refuse(RefusalCodes.UnsupportedLayout, "The body of the `if` shares a line with its braces or the `if`, or the `if` has a directive inside its header or next to its braces.");
        }

        var line = text.Lines.GetLineFromPosition(ifStatement.SpanStart);
        var lineBreak = line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        var ifIndentation = text.ToString(TextSpan.FromBounds(line.Start, ifStatement.SpanStart));
        if (ifIndentation.Trim().Length > 0)
        {
            return Refuse(RefusalCodes.UnsupportedLayout, "The `if` shares its line with other code.");
        }

        if (OtherConfigurations.FindDifference(root, [ifStatement], DescribeRestOfBlock, cancellationToken) is { } difference)
        {
            return RefactoringResult.Refuse(difference);
        }

        var pieces = new List<SourcePiece> { new LiteralPiece("if (") };
        pieces.AddRange(NegatedCondition(documentId, ifStatement.Condition));
        pieces.Add(new LiteralPiece(")" + lineBreak + ifIndentation + "    " + exit + ";" + lineBreak));
        pieces.AddRange(Dedented(documentId, text, root, region.Value, ifIndentation));
        var edit = SourceEdit.Replace(documentId, ifStatement.Span, [.. pieces]);
        var tree = root.SyntaxTree;
        var negation = (ifStatement.Condition as PrefixUnaryExpressionSyntax)?.OperatorToken.Span;
        return await RewriteAndVerify.RunAsync(solution, [edit], (name, _) => name.SyntaxTree == tree && negation is not null && negation.Value.Contains(name.Identifier.Span), new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Variables that a function captures are made when their block is entered, so a `goto` that stays in the block goes on with the same ones.</summary>
    static bool KeepsVariablesInRepeatedBody(SemanticModel model, BlockSyntax block, StatementSyntax body, CancellationToken cancellationToken)
        => body.DescendantNodes().Any(NestedFunctions.IsNestedFunction)
            && body.DescendantNodes().OfType<GotoStatementSyntax>().Any(jump => jump.Expression is IdentifierNameSyntax label
                && model.GetSymbolInfo(label, cancellationToken).Symbol?.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) is { } target
                && block.Contains(target)
                && !body.Contains(target));

    /// <summary>Whether the `if` is the last statement of its block, and where else the block has the names that its body declares, which would be in scope there.</summary>
    static string DescribeRestOfBlock(StatementSyntax ifStatement)
    {
        var declared = ((ifStatement as IfStatementSyntax)?.Statement as BlockSyntax)?.Statements.SelectMany(DeclaredNames).ToHashSet(StringComparer.Ordinal) ?? [];
        var mentions = ifStatement.Parent!.DescendantTokens().Where(token => declared.Contains(token.ValueText) && !ifStatement.Span.Contains(token.Span)).Select(token => token.SpanStart);
        var isLast = ifStatement.Parent is BlockSyntax block && block.Statements.Last() == ifStatement;
        return $"{isLast} {string.Join(' ', mentions)}";
    }

    static IEnumerable<string> DeclaredNames(StatementSyntax statement)
        => statement is LocalFunctionStatementSyntax function
            ? [function.Identifier.ValueText]
            : statement.DescendantNodes().Select(node => node switch
            {
                VariableDeclaratorSyntax variable => variable.Identifier.ValueText,
                SingleVariableDesignationSyntax variable => variable.Identifier.ValueText,
                _ => null,
            }).OfType<string>();

    static string? FindExit(SemanticModel model, BlockSyntax block, CancellationToken cancellationToken)
        => block.Parent switch
        {
            ForStatementSyntax or ForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax => "continue",
            MethodDeclarationSyntax method when model.GetDeclaredSymbol(method, cancellationToken) is { } symbol && ReturnsNothing(symbol) => HasYield(method) ? null : "return",
            LocalFunctionStatementSyntax local when model.GetDeclaredSymbol(local, cancellationToken) is { } symbol && ReturnsNothing(symbol) => HasYield(local) ? null : "return",
            ConstructorDeclarationSyntax => "return",
            _ => null,
        };

    static bool ReturnsNothing(IMethodSymbol method)
        => method.ReturnsVoid || (method.IsAsync && method.ReturnType is INamedTypeSymbol { Name: "Task" or "ValueTask", IsGenericType: false });

    static bool HasYield(SyntaxNode function)
        => function.DescendantNodes(node => node == function || node is not (LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)).OfType<YieldStatementSyntax>().Any();

    /// <summary>The lines of the body of the `if`, between its braces, or null if the layout is not one this refactoring can rewrite.</summary>
    static TextSpan? BodyLines(SourceText text, IfStatementSyntax ifStatement)
    {
        var tokensBetween = ifStatement.DescendantTokens().Where(token => token.SpanStart < ifStatement.Statement.SpanStart).ToList();
        if (tokensBetween.Any(token => HasDirective(token.LeadingTrivia) || HasDirective(token.TrailingTrivia)) || ifStatement.Statement is not BlockSyntax body || body.Statements.Count == 0)
        {
            return null;
        }

        var openLine = text.Lines.GetLineFromPosition(body.OpenBraceToken.SpanStart);
        var closeLine = text.Lines.GetLineFromPosition(body.CloseBraceToken.SpanStart);
        var ifLine = text.Lines.GetLineFromPosition(ifStatement.SpanStart);
        var braceAloneOnOpenLine = text.ToString(TextSpan.FromBounds(openLine.Start, body.OpenBraceToken.SpanStart)).Trim().Length == 0 && body.OpenBraceToken.GetNextToken().SpanStart > openLine.End && body.OpenBraceToken.TrailingTrivia.All(trivia => trivia.Span.End <= openLine.EndIncludingLineBreak);
        var braceAloneOnCloseLine = text.ToString(TextSpan.FromBounds(closeLine.Start, body.CloseBraceToken.SpanStart)).Trim().Length == 0;
        if (!braceAloneOnOpenLine || !braceAloneOnCloseLine || openLine.LineNumber == ifLine.LineNumber || HasDirective(body.OpenBraceToken.LeadingTrivia) || HasDirective(body.CloseBraceToken.TrailingTrivia))
        {
            return null;
        }

        var first = text.Lines[openLine.LineNumber + 1];
        var last = text.Lines[closeLine.LineNumber - 1];
        return last.LineNumber < first.LineNumber ? null : TextSpan.FromBounds(first.Start, last.End);
    }

    static bool HasDirective(SyntaxTriviaList trivia) => trivia.Any(item => item.IsDirective);

    /// <summary>A type can define `!`, `true` and a conversion to `bool` that disagree, so only the `!` of `bool` is known to give the opposite.</summary>
    static bool IsInvertedByPredefinedNegation(SemanticModel model, ExpressionSyntax condition, CancellationToken cancellationToken)
    {
        var negated = condition is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation ? negation.Operand : condition;
        return IsBool(model, condition, cancellationToken) && IsBool(model, negated, cancellationToken);
    }

    static bool IsBool(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
        => model.GetTypeInfo(expression, cancellationToken) is { Type.SpecialType: SpecialType.System_Boolean, ConvertedType.SpecialType: SpecialType.System_Boolean };

    /// <summary>`!x` becomes `x`, a simple condition gets a `!`, and any other gets `!(...)`; comparisons are not inverted.</summary>
    static IEnumerable<SourcePiece> NegatedCondition(DocumentId documentId, ExpressionSyntax condition)
    {
        if (condition is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation)
        {
            return [new CopyPiece(documentId, negation.Operand.Span)];
        }

        var isSimple = condition is IdentifierNameSyntax or InvocationExpressionSyntax or MemberAccessExpressionSyntax or ParenthesizedExpressionSyntax or ElementAccessExpressionSyntax or ThisExpressionSyntax;
        return isSimple
            ? [new LiteralPiece("!"), new CopyPiece(documentId, condition.Span)]
            : [new LiteralPiece("!("), new CopyPiece(documentId, condition.Span), new LiteralPiece(")")];
    }

    /// <summary>Copies each line of the body without one level of indentation, except lines that start inside a multi-line token or comment, whose text is not ours to change.</summary>
    static IEnumerable<SourcePiece> Dedented(DocumentId documentId, SourceText text, SyntaxNode root, TextSpan region, string ifIndentation)
    {
        var firstLine = text.Lines.GetLineFromPosition(region.Start);
        var bodyIndentation = LeadingWhitespace(text.ToString(firstLine.Span));
        var extra = bodyIndentation.StartsWith(ifIndentation, StringComparison.Ordinal) ? bodyIndentation[ifIndentation.Length..] : string.Empty;
        var protectedSpans = MultiLineSpans(root).ToList();
        for (var number = firstLine.LineNumber; number <= text.Lines.GetLineFromPosition(region.End).LineNumber; number++)
        {
            var line = text.Lines[number];
            var isLast = line.End >= region.End;
            var end = isLast ? region.End : line.EndIncludingLineBreak;
            var canDedent = extra.Length > 0 && text.ToString(line.Span).StartsWith(ifIndentation + extra, StringComparison.Ordinal) && !protectedSpans.Any(span => span.Start < line.Start && line.Start < span.End);
            var start = canDedent ? line.Start + ifIndentation.Length + extra.Length : line.Start;
            if (canDedent)
            {
                yield return new LiteralPiece(ifIndentation);
            }

            if (end > start)
            {
                yield return new CopyPiece(documentId, TextSpan.FromBounds(start, end));
            }
        }
    }

    static IEnumerable<TextSpan> MultiLineSpans(SyntaxNode root)
    {
        foreach (var token in root.DescendantTokens())
        {
            if (token.Text.Contains('\n'))
            {
                yield return token.Span;
            }

            foreach (var trivia in token.GetAllTrivia().Where(trivia => trivia.ToString().Contains('\n') && !trivia.IsKind(SyntaxKind.EndOfLineTrivia)))
            {
                yield return trivia.Span;
            }
        }
    }

    static string LeadingWhitespace(string line) => line[..(line.Length - line.TrimStart().Length)];
}
