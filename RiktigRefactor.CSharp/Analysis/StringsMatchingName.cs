using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds strings that may name a symbol for reflection, which no refactoring can update safely.</summary>
public static class StringsMatchingName
{
    public static async Task<List<Warning>> FindAsync(Solution solution, string name, string message, CancellationToken cancellationToken)
    {
        var warnings = new List<Warning>();
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var matches = root?.DescendantTokens().Where(token => token.IsKind(SyntaxKind.StringLiteralToken) && token.ValueText == name) ?? [];
            warnings.AddRange(matches.Select(token => new Warning(WarningCodes.StringMatchesOldName, message, Ranges.FromSpan(token.SyntaxTree!, token.Span))));
        }

        return warnings;
    }
}
