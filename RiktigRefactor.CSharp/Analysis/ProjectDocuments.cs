using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

public static class ProjectDocuments
{
    /// <summary>The documents of the project, followed by those that its source generators make.</summary>
    public static async Task<IEnumerable<Document>> GetDocumentsWithGeneratedAsync(this Project project, CancellationToken cancellationToken)
    {
        var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
        return project.Documents.Concat(generated);
    }
}
