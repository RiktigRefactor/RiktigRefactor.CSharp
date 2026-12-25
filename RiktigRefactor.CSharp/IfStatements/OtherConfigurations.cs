using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// Checks that conditional compilation around a statement leaves it the same statement in the same place in every build configuration.
/// In another one, an <c>else</c> can follow an <c>if</c>, a loop or a call can be around it, or a block can begin or end elsewhere.
/// The file is parsed with every combination of the symbols that <see cref="ConditionalSymbols"/> finds.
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
        var symbols = ConditionalSymbols.Read(root);
        var around = symbols.ThatDecide(SpanAround(root, statements[0]));
        var hasUnfinishedText = symbols.HaveUnfinishedText();
        if (around.Count == 0 && !hasUnfinishedText)
        {
            return null;
        }

        var coversWholeFile = symbols.All.Count <= MostSymbols;
        if (!coversWholeFile && (around.Count > MostSymbols || hasUnfinishedText))
        {
            return Refuse(statements[0], $"The code around the statement depends on more than {MostSymbols} symbols, so not every configuration can be checked.");
        }

        var here = statements.ToDictionary(statement => statement, statement => Describe(statement, describeMore));
        return OtherRoots(root, coversWholeFile ? symbols.All : around, cancellationToken)
            .Where(other => !coversWholeFile || Compiles(other))
            .SelectMany(other => statements.Where(statement => IsDifferent(other, statement, here[statement], describeMore)))
            .Select(statement => Refuse(statement, "Conditional compilation makes this statement, or the code around it, different in another configuration."))
            .FirstOrDefault();
    }

    /// <summary>
    /// True if an <c>#if</c> inside the member can give it another end, by closing it and beginning another member, so that code in it belongs to the other one in some configuration.
    /// </summary>
    public static bool MayEndElsewhere(MemberDeclarationSyntax member, CancellationToken cancellationToken)
    {
        if (!member.ContainsDirectives)
        {
            return false;
        }

        var root = member.SyntaxTree.GetRoot(cancellationToken);
        var symbols = ConditionalSymbols.Read(root);
        var inside = symbols.ThatDecide(member.FullSpan);
        if (inside.Count == 0)
        {
            return false;
        }

        var coversWholeFile = symbols.All.Count <= MostSymbols;
        return (!coversWholeFile && inside.Count > MostSymbols)
            || OtherRoots(root, coversWholeFile ? symbols.All : inside, cancellationToken)
                .Where(other => !coversWholeFile || Compiles(other))
                .Any(other => !HasSame(other, member));
    }

    /// <summary>True if the file has such a node in another configuration, or there are too many configurations to look.</summary>
    public static bool MayHave(SyntaxNode root, Func<SyntaxNode, bool> isSought, CancellationToken cancellationToken)
    {
        var symbols = ConditionalSymbols.Read(root).All;
        return symbols.Count > MostSymbols || OtherRoots(root, symbols, cancellationToken).Any(other => other.DescendantNodes().Any(isSought));
    }

    static bool HasSame(SyntaxNode otherRoot, MemberDeclarationSyntax member)
    {
        var isLeftOut = otherRoot.FindTrivia(member.SpanStart) is var start && start.IsKind(SyntaxKind.DisabledTextTrivia) && start.Span.Contains(member.Span);
        return isLeftOut || otherRoot.FindToken(member.SpanStart).Parent!.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().Any(other => other.Span == member.Span);
    }

    /// <summary>
    /// A combination of all the symbols of the file that does not parse, or that <c>#error</c> rejects, is no configuration of a program that compiles.
    /// With only some of the symbols, another one can be what makes it valid, so every combination counts.
    /// </summary>
    public static bool Compiles(SyntaxNode root) => !root.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

    static bool IsDifferent(SyntaxNode otherRoot, StatementSyntax statement, string here, Func<StatementSyntax, string> describeMore)
        => FindSame(otherRoot, statement) is { } same
            ? Describe(same, describeMore) != here
            : !otherRoot.FindTrivia(statement.SpanStart).IsKind(SyntaxKind.DisabledTextTrivia);

    static RefusalReason Refuse(StatementSyntax statement, string message) => CursorContext.RefuseAt(statement.GetFirstToken().GetLocation(), RefusalCodes.PreprocessorRegion, message);

    static TextSpan SpanAround(SyntaxNode root, StatementSyntax statement)
    {
        var member = statement.Ancestors().OfType<MemberDeclarationSyntax>().First();
        return member is GlobalStatementSyntax ? root.FullSpan : member.FullSpan;
    }

    /// <summary>The file as each other combination of <paramref name="symbols"/> has it, with the other symbols as they are here.</summary>
    public static IEnumerable<SyntaxNode> OtherRoots(SyntaxNode root, IReadOnlyList<string> symbols, CancellationToken cancellationToken)
    {
        var options = (CSharpParseOptions)root.SyntaxTree.Options;
        var text = root.SyntaxTree.GetText(cancellationToken);
        var definedHere = options.PreprocessorSymbolNames.ToHashSet(StringComparer.Ordinal);
        for (var combination = 0; combination < 1 << symbols.Count; combination++)
        {
            var defined = definedHere.Except(symbols).Concat(symbols.Where((_, index) => (combination & (1 << index)) != 0)).ToHashSet(StringComparer.Ordinal);
            if (!defined.SetEquals(definedHere))
            {
                yield return CSharpSyntaxTree.ParseText(text, options.WithPreprocessorSymbols(defined), cancellationToken: cancellationToken).GetRoot(cancellationToken);
            }
        }
    }

    /// <summary>The statement at the same place, or null when it is left out, or part of something else.</summary>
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
