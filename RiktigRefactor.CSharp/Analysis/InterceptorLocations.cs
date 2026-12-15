using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds <c>[InterceptsLocation]</c> in the files of the workspace, by any mention of its name, so that an alias of it counts too.
/// It names the call to replace by its position in a file, so any edit above the call, or beside it, can make it name another call.
/// A source generator writes the attribute again for the changed files.
/// </summary>
public static class InterceptorLocations
{
    public static async Task<RefusalReason?> FindAsync(Solution solution, CancellationToken cancellationToken)
    {
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var mention = root?.DescendantTokens().FirstOrDefault(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText is "InterceptsLocation" or "InterceptsLocationAttribute") ?? default;
            if (mention != default)
            {
                return new RefusalReason(
                    RefusalCodes.UnsupportedConstruct,
                    "An interceptor names the call it replaces by its position, which the change could give to another call.",
                    Ranges.FromLocation(mention.GetLocation()),
                    null);
            }
        }

        return null;
    }
}
