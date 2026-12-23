using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// Checks that conditional compilation around a statement leaves it the same statement in the same place in every build configuration.
/// In another one, an <c>else</c> can follow an <c>if</c>, a loop or a call can be around it, or a block can begin or end elsewhere.
/// The file is parsed with every combination of the symbols that decide about the code around the statement; combinations that do not parse are no configuration of a program that compiles.
/// </summary>
public static class OtherConfigurations
{
    /// <summary>With more symbols, there are too many combinations to parse.</summary>
    const int MostSymbols = 8;

    public static RefusalReason? FindDifference(SyntaxNode root, IReadOnlyList<StatementSyntax> statements, CancellationToken cancellationToken)
        => FindDifference(root, statements, _ => string.Empty, cancellationToken);

    /// <param name="describeMore">Tells what else about a statement must be the same, from the syntax tree of a configuration.</param>
    public static RefusalReason? FindDifference(SyntaxNode root, IReadOnlyList<StatementSyntax> statements, Func<StatementSyntax, string> describeMore, CancellationToken cancellationToken)
    {
        var symbols = SymbolsThatDecideAround(root, statements[0]);
        if (symbols.Count == 0)
        {
            return null;
        }

        if (symbols.Count > MostSymbols)
        {
            return Refuse(statements[0], $"The code around the statement depends on more than {MostSymbols} symbols, so not every configuration can be checked.");
        }

        var here = statements.ToDictionary(statement => statement, statement => Describe(statement, describeMore));
        return OtherRoots(root, symbols, cancellationToken)
            .SelectMany(other => statements.Where(statement => FindSame(other, statement) is { } same && Describe(same, describeMore) != here[statement]))
            .Select(statement => Refuse(statement, "Conditional compilation makes this statement, or the code around it, different in another configuration."))
            .FirstOrDefault();
    }

    static RefusalReason Refuse(StatementSyntax statement, string message) => CursorContext.RefuseAt(statement.GetFirstToken().GetLocation(), RefusalCodes.PreprocessorRegion, message);

    static List<string> SymbolsThatDecideAround(SyntaxNode root, StatementSyntax statement)
    {
        var member = statement.Ancestors().OfType<MemberDeclarationSyntax>().First();
        var span = member is GlobalStatementSyntax ? root.FullSpan : member.FullSpan;
        return
        [
            .. root.DescendantTrivia(node => node.FullSpan.IntersectsWith(span))
                .Where(trivia => trivia.IsDirective && span.Contains(trivia.Span))
                .Select(trivia => trivia.GetStructure())
                .OfType<BranchingDirectiveTriviaSyntax>()
                .SelectMany(directive => directive.GetRelatedDirectives())
                .OfType<ConditionalDirectiveTriviaSyntax>()
                .SelectMany(directive => directive.Condition.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
                .Select(name => name.Identifier.ValueText)
                .Distinct(StringComparer.Ordinal),
        ];
    }

    static IEnumerable<SyntaxNode> OtherRoots(SyntaxNode root, List<string> symbols, CancellationToken cancellationToken)
    {
        var options = (CSharpParseOptions)root.SyntaxTree.Options;
        var text = root.SyntaxTree.GetText(cancellationToken);
        var definedHere = options.PreprocessorSymbolNames.ToHashSet(StringComparer.Ordinal);
        for (var combination = 0; combination < 1 << symbols.Count; combination++)
        {
            var defined = definedHere.Except(symbols).Concat(symbols.Where((_, index) => (combination & (1 << index)) != 0)).ToHashSet(StringComparer.Ordinal);
            var tree = CSharpSyntaxTree.ParseText(text, options.WithPreprocessorSymbols(defined), cancellationToken: cancellationToken);
            if (!defined.SetEquals(definedHere) && !tree.GetDiagnostics(cancellationToken).Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))
            {
                yield return tree.GetRoot(cancellationToken);
            }
        }
    }

    /// <summary>The statement at the same place, or null in a configuration that leaves it out.</summary>
    static StatementSyntax? FindSame(SyntaxNode otherRoot, StatementSyntax statement)
        => otherRoot.FindToken(statement.SpanStart).Parent?.AncestorsAndSelf()
            .OfType<StatementSyntax>()
            .LastOrDefault(candidate => candidate.SpanStart == statement.SpanStart && candidate.RawKind == statement.RawKind);

    static string Describe(StatementSyntax statement, Func<StatementSyntax, string> describeMore)
    {
        var descriptions = new List<string> { statement.Span.ToString(), describeMore(statement) };
        SyntaxNode child = statement;
        foreach (var ancestor in statement.Ancestors().TakeWhile(ancestor => ancestor is not MemberDeclarationSyntax))
        {
            descriptions.Add($"{ancestor.Kind()} {DescribeWithout(ancestor, child.FullSpan)}");
            child = ancestor;
        }

        return string.Join('\n', descriptions);
    }

    /// <summary>What matters of the code around a statement: where the scopes of variables begin and end, and the text of an expression, which a call around it can receive as caller information.</summary>
    static string DescribeWithout(SyntaxNode ancestor, TextSpan child) => ancestor switch
    {
        BlockSyntax or SwitchStatementSyntax => ancestor.Span.ToString(),
        StatementSyntax or ElseClauseSyntax or SwitchSectionSyntax or CatchClauseSyntax or FinallyClauseSyntax or AccessorDeclarationSyntax or AccessorListSyntax => string.Empty,
        _ => string.Join(' ', ancestor.DescendantTokens().Where(token => !child.Contains(token.Span)).Select(token => token.Text)),
    };
}
