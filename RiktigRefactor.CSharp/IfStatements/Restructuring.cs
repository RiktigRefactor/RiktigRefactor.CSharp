using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>A planned change of how the code around an <c>if</c> is nested, and what the result must be.</summary>
/// <param name="Edits">The change, as text.</param>
/// <param name="ExpectedRoot">The syntax tree that the changed text must parse as, built from the nodes of the original.</param>
/// <param name="MemberPosition">A position in the member that changes.</param>
public record Restructuring(IReadOnlyList<SourceEdit> Edits, SyntaxNode ExpectedRoot, int MemberPosition)
{
    /// <summary>Gets the statements that the change deletes because an identical one stays.</summary>
    public IReadOnlyList<StatementSyntax> DeletedCopies { get; init; } = [];

    /// <summary>Gets the code that the change deletes because it never runs, or because its value is known.</summary>
    public IReadOnlyList<SyntaxNode> DeletedCode { get; init; } = [];

    /// <summary>Gets two branches that change places, of which only one runs; the first of them comes first in the original.</summary>
    public (StatementSyntax First, StatementSyntax Second)? SwappedBranches { get; init; }

    /// <summary>Gets the statement that the change writes in other places, or null.</summary>
    public StatementSyntax? CopiedStatement { get; init; }

    /// <summary>Gets the empty <c>if</c> that the change adds, or null.</summary>
    public AddedIf? AddedIf { get; init; }

    /// <summary>Gets the expression that the change writes a constant instead of, or null.</summary>
    public ExpressionSyntax? ReplacedWithConstant { get; init; }

    /// <summary>Gets how to find, in the changed file, the statements that take the place of <see cref="CopiedStatement"/> or of <see cref="DeletedCopies"/>, given where the first token of the <c>if</c> is now.</summary>
    public Func<IfStatementSyntax, IEnumerable<StatementSyntax>> FindNewCopies { get; init; } = _ => [];

    /// <summary>Applies the change, and refuses it unless the result is the expected tree in which every name, operator and conversion means what it did.</summary>
    public async Task<RefactoringResult> ApplyAsync(CursorContext context, bool allowCallerInfoChanges, CancellationToken cancellationToken)
        => await RewriteAndVerify.RunAsync(
            context.Document.Project.Solution,
            [.. Edits.Where(edit => !edit.Span.IsEmpty || edit.Pieces.Count > 0)],
            (name, _) => name.SyntaxTree == context.Root.SyntaxTree && DeletedCopies.Concat(DeletedCode).Any(deleted => deleted.FullSpan.Contains(name.Span)),
            allowCallerInfoChanges,
            new FurtherChecks(
                (rewrite, token) => new RestructuringVerifier(context, this, rewrite).FindProblemAsync(token),
                (rewrite, token) => new RestructuringVerifier(context, this, rewrite).FindCallerInfoChangesInCopiesAsync(token)),
            cancellationToken).ConfigureAwait(false);
}
