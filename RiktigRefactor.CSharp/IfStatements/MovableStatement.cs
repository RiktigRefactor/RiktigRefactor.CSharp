using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>Checks that a statement means the same at the end of a branch as right after the <c>if</c>.</summary>
public static class MovableStatement
{
    public static RefusalReason? FindProblem(CursorContext context, StatementList list, StatementSyntax statement, CancellationToken cancellationToken)
    {
        if (list.FindVariableDeclaredBy(statement, context.Model, cancellationToken) is { } variable)
        {
            return CursorContext.RefuseAt(statement, RefusalCodes.DeclarationEscapes, $"The statement declares `{variable.Name}`, whose scope would change.");
        }

        if (statement is LocalFunctionStatementSyntax localFunction)
        {
            return CursorContext.RefuseAt(statement, RefusalCodes.DeclarationEscapes, $"The statement declares `{localFunction.Identifier.ValueText}`, whose scope would change.");
        }

        if (statement.DescendantNodesAndSelf().FirstOrDefault(node => node is LabeledStatementSyntax) is { } label)
        {
            return CursorContext.RefuseAt(label, RefusalCodes.UnsupportedConstruct, "The statement has a label.");
        }

        return OccupiesWholeLines(statement)
            ? null
            : CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedLayout, "The statement shares a line with other code.");
    }

    /// <summary>
    /// A lambda or a local function that is written twice makes delegates that are not equal, and one that is written once makes delegates that are.
    /// </summary>
    public static RefusalReason? FindFunction(StatementSyntax statement)
        => statement.DescendantNodesAndSelf().FirstOrDefault(node => node is AnonymousFunctionExpressionSyntax or QueryExpressionSyntax or LocalFunctionStatementSyntax) is { } function
            ? CursorContext.RefuseAt(function, RefusalCodes.MethodIdentityObservable, "The delegates of one lambda, query or local function are equal, and those of two copies of it are not, which code could notice.")
            : null;

    /// <summary>Leaving a block with a <c>using</c> declaration disposes, which would come before the statement instead of after it, or the reverse.</summary>
    public static RefusalReason? FindDisposal(BlockSyntax branch)
        => branch.Statements.OfType<LocalDeclarationStatementSyntax>().FirstOrDefault(declaration => !declaration.UsingKeyword.IsKind(SyntaxKind.None)) is { } declaration
            ? CursorContext.RefuseAt(declaration, RefusalCodes.DisposalWouldMove, "The branch disposes this when it ends, so the statement would run on the other side of the disposal.")
            : null;

    /// <summary>The lines of <paramref name="statement"/>, with the comments right above it, but without the blank lines above them.</summary>
    public static TextSpan LinesWithComments(CursorContext context, StatementSyntax statement)
    {
        var start = statement.GetLeadingTrivia().Where(TriviaInside.IsComment).Select(comment => (int?)comment.FullSpan.Start).FirstOrDefault() ?? statement.SpanStart;
        return TextSpan.FromBounds(context.Text.Lines.GetLineFromPosition(start).Start, statement.FullSpan.End);
    }

    public static bool EndsItsLine(StatementSyntax statement) => EndsWithLineBreak(statement.GetTrailingTrivia());

    static bool OccupiesWholeLines(StatementSyntax statement)
        => EndsItsLine(statement) && EndsWithLineBreak(statement.GetFirstToken().GetPreviousToken().TrailingTrivia);

    static bool EndsWithLineBreak(SyntaxTriviaList trivia) => trivia.Count > 0 && trivia[^1].IsKind(SyntaxKind.EndOfLineTrivia);
}
