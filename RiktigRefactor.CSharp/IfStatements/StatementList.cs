using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>The statements of a block or of a <c>switch</c> section, where one statement can be added after another.</summary>
public record StatementList(SyntaxNode Container, SyntaxList<StatementSyntax> Statements)
{
    /// <summary>The list that <paramref name="statement"/> is directly in, or null when it is the body of another statement, is labeled, or is a top-level statement.</summary>
    public static StatementList? Around(StatementSyntax statement) => statement.Parent switch
    {
        BlockSyntax block => new StatementList(block, block.Statements),
        SwitchSectionSyntax section => new StatementList(section, section.Statements),
        _ => null,
    };

    public StatementSyntax? Next(StatementSyntax statement) => Statements.ElementAtOrDefault(Statements.IndexOf(statement) + 1);

    public StatementSyntax? Previous(StatementSyntax statement) => Statements.TakeWhile(other => other != statement).LastOrDefault();

    public SyntaxNode With(IEnumerable<StatementSyntax> statements)
    {
        var list = new SyntaxList<StatementSyntax>(statements);
        return Container is BlockSyntax block ? block.WithStatements(list) : ((SwitchSectionSyntax)Container).WithStatements(list);
    }

    /// <summary>
    /// The first variable that <paramref name="statement"/> declares into this list's scope, where the statements after it can use it.
    /// A variable of a nested block, or of the header of a loop, is not one.
    /// </summary>
    public ILocalSymbol? FindVariableDeclaredBy(StatementSyntax statement, SemanticModel model, CancellationToken cancellationToken)
        => LocalsInScope(model, cancellationToken).FirstOrDefault(local => local.Locations.Any(location => statement.Span.Contains(location.SourceSpan)));

    IEnumerable<ILocalSymbol> LocalsInScope(SemanticModel model, CancellationToken cancellationToken) => Container switch
    {
        BlockSyntax => ((IBlockOperation)model.GetOperation(Container, cancellationToken)!).Locals,
        _ => ((ISwitchOperation)model.GetOperation(Container.Parent!, cancellationToken)!).Locals,
    };
}
