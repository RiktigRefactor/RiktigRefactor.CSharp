using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.IntroduceGuardClause;

/// <summary>
/// The forms of Introduce Guard Clause for an <c>if</c> next to code that already leaves:
/// <list type="bullet">
/// <item>the statement after an <c>if</c> without <c>else</c> leaves, and the guard gets a copy of it;</item>
/// <item>the body leaves, so what the <c>else</c> holds can follow the <c>if</c>;</item>
/// <item>only the <c>else</c> leaves, so the two are swapped, and what was the body follows the <c>if</c>.</item>
/// </list>
/// </summary>
public class BranchBecomesGuard
{
    readonly CursorContext _context;
    readonly IfStatementSyntax _if;
    readonly StatementList _list;
    readonly Reindentation _layout;
    readonly CancellationToken _cancellationToken;

    /// <summary>The statement after an `if` without `else`, which leaves.</summary>
    readonly StatementSyntax? _next;

    /// <summary>True when the body does not leave, so that the condition is inverted.</summary>
    readonly bool _isInverted;

    BranchBecomesGuard(CursorContext context, IfStatementSyntax ifStatement, StatementList list, bool isInverted, StatementSyntax? next, CancellationToken cancellationToken)
    {
        this._context = context;
        this._if = ifStatement;
        this._list = list;
        this._layout = new Reindentation(context);
        this._isInverted = isInverted;
        this._next = next;
        this._cancellationToken = cancellationToken;
    }

    /// <summary>The branch whose code follows the `if` after the change.</summary>
    StatementSyntax Unnested => this._isInverted ? this._if.Statement : this._if.Else!.Statement;

    /// <summary>Finds the form that the `if` has, or null when it has none of these.</summary>
    public static BranchBecomesGuard? Find(CursorContext context, IfStatementSyntax ifStatement, CancellationToken cancellationToken)
    {
        if (IfChain.IsElseIf(ifStatement) || StatementList.Around(ifStatement) is not { } list)
        {
            return null;
        }

        var bodyLeaves = Leaves(context.Model, ifStatement.Statement);
        if (ifStatement.Else is not { } otherwise)
        {
            return !bodyLeaves && list.Next(ifStatement) is { } next && IsJump(next)
                ? new BranchBecomesGuard(context, ifStatement, list, isInverted: true, next, cancellationToken)
                : null;
        }

        if (bodyLeaves)
        {
            return new BranchBecomesGuard(context, ifStatement, list, isInverted: false, null, cancellationToken);
        }

        return otherwise.Statement is not IfStatementSyntax && Leaves(context.Model, otherwise.Statement)
            ? new BranchBecomesGuard(context, ifStatement, list, isInverted: true, null, cancellationToken)
            : null;
    }

