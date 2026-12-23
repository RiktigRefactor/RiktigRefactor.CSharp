using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>The file a refactoring of <c>if</c> statements was asked to change, and where in it.</summary>
public record CursorContext(Document Document, SyntaxNode Root, SemanticModel Model, SourceText Text, int Position)
{
    public static async Task<CursorContext> ReadAsync(Solution solution, DocumentId documentId, int position, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return new CursorContext(document, root, model, text, position);
    }

    /// <summary>Refuses what no refactoring here can check: a project that does not compile, and calls that are named by their position.</summary>
    public async Task<RefusalReason?> FindUnsupportedWorkspaceAsync(CancellationToken cancellationToken)
        => await CompileErrors.FindInInputAsync(Document, cancellationToken).ConfigureAwait(false)
            ?? await InterceptorLocations.FindAsync(Document.Project.Solution, cancellationToken).ConfigureAwait(false);

    /// <summary>The <c>if</c> whose keyword or header holds the cursor, also when it is the <c>if</c> of an <c>else if</c>.</summary>
    public IfStatementSyntax? FindIf()
        => Root.FindToken(Position).Parent?.AncestorsAndSelf()
            .OfType<IfStatementSyntax>()
            .FirstOrDefault(candidate => candidate.IfKeyword.SpanStart <= Position && Position <= candidate.CloseParenToken.Span.End);

    public StatementSyntax? FindInnermostStatement()
        => Root.FindToken(Position).Parent?.AncestorsAndSelf()
            .OfType<StatementSyntax>()
            .FirstOrDefault(candidate => candidate.SpanStart <= Position);

    public RefusalReason RefuseAtCursor(string code, string message)
        => new(code, message, Ranges.FromSpan(Document.FilePath ?? Document.Name, Text, new TextSpan(Position, 0)), null);

    public static RefusalReason RefuseAt(SyntaxNode node, string code, string message) => RefuseAt(node.GetLocation(), code, message);

    public static RefusalReason RefuseAt(Location location, string code, string message) => new(code, message, Ranges.FromLocation(location), null);
}
