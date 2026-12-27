using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Writes the empty <c>if</c> at the cursor, with no preconditions and no verification.</summary>
public static class NaiveIntroduceEmptyConditional
{
    public static async Task<Solution> IntroduceAsync(Solution solution, DocumentId documentId, int position, string condition)
    {
        var text = await solution.GetDocument(documentId)!.GetTextAsync();
        return solution.WithDocumentText(documentId, text.WithChanges(new TextChange(new TextSpan(position, 0), $"if ({condition}) {{ }} else {{ }} ")));
    }
}
