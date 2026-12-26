using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>Inlines every call of a method, one after another, each checked like a single one, and then deletes the method.</summary>
public static class InlineAllCalls
{
    public static async Task<RefactoringResult> InlineAsync(Solution solution, DocumentId documentId, int position, IReadOnlyDictionary<string, string> newLocalNames, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var cursor = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(cursor.Document.FilePath ?? cursor.Document.Name, cursor.Text, new TextSpan(position, 0));
        if (FindMethod(cursor, cancellationToken) is not { } symbol)
        {
            return RefactoringResult.Refuse(cursor.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on the name of a call or of the declaration of a method."));
        }

        var (method, problem) = await InlinedMethod.FindAsync(solution, symbol, location, cancellationToken).ConfigureAwait(false);
        if (method is null)
        {
            return RefactoringResult.Refuse(problem!);
        }

        if (await MethodTargets.ImplementsInterfaceMemberAsync(solution, method.Symbol, cancellationToken).ConfigureAwait(false))
        {
            return RefactoringResult.Refuse(RefusalCodes.DynamicDispatch, "The method implements a member of an interface, so it can't be deleted.", location);
        }

        if (await MemberLookups.FindAsync(solution, method.Symbol, cancellationToken).ConfigureAwait(false) is { } lookup)
        {
            return RefactoringResult.Refuse(lookup);
        }

        var methodDocument = solution.GetDocumentId(method.Declaration.SyntaxTree)!;
        var current = solution;
        var warnings = new List<Warning>();
        while (true)
        {
            var declaration = await FindDeclarationAsync(current, methodDocument, method, cancellationToken).ConfigureAwait(false);
            var references = await MethodTargets.FindReferenceLocationsAsync(current, declaration.Symbol, cancellationToken).ConfigureAwait(false);
            if (references.Find(reference => reference.SourceTree == declaration.Syntax.SyntaxTree && declaration.Syntax.Span.Contains(reference.SourceSpan)) is { } recursion)
            {
                return RefactoringResult.Refuse(RefusalCodes.UnsupportedConstruct, $"`{method.Symbol.Name}` calls itself, so inlining would always leave a call of it.", Ranges.FromLocation(recursion));
            }

            if (references.Count == 0)
            {
                return await DeleteAsync(solution, current, methodDocument, declaration.Syntax, method, warnings, cancellationToken).ConfigureAwait(false);
            }

            // An inlined call moves only what comes after its statement, so the last one of a file goes first.
            var next = references.OrderBy(reference => reference.SourceTree!.FilePath, StringComparer.Ordinal).ThenBy(reference => reference.SourceSpan.Start).Last();
            if (current.GetDocumentId(next.SourceTree) is not { } caller || InlineFunctionRefactoring.FindCall(await next.SourceTree!.GetRootAsync(cancellationToken).ConfigureAwait(false), next.SourceSpan.Start) is null)
            {
                return RefactoringResult.Refuse(RefusalCodes.MethodGroupReference, $"`{method.Symbol.Name}` is used here in another way than by calling it, or in generated code, so it can't be deleted.", Ranges.FromLocation(next));
            }

            var result = await InlineFunctionRefactoring.InlineCallAsync(current, caller, next.SourceSpan.Start, newLocalNames, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
            if (result.Status != RefactoringStatus.Success)
            {
                return result;
            }

            warnings.AddRange(result.Warnings);
            current = result.NewSolution!;
        }
    }

    static IMethodSymbol? FindMethod(CursorContext cursor, CancellationToken cancellationToken)
    {
        var token = cursor.Root.FindToken(cursor.Position);
        return token.Parent is MethodDeclarationSyntax declaration && declaration.Identifier == token
            ? cursor.Model.GetDeclaredSymbol(declaration, cancellationToken)
            : InlineFunctionRefactoring.FindCall(cursor.Root, cursor.Position) is { } call ? cursor.Model.GetSymbolInfo(call, cancellationToken).Symbol as IMethodSymbol : null;
    }

    /// <summary>The method after some calls are inlined, which can have moved it, but not among the methods of its file.</summary>
    static async Task<(MethodDeclarationSyntax Syntax, IMethodSymbol Symbol)> FindDeclarationAsync(Solution solution, DocumentId documentId, InlinedMethod method, CancellationToken cancellationToken)
    {
        static List<MethodDeclarationSyntax> MethodsOf(SyntaxNode root) => [.. root.DescendantNodes().OfType<MethodDeclarationSyntax>()];
        var document = solution.GetDocument(documentId)!;
        var index = MethodsOf(await method.Declaration.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false)).IndexOf(method.Declaration);
        var syntax = MethodsOf((await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!)[index];
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        return (syntax, model.GetDeclaredSymbol(syntax, cancellationToken)!);
    }

    static async Task<RefactoringResult> DeleteAsync(Solution original, Solution inlined, DocumentId documentId, MethodDeclarationSyntax declaration, InlinedMethod method, List<Warning> warnings, CancellationToken cancellationToken)
    {
        var span = declaration.FullSpan;
        var next = declaration.GetLastToken().GetNextToken();
        if (declaration.GetFirstToken().GetPreviousToken().IsKind(SyntaxKind.OpenBraceToken) && next.LeadingTrivia is [var first, ..] && first.IsKind(SyntaxKind.EndOfLineTrivia))
        {
            span = TextSpan.FromBounds(span.Start, first.FullSpan.End);
        }

        if (declaration.GetLeadingTrivia().Concat(declaration.GetTrailingTrivia()).Any(trivia => trivia.IsDirective))
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(declaration, RefusalCodes.PreprocessorRegion, "A directive next to the method would be deleted with it."));
        }

        var deleted = await RewriteAndVerify.RunAsync(
            inlined,
            [SourceEdit.Delete(documentId, span)],
            (name, _) => name.SyntaxTree == declaration.SyntaxTree && span.Contains(name.Identifier.Span),
            allowCallerInfoChanges: false,
            RewriteAndVerify.DispatchChecks,
            cancellationToken).ConfigureAwait(false);
        if (deleted.Status != RefactoringStatus.Success)
        {
            return deleted;
        }

        var lostComments = await FindLostCommentsAsync(deleted.NewSolution!, method.Declaration, cancellationToken).ConfigureAwait(false);
        var name = method.Symbol.Name;
        var strings = await StringsMatchingName.FindAsync(original, name, $"A string equals the name `{name}` of the deleted method. If it's used for reflection or serialization, it no longer finds the method.", cancellationToken).ConfigureAwait(false);
        return (deleted with { Edits = await Edits.ComputeAsync(original, deleted.NewSolution!, cancellationToken).ConfigureAwait(false), Warnings = [.. lostComments] })
            .WithWarnings(warnings)
            .WithWarnings(strings)
            .WithWarnings(OutsideVisibility.FindWarnings([method.Symbol], "where calls of it would no longer find it"));
    }

    /// <summary>The comments of the method that no copy of its body has, where they are before the change.</summary>
    static async Task<IEnumerable<Warning>> FindLostCommentsAsync(Solution result, MethodDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        var kept = new HashSet<string>(StringComparer.Ordinal);
        foreach (var document in result.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            kept.UnionWith(root!.DescendantTrivia().Where(Comments.IsComment).Select(Comments.TextOf));
        }

        return declaration.DescendantTrivia().Where(comment => Comments.IsComment(comment) && !kept.Contains(Comments.TextOf(comment))).Select(LostComments.WarningAbout);
    }
}
