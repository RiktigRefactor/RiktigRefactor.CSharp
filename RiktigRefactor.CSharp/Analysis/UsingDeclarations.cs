using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds the <c>using</c> and <c>await using</c> declarations that a block disposes when it ends, also those that have a label.</summary>
public static class UsingDeclarations
{
    public static LocalDeclarationStatementSyntax? FindDirectlyIn(BlockSyntax block)
        => block.Statements.Select(WithoutLabels).OfType<LocalDeclarationStatementSyntax>().FirstOrDefault(declaration => !declaration.UsingKeyword.IsKind(SyntaxKind.None));

    static StatementSyntax WithoutLabels(StatementSyntax statement)
    {
        while (statement is LabeledStatementSyntax labeled)
        {
            statement = labeled.Statement;
        }

        return statement;
    }
}
