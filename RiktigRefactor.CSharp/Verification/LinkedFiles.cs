using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

public static class LinkedFiles
{
    /// <summary>Refuses when copies of a file linked into several projects would end up with different text, which can't be written back.</summary>
    public static async Task<RefusalReason?> FindDivergingAsync(Solution newSolution, CancellationToken cancellationToken)
    {
        var documentsByPath = newSolution.Projects.SelectMany(project => project.Documents)
            .Where(document => document.FilePath is not null)
            .GroupBy(document => document.FilePath!, StringComparer.Ordinal)
            .Where(group => group.Count() > 1);
        foreach (var linked in documentsByPath)
        {
            var texts = new HashSet<string>(StringComparer.Ordinal);
            foreach (var document in linked)
            {
                texts.Add((await document.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString());
            }

            if (texts.Count > 1)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"`{linked.Key}` is shared by several projects, and the change would change it differently in each.",
                    null,
                    null);
            }
        }

        return null;
    }
}
