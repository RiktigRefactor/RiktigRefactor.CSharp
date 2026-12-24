using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// The symbols that the directives of a file test.
/// Every line that looks like a directive counts, because another configuration can end a comment or a string that hides one here.
/// </summary>
public class ConditionalSymbols
{
    const string TokenAfterText = "tokenAfterText";

    static readonly Regex Directive = new(@"^\s*#\s*(?<kind>if|elif|else|endif|define|undef)\b(?<rest>.*)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    readonly SyntaxNode _root;
    readonly List<(TextSpan Line, string Kind, IReadOnlyList<string> Symbols)> _directives;

    ConditionalSymbols(SyntaxNode root)
    {
        this._root = root;
        this._directives = [.. root.GetText().Lines.Select(ReadDirective).OfType<(TextSpan, string, IReadOnlyList<string>)>()];
        All = SymbolsTestedBy(this._directives);
    }

    /// <summary>Gets the symbols that any directive tests. The other symbols of a project make no difference to the file.</summary>
    public IReadOnlyList<string> All { get; }

    public static ConditionalSymbols Read(SyntaxNode root) => new(root);

    /// <summary>
    /// The symbols that decide which code is in <paramref name="span"/>: those that the directives in it test, and those that decide whether the file itself defines or undefines one of them.
    /// </summary>
    public IReadOnlyList<string> ThatDecide(TextSpan span)
    {
        var deciding = this._root.DescendantTrivia(node => node.FullSpan.IntersectsWith(span))
            .Where(trivia => trivia.IsDirective && span.Contains(trivia.Span))
            .Select(trivia => trivia.GetStructure())
            .OfType<BranchingDirectiveTriviaSyntax>()
            .SelectMany(directive => directive.GetRelatedDirectives())
            .OfType<ConditionalDirectiveTriviaSyntax>()
            .SelectMany(directive => SymbolsIn(directive.Condition))
            .ToHashSet(StringComparer.Ordinal);
        var lastDefinition = this._directives.FindLastIndex(directive => IsDefinition(directive.Kind) && directive.Symbols.Any(deciding.Contains));
        deciding.UnionWith(SymbolsTestedBy(this._directives.Take(lastDefinition + 1)));
        return [.. deciding];
    }

    /// <summary>True if a comment or a string that begins between two directives has not ended at the second one, so that a configuration that compiles its beginning does not see the directive.</summary>
    public bool HaveUnfinishedText()
    {
        var text = this._root.GetText();
        var start = 0;
        foreach (var (line, _, _) in this._directives)
        {
            if (IsUnfinished(text.ToString(TextSpan.FromBounds(start, line.Start))))
            {
                return true;
            }

            start = line.End;
        }

        return false;
    }

    static bool IsUnfinished(string code)
        => !SyntaxFactory.ParseTokens($"{code}\n{TokenAfterText}").Any(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == TokenAfterText);

    static (TextSpan Line, string Kind, IReadOnlyList<string> Symbols)? ReadDirective(TextLine line)
    {
        if (Directive.Match(line.ToString()) is not { Success: true } match)
        {
            return null;
        }

        var kind = match.Groups["kind"].Value;
        var condition = SyntaxFactory.ParseLeadingTrivia($"#if {match.Groups["rest"].Value}\n").Select(trivia => trivia.GetStructure()).OfType<IfDirectiveTriviaSyntax>().FirstOrDefault()?.Condition;
        return (line.Span, kind, condition is null ? [] : [.. SymbolsIn(condition)]);
    }

    static IReadOnlyList<string> SymbolsTestedBy(IEnumerable<(TextSpan Line, string Kind, IReadOnlyList<string> Symbols)> directives)
        => [.. directives.Where(directive => !IsDefinition(directive.Kind)).SelectMany(directive => directive.Symbols).Distinct(StringComparer.Ordinal)];

    static bool IsDefinition(string kind) => kind is "define" or "undef";

    static IEnumerable<string> SymbolsIn(ExpressionSyntax condition)
        => condition.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Select(name => name.Identifier.ValueText).Where(name => name.Length > 0);
}
