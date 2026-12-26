using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.SimplifyConstantCondition;

/// <summary>Writes the branch that runs in place of an <c>if</c>, or of an <c>else if</c> clause of a chain.</summary>
/// <param name="branch">The statement that runs, or null when none does.</param>
public class BranchInPlaceOfIf(CursorContext context, IfStatementSyntax ifStatement, StatementSyntax? branch)
{
    readonly DocumentId _document = context.Document.Id;

    /// <summary>The clause that holds the `if`, when it is an `else if`.</summary>
    readonly ElseClauseSyntax? _elseIf = ifStatement.Parent as ElseClauseSyntax;

    /// <summary>Statements of a block can take the place of the `if` without its braces only where several statements can stand.</summary>
    readonly bool _isInList = ifStatement.Parent is BlockSyntax or SwitchSectionSyntax or GlobalStatementSyntax;

    /// <summary>Gets the code that something else takes the place of.</summary>
    public TextSpan Replaced => IsClauseRemoved ? TextSpan.FromBounds(ifStatement.Parent!.GetFirstToken().GetPreviousToken().Span.End, ifStatement.Span.End) : ifStatement.Span;

    /// <summary>Gets a value indicating whether no top-level statement would be left, so that the program would begin somewhere else, or not compile.</summary>
    public bool LeavesNoTopLevelStatement => LeavesNothing && ifStatement.Parent is GlobalStatementSyntax global && global.Parent!.ChildNodes().OfType<GlobalStatementSyntax>().Count() == 1;

    /// <summary>Gets a position in the same member that the change does not delete.</summary>
    public int PositionThatStays
    {
        get
        {
            var before = context.Root.FindToken(Replaced.Start).GetPreviousToken();
            var isSameMember = !before.IsKind(SyntaxKind.None) && (ifStatement.Parent is GlobalStatementSyntax || ifStatement.Ancestors().OfType<MemberDeclarationSyntax>().First().Span.Contains(before.Span));
            return isSameMember ? before.SpanStart : branch?.GetFirstToken().SpanStart ?? ifStatement.GetLastToken().GetNextToken().SpanStart;
        }
    }

    bool IsClauseRemoved => this._elseIf is not null && branch is null;

    /// <summary>True if the statements of the branch can go without the braces: nothing that they declare gets a larger scope, or lives longer.</summary>
    bool LosesBraces => this._isInList && branch is BlockSyntax block && !block.Statements.Any(DeclaresInItsBlock);

    /// <summary>The scope of what the branch declares was the branch; without the `if`, it would be the block around it, also after a label.</summary>
    bool GetsBraces => (this._isInList || ifStatement.Parent is LabeledStatementSyntax) && branch is not (null or BlockSyntax) && DeclaresInItsBlock(branch);

    bool LeavesNothing => branch is null || (LosesBraces && ((BlockSyntax)branch).Statements.Count == 0);

