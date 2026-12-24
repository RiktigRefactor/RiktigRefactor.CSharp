using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedUsing;

/// <summary>
/// Remove Unused Using: deletes a <c>using</c> directive (a namespace, an alias, or <c>using static</c>) that the compiler reports as unnecessary.
/// A <c>using</c> directive runs no code, so only name binding can change, and the shared verification checks that every name still binds as before.
/// </summary>
public static class RemoveUnusedUsingRefactoring
{
    public static Task<RefactoringResult> RemoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Remove Unused Using", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => RemoveInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> RemoveInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var directive = root.FindToken(position).Parent?.AncestorsAndSelf().OfType<UsingDirectiveSyntax>().FirstOrDefault();
        if (directive is null || directive.GlobalKeyword.RawKind != 0)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on a `using` directive that is not `global`.");
        }

        var compilation = (await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
        if (!compilation.GetDiagnostics(cancellationToken).Any(diagnostic => diagnostic.Id == "CS8019" && diagnostic.Location.SourceTree == root.SyntaxTree && diagnostic.Location.SourceSpan.IntersectsWith(directive.Span)))
        {
            return Refuse(RefusalCodes.NameIsUsed, "The compiler does not report this `using` directive as unnecessary.");
        }

        if (root.DescendantTrivia().Any(trivia => trivia.IsDirective))
        {
            return Refuse(RefusalCodes.PreprocessorRegion, "The file has preprocessor directives, so code in a configuration that is not compiled might use the directive.");
        }

        var lastName = directive.NamespaceOrType.DescendantTokens().Last(token => token.IsKind(SyntaxKind.IdentifierToken)).ValueText;
        var aliasName = directive.Alias?.Name.Identifier.ValueText ?? lastName;
        if (root.DescendantTrivia().Any(trivia => trivia.HasStructure && trivia.ToFullString().Contains(aliasName, StringComparison.Ordinal)))
        {
            return Refuse(RefusalCodes.NameIsUsed, "A documentation comment mentions the name, and the compiler may not have counted it.");
        }

        if (StatementDeletion.LinesOf(text, directive) is not { } deletion)
        {
            return Refuse(RefusalCodes.UnsupportedLayout, "The directive shares its line with other code.");
        }

        var tree = root.SyntaxTree;
        var removed = directive.Span;
        return await RewriteAndVerify.RunAsync(solution, [SourceEdit.Delete(documentId, deletion)], (name, _) => name.SyntaxTree == tree && removed.Contains(name.Identifier.Span), new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }
}