    public async Task<RefactoringResult> ApplyAsync(bool allowCallerInfoChanges)
    {
        if ((await this._context.FindUnsupportedWorkspaceAsync(this._cancellationToken).ConfigureAwait(false) ?? FindProblem()) is { } problem)
        {
            return RefactoringResult.Refuse(problem);
        }

        return Plan() is { } plan
            ? await plan.ApplyAsync(this._context, allowCallerInfoChanges, this._cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(CursorContext.RefuseAt(this._next!, RefusalCodes.UnsupportedConstruct, "The statement after the `if` has a construct that can't be copied and checked, such as a member of an anonymous type."));
    }

    static bool IsJump(StatementSyntax statement)
        => statement is ReturnStatementSyntax or ThrowStatementSyntax or BreakStatementSyntax or ContinueStatementSyntax or YieldStatementSyntax { RawKind: (int)SyntaxKind.YieldBreakStatement };

    /// <summary>True if no code after the statement runs once it has run.</summary>
    static bool Leaves(SemanticModel model, StatementSyntax branch) => model.AnalyzeControlFlow(branch) is { Succeeded: true, EndPointIsReachable: false };

    static StatementSyntax? UnnestedOf(StatementSyntax ifStatement, bool isBody) => isBody ? (ifStatement as IfStatementSyntax)?.Statement : (ifStatement as IfStatementSyntax)?.Else?.Statement;

    RefusalReason? FindProblem()
    {
        if (this._isInverted && !Negation.IsPredefined(this._context.Model, this._if.Condition, this._cancellationToken))
        {
            return CursorContext.RefuseAt(this._if.Condition, RefusalCodes.UnsupportedCondition, "The condition, or what its `!` negates, is not a `bool` itself, so an operator or a conversion decides whether it is true, and inverting it could call another one.");
        }

        if (Unnested is BlockSyntax { Statements.Count: 0 })
        {
            return CursorContext.RefuseAt(Unnested, RefusalCodes.UnsupportedLayout, "The branch is empty, so there is nothing to un-nest.");
        }

        var isBody = this._isInverted;
        StatementSyntax[] statements = this._next is null ? [this._if] : [this._if, this._next];
        return FindLayoutProblem()
            ?? TriviaInside.FindDirective(this._context.Root, TextSpan.FromBounds(this._if.SpanStart, statements[^1].Span.End))
            ?? OtherConfigurations.FindDifference(this._context.Root, statements, statement => IntroduceGuardClauseRefactoring.DescribeRestOfBlock(statement, UnnestedOf(statement, isBody)), this._cancellationToken)
            ?? FindDisposal()
            ?? FindSharedVariables()
            ?? (this._next is null ? null : FindProblemWithCopy(this._next));
    }

    RefusalReason? FindLayoutProblem()
    {
        StatementSyntax[] ownLines = this._next is null ? [this._if] : [this._if, this._next];
        return ownLines.FirstOrDefault(statement => !this._layout.StartsItsLine(statement.SpanStart) || !EndsItsLine(statement)) is { } sharing
            ? CursorContext.RefuseAt(sharing.GetFirstToken().GetLocation(), RefusalCodes.UnsupportedLayout, "The statement shares its line with other code.")
            : null;
    }

    static bool EndsItsLine(StatementSyntax statement)
        => MovableStatement.EndsItsLine(statement) || statement.GetLastToken().GetNextToken(includeZeroWidth: true).LeadingTrivia.Any(SyntaxKind.EndOfLineTrivia);

    /// <summary>What a `using` declaration in the branch disposes would be disposed at the end of the block around the `if`, after the code that follows.</summary>
    RefusalReason? FindDisposal()
        => Unnested is BlockSyntax block && this._list.Next(this._if) is not null ? MovableStatement.FindDisposal(block) : null;

    /// <summary>Each run of the branch makes the variables anew that its lambdas capture; in the block around it, a jump back would not.</summary>
    RefusalReason? FindSharedVariables()
    {
        var function = this._if.Ancestors().First(ancestor => ancestor is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax);
        return Unnested.DescendantNodes().FirstOrDefault(NestedFunctions.IsNestedFunction) is { } nested && function.DescendantNodes().Any(node => node is GotoStatementSyntax)
            ? CursorContext.RefuseAt(nested, RefusalCodes.NonLocalControlFlow, "The function has a `goto`, which could run this branch again, and the variables that this captures would then be the same ones.")
            : null;
    }

    RefusalReason? FindProblemWithCopy(StatementSyntax next)
        => this._list.FindVariableDeclaredBy(next, this._context.Model, this._cancellationToken) is { } variable
            ? CursorContext.RefuseAt(next, RefusalCodes.DeclarationEscapes, $"The statement declares `{variable.Name}`, which the copy of it would declare again.")
            : MovableStatement.FindFunction(next);

    Restructuring? Plan()
    {
        var document = this._context.Document.Id;
        var indentation = this._layout.IndentationAt(this._if.SpanStart);
        var newLine = this._layout.LineBreakAt(this._if.SpanStart) + indentation;
        var unnested = CodeInside(Unnested);
        var reindent = this._layout.ReindentInPlace(unnested, IndentationOf(Unnested), indentation);
        var statements = Unnested is BlockSyntax block ? [.. block.Statements] : new[] { Unnested };
        if (!this._isInverted)
        {
            var bodyEnd = EndWithComment(this._if.Statement);
            return new Restructuring(
                [
                    SourceEdit.Replace(document, TextSpan.FromBounds(bodyEnd, unnested.Start), new LiteralPiece(newLine)),
                    .. reindent,
                    SourceEdit.Delete(document, TextSpan.FromBounds(unnested.End, this._if.Span.End)),
                ],
                ExpectedRoot([this._if.WithElse(null), .. statements]),
                this._if.SpanStart);
        }

        var guarded = this._next is null ? MovedGuard(newLine) : CopiedGuard(this._next, newLine);
        if (guarded is null)
        {
            return null;
        }

        var guard = SyntaxFactory.IfStatement(Negation.Of(this._if.Condition), this._next ?? this._if.Else!.Statement);
        var plan = new Restructuring(
            [
                SourceEdit.Replace(document, this._if.Condition.Span, [.. Negation.Pieces(document, this._if.Condition)]),
                SourceEdit.Replace(document, TextSpan.FromBounds(this._if.CloseParenToken.Span.End, this._if.Span.End), [.. guarded, new LiteralPiece(newLine), new CopyPiece(document, unnested)]),
                .. reindent,
            ],
            ExpectedRoot([guard, .. statements]),
            this._if.SpanStart);
        return this._next is null
            ? plan with { SwappedBranches = (this._if.Statement, this._if.Else!.Statement) }
            : plan with { CopiedStatement = this._next, FindNewCopies = newIf => [newIf.Statement, StatementList.Around(newIf)!.Statements[this._list.Statements.IndexOf(this._if) + 1 + statements.Length]] };
    }

    /// <summary>The `else` that leaves, in the place of the body.</summary>
    IReadOnlyList<SourcePiece> MovedGuard(string newLine)
    {
        var document = this._context.Document.Id;
        var guard = this._if.Else!.Statement;
        var isOnHeaderLine = guard is BlockSyntax && this._if.Statement is BlockSyntax body && LineOf(body.SpanStart) == LineOf(this._if.CloseParenToken.SpanStart);
        var before = guard is BlockSyntax ? newLine : newLine + this._layout.LevelIn(this._if);
        return [new LiteralPiece(isOnHeaderLine ? " " : before), new CopyPiece(document, guard.Span)];
    }

    /// <summary>A copy of the statement after the `if`, one level deeper.</summary>
    IReadOnlyList<SourcePiece>? CopiedGuard(StatementSyntax next, string newLine)
    {
        var lines = TextSpan.FromBounds(this._context.Text.Lines.GetLineFromPosition(next.SpanStart).Start, next.Span.End);
        var from = this._layout.IndentationAt(next.SpanStart);
        var copy = RepeatedCode.FromCopies(
            this._layout.MovedTo(lines, from, from + this._layout.LevelIn(this._if)),
            this._context.Text,
            next,
            this._context.Model,
            symbol => $"copy-{symbol.Locations[0].SourceSpan.Start}",
            this._cancellationToken);
        return copy is null ? null : [new LiteralPiece(newLine[..^this._layout.IndentationAt(this._if.SpanStart).Length]), .. copy];
    }

    SyntaxNode ExpectedRoot(IEnumerable<StatementSyntax> replacement)
        => this._context.Root.ReplaceNode(this._list.Container, this._list.With(this._list.Statements.SelectMany(statement => statement == this._if ? replacement : [statement])));

    /// <summary>The statements between the braces, with the comments there, or the statement that has no braces.</summary>
    static TextSpan CodeInside(StatementSyntax branch)
    {
        if (branch is not BlockSyntax block)
        {
            return branch.Span;
        }

        var before = block.OpenBraceToken.TrailingTrivia.Concat(block.Statements[0].GetLeadingTrivia()).Where(Comments.IsComment).ToList();
        var after = block.Statements[^1].GetTrailingTrivia().Concat(block.CloseBraceToken.LeadingTrivia).Where(Comments.IsComment).ToList();
        return TextSpan.FromBounds(before.Count == 0 ? block.Statements[0].SpanStart : before[0].SpanStart, after.Count == 0 ? block.Statements[^1].Span.End : after[^1].Span.End);
    }

    string IndentationOf(StatementSyntax branch) => this._layout.IndentationAt(branch is BlockSyntax block ? block.Statements[0].SpanStart : branch.SpanStart);

    static int EndWithComment(StatementSyntax statement)
    {
        var comment = statement.GetTrailingTrivia().LastOrDefault(Comments.IsComment);
        return comment == default ? statement.Span.End : comment.Span.End;
    }

    int LineOf(int position) => this._context.Text.Lines.GetLineFromPosition(position).LineNumber;
}
