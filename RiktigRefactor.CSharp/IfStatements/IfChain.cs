using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>An <c>if</c> with all its <c>else if</c> clauses, and its <c>else</c> when it has one.</summary>
public record IfChain(IReadOnlyList<IfStatementSyntax> Ifs)
{
    public IfStatementSyntax First => Ifs[0];

    public IfStatementSyntax Last => Ifs[^1];

    public bool HasElse => Last.Else is not null;

    /// <summary>Gets the statement that each clause runs, the one of the <c>else</c> last.</summary>
    public IEnumerable<StatementSyntax> Branches
        => Last.Else is { } otherwise ? [.. Ifs.Select(clause => clause.Statement), otherwise.Statement] : Ifs.Select(clause => clause.Statement);

    public static IfChain StartingAt(IfStatementSyntax first)
    {
        var ifs = new List<IfStatementSyntax> { first };
        while (ifs[^1].Else?.Statement is IfStatementSyntax elseIf)
        {
            ifs.Add(elseIf);
        }

        return new IfChain(ifs);
    }

    public static bool IsElseIf(IfStatementSyntax ifStatement) => ifStatement.Parent is ElseClauseSyntax;
}
