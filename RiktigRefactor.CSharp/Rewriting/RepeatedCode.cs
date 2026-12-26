using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>
/// Writes code that already exists as pieces, so that the same original text can appear more than once, which a <see cref="CopyPiece"/> can't do.
/// Every name becomes a <see cref="NamePiece"/> that must bind to what it bound to, or to the declaration that the same copy writes.
/// </summary>
public static class RepeatedCode
{
    /// <param name="options">Where the copy starts and ends.</param>
    /// <param name="tokens">The tokens to write, with their trivia.</param>
    /// <param name="declaredWithin">The code that the copy duplicates: a symbol declared inside it is declared again by each copy.</param>
    /// <param name="anchorFor">The anchor that names the declaration of a symbol declared inside <paramref name="declaredWithin"/> in this copy.</param>
    /// <param name="extraIndentation">The number of spaces to add to every line that starts with code.</param>
    /// <returns>The pieces, or null if the code has a construct that can't be copied and checked, or structured trivia such as a directive.</returns>
    public static List<SourcePiece>? Pieces(IReadOnlyList<SyntaxToken> tokens, SemanticModel model, SyntaxNode declaredWithin, Func<ISymbol, string> anchorFor, int extraIndentation, CopyOptions options, CancellationToken cancellationToken)
    {
        var writer = new Writer(model, declaredWithin, anchorFor, extraIndentation, cancellationToken) { AtLineStart = options.StartsAtLineStart };
        for (var index = 0; index < tokens.Count; index++)
        {
            if (!writer.Write(tokens[index], index == 0 && options.SkipFirstLeadingTrivia, index == tokens.Count - 1 && options.SkipLastTrailingTrivia))
            {
                return null;
            }
        }

        return writer.Pieces;
    }

    /// <summary>
    /// Writes <paramref name="pieces"/>, which copy the text of <paramref name="code"/> line by line, so that they can be written more than once.
    /// Unlike <see cref="Pieces"/>, it also accepts discards, <c>nameof</c> and the members of a <c>dynamic</c> value.
    /// </summary>
    /// <param name="declaredWithin">The code that a copy declares the symbols of again, when that is more than <paramref name="code"/>.</param>
    /// <returns>The pieces, or null if the code has a construct that can't be copied and checked.</returns>
    public static List<SourcePiece>? FromCopies(IEnumerable<SourcePiece> pieces, SourceText text, SyntaxNode code, SemanticModel model, Func<ISymbol, string> anchorFor, CancellationToken cancellationToken, SyntaxNode? declaredWithin = null)
    {
        if (code.DescendantTrivia().Any(trivia => trivia.HasStructure))
        {
            return null;
        }

        var writer = new Writer(model, declaredWithin ?? code, anchorFor, 0, cancellationToken) { AcceptsNamesWithoutSymbol = true };
        var tokens = code.DescendantTokens().Where(token => !token.Span.IsEmpty).ToList();
        foreach (var piece in pieces)
        {
            if (piece is not CopyPiece copy)
            {
                writer.Pieces.Add(piece);
                continue;
            }

            var position = copy.Span.Start;
            foreach (var token in tokens.Where(token => copy.Span.Contains(token.Span)))
            {
                writer.Pieces.Add(new LiteralPiece(text.ToString(TextSpan.FromBounds(position, token.SpanStart))));
                if (!writer.WriteToken(token))
                {
                    return null;
                }

                position = token.Span.End;
            }

            writer.Pieces.Add(new LiteralPiece(text.ToString(TextSpan.FromBounds(position, copy.Span.End))));
        }

        return writer.Pieces;
    }

    /// <param name="StartsAtLineStart">True if the first token starts a line, so that it is indented.</param>
    /// <param name="SkipFirstLeadingTrivia">True to leave out the trivia before the first token.</param>
    /// <param name="SkipLastTrailingTrivia">True to leave out the trivia after the last token.</param>
    public record CopyOptions(bool StartsAtLineStart, bool SkipFirstLeadingTrivia, bool SkipLastTrailingTrivia);

    class Writer(SemanticModel model, SyntaxNode declaredWithin, Func<ISymbol, string> anchorFor, int extraIndentation, CancellationToken cancellationToken)
    {
        public bool AtLineStart { get; set; }