    /// <summary>True if no other code follows the `if` on its last line.</summary>
    bool IsLastOnItsLine
    {
        get
        {
            var next = ifStatement.GetLastToken().GetNextToken(includeZeroWidth: true);
            return next.IsKind(SyntaxKind.EndOfFileToken) || ifStatement.GetTrailingTrivia().Concat(next.LeadingTrivia).Any(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));
        }
    }

    public IReadOnlyList<SourceEdit> Edits()
    {
        if (IsClauseRemoved)
        {
            var before = ifStatement.Parent!.GetFirstToken().GetPreviousToken();
            return [SourceEdit.Delete(this._document, TextSpan.FromBounds(EndWithComment(before), ifStatement.Span.End))];
        }

        if (this._elseIf is not null)
        {
            return [SourceEdit.Delete(this._document, TextSpan.FromBounds(this._elseIf.ElseKeyword.Span.End, branch!.GetFirstToken().GetPreviousToken().Span.End)), .. DeleteAfter(branch.GetLastToken())];
        }

        if (LeavesNothing)
        {
            return this._isInList
                ? [SourceEdit.Delete(this._document, StatementDeletion.LinesOf(context.Text, ifStatement) ?? ifStatement.Span)]
                : [SourceEdit.Replace(this._document, ifStatement.Span, new LiteralPiece("{ }"))];
        }

        return LosesBraces ? Unwrapped((BlockSyntax)branch!) : Hoisted(branch!);
    }

    public SyntaxNode ExpectedRoot()
    {
        if (IsClauseRemoved)
        {
            var outer = (IfStatementSyntax)this._elseIf!.Parent!;
            return context.Root.ReplaceNode(outer, outer.WithElse(null));
        }

        IReadOnlyList<StatementSyntax> statements =
            LeavesNothing ? this._isInList ? [] : [SyntaxFactory.Block()]
            : LosesBraces ? ((BlockSyntax)branch!).Statements
            : [GetsBraces ? SyntaxFactory.Block(branch!) : branch!];
        if (ifStatement.Parent is GlobalStatementSyntax global)
        {
            return context.Root.ReplaceNode(global, statements.Select(SyntaxFactory.GlobalStatement));
        }

        return this._isInList ? context.Root.ReplaceNode(ifStatement, statements) : context.Root.ReplaceNode(ifStatement, statements[0]);
    }

    /// <summary>A block, or a statement that is not one, takes the place of the `if` as it is, or gets braces around it.</summary>
    IReadOnlyList<SourceEdit> Hoisted(StatementSyntax statement)
    {
        var layout = new Reindentation(context);
        var indentation = layout.IndentationAt(ifStatement.SpanStart);
        var lineBreak = layout.LineBreakAt(ifStatement.SpanStart);
        var newIndentation = GetsBraces ? indentation + layout.LevelIn(ifStatement) : indentation;
        return
        [
            SourceEdit.Replace(this._document, TextSpan.FromBounds(ifStatement.SpanStart, statement.SpanStart), new LiteralPiece(GetsBraces ? $"{{{lineBreak}{newIndentation}" : string.Empty)),
            .. layout.ReindentInPlace(statement.Span, layout.IndentationAt(statement.SpanStart), newIndentation),
            .. GetsBraces ? [SourceEdit.Insert(this._document, EndWithComment(statement.GetLastToken()), new LiteralPiece($"{lineBreak}{indentation}}}"))] : Array.Empty<SourceEdit>(),
            .. DeleteAfter(statement.GetLastToken()),
        ];
    }

    /// <summary>What is between the braces, with its comments, takes the place of the `if`.</summary>
    IReadOnlyList<SourceEdit> Unwrapped(BlockSyntax block)
    {
        var layout = new Reindentation(context);
        var firstComment = block.OpenBraceToken.TrailingTrivia.Concat(block.Statements[0].GetLeadingTrivia()).Where(Comments.IsComment).Select(comment => (int?)comment.SpanStart).FirstOrDefault();
        var start = firstComment ?? block.Statements[0].SpanStart;
        var commentsAtEnd = block.Statements[^1].GetTrailingTrivia().Concat(block.CloseBraceToken.LeadingTrivia).Where(Comments.IsComment).ToList();
        var end = commentsAtEnd.Count == 0 || !IsLastOnItsLine ? block.Statements[^1].Span.End : commentsAtEnd[^1].Span.End;
        return
        [
            SourceEdit.Delete(this._document, TextSpan.FromBounds(ifStatement.SpanStart, start)),
            .. layout.ReindentInPlace(TextSpan.FromBounds(start, end), layout.IndentationAt(block.Statements[0].SpanStart), layout.IndentationAt(ifStatement.SpanStart)),
            SourceEdit.Delete(this._document, TextSpan.FromBounds(end, ifStatement.Span.End)),
        ];
    }

    /// <summary>Deletes what comes after the branch, up to the end of the `if`.</summary>
    IEnumerable<SourceEdit> DeleteAfter(SyntaxToken last)
        => last.Span.End == ifStatement.Span.End ? [] : [SourceEdit.Delete(this._document, TextSpan.FromBounds(EndWithComment(last), ifStatement.Span.End))];

    /// <summary>The end of the token, or of the comment after it on its line, when the change leaves nothing else on that line.</summary>
    int EndWithComment(SyntaxToken token)
    {
        var comment = token.TrailingTrivia.LastOrDefault(Comments.IsComment);
        return comment == default || !IsLastOnItsLine ? token.Span.End : comment.Span.End;
    }

    /// <summary>
    /// True if the statement declares something whose scope is the block that the statement is in: a variable, a local function or a label.
    /// A variable that it declares in an expression, such as `out var x`, counts wherever it is, which only keeps braces that could go.
    /// </summary>
    static bool DeclaresInItsBlock(StatementSyntax statement)
        => statement is LocalDeclarationStatementSyntax or LocalFunctionStatementSyntax or LabeledStatementSyntax
            || statement.DescendantNodes(node => node is not (BlockSyntax or AnonymousFunctionExpressionSyntax)).Any(node => node is SingleVariableDesignationSyntax);
}
