using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

public static class GeneratedSources
{
    /// <summary>Refuses when the change alters what the source generators produce, since that code is outside the verified edits.</summary>
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var oldProject in oldSolution.Projects)
        {
            var newProject = newSolution.GetProject(oldProject.Id);
            var oldGenerated = await GeneratedTextsAsync(oldProject, cancellationToken).ConfigureAwait(false);
            var newGenerated = newProject is null ? [] : await GeneratedTextsAsync(newProject, cancellationToken).ConfigureAwait(false);
            var isUnchanged = oldGenerated.Count == newGenerated.Count
                && oldGenerated.All(pair => newGenerated.TryGetValue(pair.Key, out var text) && text == pair.Value);
            if (!isUnchanged)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"The change alters the source-generated code of project {oldProject.Name}, which can't be verified.",
                    null,
                    null);
            }
        }

        return null;
    }

    static async Task<Dictionary<string, string>> GeneratedTextsAsync(Project project, CancellationToken cancellationToken)
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var generated in await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false))
        {
            texts[generated.FilePath ?? generated.HintName] = (await generated.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString();
        }

        return texts;
    }
}
