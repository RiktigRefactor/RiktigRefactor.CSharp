using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks source files that a resource file depends on, such as `Texts.cs` next to `Texts.resx`.
/// The build names the embedded resource after the first class in the source file, and the program finds it by that name.
/// </summary>
public static class ResourceNames
{
    public static async Task<RefusalReason?> FindChangeAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var documentId in newSolution.GetChanges(oldSolution).GetProjectChanges().SelectMany(changes => changes.GetChangedDocuments()))
        {
            var oldDocument = oldSolution.GetDocument(documentId)!;
            if (NamesResource(oldDocument)
                && !(await TypeNamesAsync(oldDocument, cancellationToken).ConfigureAwait(false)).SequenceEqual(await TypeNamesAsync(newSolution.GetDocument(documentId)!, cancellationToken).ConfigureAwait(false), StringComparer.Ordinal))
            {
                return new RefusalReason(
                    RefusalCodes.StringNamesSymbol,
                    $"A resource file depends on `{Path.GetFileName(oldDocument.FilePath)}`, so the build names the embedded resource after the first class in it, and code that finds the resource by name would not be updated.",
                    null,
                    null);
            }
        }

        return null;
    }

    static bool NamesResource(Document document)
    {
        if (document.FilePath is not { } path || Path.GetDirectoryName(path) is not { } directory || !Directory.Exists(directory))
        {
            return false;
        }

        var fileName = Path.GetFileName(path);
        return Directory.EnumerateFiles(directory, Path.GetFileNameWithoutExtension(path) + ".*").Any(file => Path.GetExtension(file).ToUpperInvariant() is ".RESX" or ".RESTEXT" or ".RESOURCES" or ".TXT")
            || BuildFiles.Elements(document.Project.FilePath).Any(element => element.Name.LocalName == "DependentUpon"
                && (Path.GetFileName(element.Value.Trim()).Equals(fileName, StringComparison.OrdinalIgnoreCase) || element.Value.Contains("%(", StringComparison.Ordinal))
                && element.Parent?.Name.LocalName == "EmbeddedResource");
    }

    static async Task<List<string>> TypeNamesAsync(Document document, CancellationToken cancellationToken)
    {
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        return [.. root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Select(type => model.GetDeclaredSymbol(type, cancellationToken)!.ToDisplayString())];
    }
}
