using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>Where code that this configuration leaves out could use a declaration.</summary>
public static class PlacesOfUses
{
    /// <summary>
    /// The nodes in which code can use <paramref name="symbol"/> or something it could be confused with.
    /// A local, a label, a query variable, and a parameter of a lambda or local function have a meaning only in the member that declares them.
    /// Everything else, such as a parameter of a method, which a named argument can name, can be used in any file.
    /// </summary>
    public static async Task<IReadOnlyList<SyntaxNode>> FindAsync(Solution solution, ISymbol symbol, CancellationToken cancellationToken)
    {
        if (await FindOnlyMemberAsync(solution, symbol, cancellationToken).ConfigureAwait(false) is { } member && !IsPartlyConditional(member))
        {
            return [member];
        }

        var roots = new List<SyntaxNode>();
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            if (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is { } root)
            {
                roots.Add(root);
            }
        }

        return roots;
    }

    /// <summary>The member in which <paramref name="symbol"/> is declared, if only code in that member can use it; otherwise null.</summary>
    public static async Task<MemberDeclarationSyntax?> FindOnlyMemberAsync(Solution solution, ISymbol symbol, CancellationToken cancellationToken)
        => IsOnlyKnownInItsMember(symbol) && symbol.DeclaringSyntaxReferences is [var reference] && SymbolIdentity.RegularDocumentId(solution, reference.SyntaxTree) is not null
            ? (await reference.GetSyntaxAsync(cancellationToken).ConfigureAwait(false)).Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault(ancestor => ancestor is not GlobalStatementSyntax)
            : null;

    static bool IsOnlyKnownInItsMember(ISymbol symbol)
        => symbol is ILocalSymbol or ILabelSymbol or IRangeVariableSymbol
            or IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction } };

    /// <summary>Whether an `#if` around only a part of the member, such as its last brace, could give it another end or beginning in another configuration.</summary>
    static bool IsPartlyConditional(MemberDeclarationSyntax member)
        => member.SyntaxTree.GetRoot().DescendantTrivia(descendIntoTrivia: true)
            .Select(trivia => trivia.GetStructure())
            .OfType<IfDirectiveTriviaSyntax>()
            .Select(directive => directive.GetRelatedDirectives())
            .Select(directives => (Start: directives[0].SpanStart, directives[^1].Span.End))
            .Any(region => (region.Start < member.SpanStart && member.SpanStart < region.End && region.End < member.Span.End)
                || (member.SpanStart < region.Start && region.Start < member.Span.End && member.Span.End < region.End));
}