        public bool AcceptsNamesWithoutSymbol { get; init; }

        public List<SourcePiece> Pieces { get; } = [];

        public bool Write(SyntaxToken token, bool skipLeadingTrivia, bool skipTrailingTrivia)
        {
            if (!skipLeadingTrivia && !WriteTrivia(token.LeadingTrivia))
            {
                return false;
            }

            StartContent();
            if (!WriteToken(token))
            {
                return false;
            }

            return skipTrailingTrivia || WriteTrivia(token.TrailingTrivia);
        }

        bool WriteTrivia(SyntaxTriviaList trivia)
        {
            foreach (var item in trivia)
            {
                if (item.HasStructure || item.IsDirective)
                {
                    return false;
                }

                if (item.IsKind(SyntaxKind.EndOfLineTrivia))
                {
                    Pieces.Add(new LiteralPiece(item.ToString()));
                    AtLineStart = true;
                    continue;
                }

                StartContent();
                Pieces.Add(new LiteralPiece(item.ToString()));
            }

            return true;
        }

        void StartContent()
        {
            if (AtLineStart && extraIndentation > 0)
            {
                Pieces.Add(new LiteralPiece(new string(' ', extraIndentation)));
            }

            AtLineStart = false;
        }

        public bool WriteToken(SyntaxToken token)
        {
            if (token.Parent is SimpleNameSyntax name && name.Identifier == token)
            {
                return WriteName(token, name);
            }

            if (token.Parent is not null && token.IsKind(SyntaxKind.IdentifierToken) && model.GetDeclaredSymbol(token.Parent, cancellationToken) is { } declared && declared.Locations.Any(location => location.SourceSpan == token.Span))
            {
                return WriteDeclaration(token, declared);
            }

            Pieces.Add(new LiteralPiece(token.Text));
            return true;
        }

        bool WriteDeclaration(SyntaxToken token, ISymbol declared)
        {
            if (declared is ILabelSymbol or IRangeVariableSymbol || !IsDeclaredWithin(declared))
            {
                return false;
            }

            Pieces.Add(new DeclarationPiece(token.Text, anchorFor(declared)));
            return true;
        }

        bool WriteName(SyntaxToken token, SimpleNameSyntax name)
        {
            if (name is IdentifierNameSyntax { IsVar: true })
            {
                if (model.GetTypeInfo(name, cancellationToken).Type is not { TypeKind: not TypeKind.Error } type)
                {
                    return false;
                }

                Pieces.Add(new TypePiece(token.Text, type));
                return true;
            }

            var symbol = name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier, cancellationToken) is { } alias
                ? alias
                : model.GetSymbolInfo(name, cancellationToken).Symbol;
            if (AcceptsNamesWithoutSymbol && ExpectationWithoutDeclaration(name, symbol) is { } expectation)
            {
                Pieces.Add(new NamePiece(token.Text, expectation));
                return true;
            }

            if (symbol is null or IDiscardSymbol or IRangeVariableSymbol or ILabelSymbol || symbol.ContainingType is { IsAnonymousType: true })
            {
                return false;
            }

            Pieces.Add(new NamePiece(token.Text, IsDeclaredWithin(symbol) ? new BindsToDeclaration(anchorFor(symbol)) : new BindsToOriginal(symbol)));
            return true;
        }

        NameExpectation? ExpectationWithoutDeclaration(SimpleNameSyntax name, ISymbol? symbol) => symbol switch
        {
            IDiscardSymbol => new BindsToDiscard(),
            null when model.GetSymbolInfo(name, cancellationToken).CandidateSymbols.IsEmpty => new BindsToNothing(),
            _ => null,
        };

        bool IsDeclaredWithin(ISymbol symbol)
            => symbol.DeclaringSyntaxReferences.Any(reference => reference.SyntaxTree == declaredWithin.SyntaxTree && declaredWithin.Span.Contains(reference.Span) && !IsMemberItself(reference.Span));

        /// <summary>A copy of a member's code declares its variables again, but not the member, which the code can call.</summary>
        bool IsMemberItself(TextSpan span) => declaredWithin is MemberDeclarationSyntax && declaredWithin.Span == span;
    }
}
