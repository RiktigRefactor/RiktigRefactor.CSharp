using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds <c>[InterceptsLocation]</c> in the files of the workspace.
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
            var attribute = root?.DescendantNodes().OfType<AttributeSyntax>().FirstOrDefault(candidate => candidate.Name.ToString().Split('.', ':')[^1] is "InterceptsLocation" or "InterceptsLocationAttribute");
            if (attribute is not null)
            {
                return new RefusalReason(
                    RefusalCodes.UnsupportedConstruct,
                    "An interceptor names the call it replaces by its position, which the change could give to another call.",
                    Ranges.FromSpan(attribute.SyntaxTree, attribute.Span),
                    null);
            }
        }

        return null;
    }
}
