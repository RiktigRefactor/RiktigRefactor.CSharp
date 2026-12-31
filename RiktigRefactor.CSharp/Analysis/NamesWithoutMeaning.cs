using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds names in code about which the compiler's API tells nothing, though the compiler gives them a meaning, such as a member in the size of a `fixed` buffer.
/// What finds references misses such a name, and a check that compares what every name means before and after sees nothing before and nothing after, and takes that for no change.
/// So nothing is known about a name that is written there, and a refactoring that gives that name another meaning anywhere is refused.
/// </summary>
public static class NamesWithoutMeaning
{
    /// <summary>Refuses when one of <paramref name="names"/> is written where an expression is and the compiler's API tells neither what it means nor that it means nothing.</summary>
    public static async Task<RefusalReason?> FindAsync(Solution solution, IReadOnlyCollection<string> names, CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var document in project.Documents.Concat(generated))
            {
                var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
                var written = root.DescendantNodes().OfType<SimpleNameSyntax>().Where(name => names.Contains(name.Identifier.ValueText) && name.Parent is not (NameColonSyntax or NameEqualsSyntax)).ToList();
                if (written.Count == 0)
                {
                    continue;
                }

                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                if (written.FirstOrDefault(name => HasNoMeaning(model, name, cancellationToken)) is { } unknown)
                {
                    return new RefusalReason(
                        RefusalCodes.BindingWouldChange,
                        $"The compiler does not tell what `{unknown.Identifier.ValueText}` refers to in `{ShortText.Of(unknown.Parent!)}`, so a change of what it means there would not be noticed.",
                        Ranges.FromSpan(unknown.SyntaxTree, unknown.Span),
                        null);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// The API gives a reason where it knows why a name has no meaning, such as one that is bound when the program runs, which <see cref="DynamicAccess"/> finds.
    /// A name that the compiler finds nothing for is an error, in the expression that it is in, and other checks compare the errors.
    /// </summary>
    static bool HasNoMeaning(SemanticModel model, SimpleNameSyntax name, CancellationToken cancellationToken)
        => model.GetSymbolInfo(name, cancellationToken) is { Symbol: null, CandidateSymbols.IsEmpty: true, CandidateReason: CandidateReason.None }
            && model.GetTypeInfo(name, cancellationToken).Type is null or IErrorTypeSymbol
            && !model.GetDiagnostics(name.AncestorsAndSelf().TakeWhile(node => node is ExpressionSyntax).Last().Span, cancellationToken).Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
}
