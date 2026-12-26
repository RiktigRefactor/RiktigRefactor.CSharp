using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds code that another build configuration may compile differently: an `#if` or `#elif` whose condition depends on a symbol that can differ between configurations, such as `DEBUG`.
/// Only one configuration is loaded, and code it does not compile can change the types and members that any code binds to, so what was checked in this one may not hold in another.
/// It can't where the file has the same declarations in every configuration (<see cref="DeclarationsByConfiguration"/>): then it matters only in the member that has the directive.
/// The symbols that the SDK alone defines, or the build files whatever the configuration is, are the same in every configuration (<see cref="SdkSymbols"/>), and every target framework is loaded, and so are symbols a file defines or undefines itself.
/// </summary>
public static class ConfigurationDependentCode
{
    /// <param name="consequence">What could go wrong in another configuration, as the end of a sentence.</param>
    public static async Task<RefusalReason?> FindRefusalAsync(Project project, string consequence, CancellationToken cancellationToken)
    {
        var directive = await FindAsync(project, cancellationToken).ConfigureAwait(false);
        return directive is null
            ? null
            : new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                $"`{directive.ToString().Trim()}` may compile other code in another configuration, which can change the types and members that code uses there, and only this configuration can be checked, so {consequence}.",
                Ranges.FromSpan(directive.SyntaxTree, directive.Span),
                "Refactor in a project whose conditional code depends only on the target framework.");
    }

    /// <summary>The first such directive in the project or a project it references, directly or not, or null.</summary>
    public static async Task<DirectiveTriviaSyntax?> FindAsync(Project project, CancellationToken cancellationToken)
    {
        var visited = new HashSet<ProjectId>();
        var pending = new Stack<Project>([project]);
        while (pending.TryPop(out var current))
        {
            if (!visited.Add(current.Id))
            {
                continue;
            }

            var sdkSymbols = SdkSymbols.Of(current);
            var compilation = await current.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var tree in compilation?.SyntaxTrees ?? [])
            {
                if (Find(await tree.GetRootAsync(cancellationToken).ConfigureAwait(false), sdkSymbols) is { } directive && !DeclarationsByConfiguration.AreTheSame(tree, sdkSymbols.MayDiffer, cancellationToken))
                {
                    return directive;
                }
            }

            foreach (var reference in current.ProjectReferences)
            {
                if (current.Solution.GetProject(reference.ProjectId) is { } referenced)
                {
                    pending.Push(referenced);
                }
            }
        }

        return null;
    }

    /// <summary>Refuses if a member of which the refactoring changes the body has other code in another configuration.</summary>
    /// <param name="node">Code in the member.</param>
    /// <param name="solution">What the code is in.</param>
    public static RefusalReason? FindInMember(SyntaxNode node, Solution solution)
    {
        var member = node.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault(ancestor => ancestor is not GlobalStatementSyntax) ?? node.SyntaxTree.GetRoot();
        return Find(member, SdkSymbolsFor(node.SyntaxTree, solution)) is { } directive
            ? new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                $"`{directive.ToString().Trim()}` gives the member other code in another configuration, which can't be checked.",
                Ranges.FromSpan(directive.SyntaxTree, directive.Span),
                null)
            : null;
    }

    /// <summary>True if another configuration may compile other code in <paramref name="tree"/>.</summary>
    public static bool IsIn(SyntaxTree tree, Solution solution, CancellationToken cancellationToken) => Find(tree.GetRoot(cancellationToken), SdkSymbolsFor(tree, solution)) is not null;

    /// <summary>None for a file that no project has as a document, such as one that a source generator makes.</summary>
    static SdkSymbols SdkSymbolsFor(SyntaxTree tree, Solution solution) => SdkSymbols.Of(solution.GetDocument(tree)?.Project);

    static DirectiveTriviaSyntax? Find(SyntaxNode root, SdkSymbols sdkSymbols)
    {
        if (!root.ContainsDirectives)
        {
            return null;
        }

        var directives = root.DescendantTrivia(descendIntoTrivia: true).Select(trivia => trivia.GetStructure()).OfType<DirectiveTriviaSyntax>().ToList();
        var definedInFile = directives.OfType<DefineDirectiveTriviaSyntax>().Select(define => define.Name.ValueText)
            .Concat(directives.OfType<UndefDirectiveTriviaSyntax>().Select(undefine => undefine.Name.ValueText))
            .ToHashSet(StringComparer.Ordinal);
        return directives.OfType<BranchingDirectiveTriviaSyntax>()
            .FirstOrDefault(directive => directive.GetRelatedDirectives().OfType<ConditionalDirectiveTriviaSyntax>().Any(related => DependsOnConfiguration(related.Condition, definedInFile, sdkSymbols)));
    }

    static bool DependsOnConfiguration(ExpressionSyntax condition, HashSet<string> definedInFile, SdkSymbols sdkSymbols)
        => condition.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(name => name.Identifier.ValueText)
            .Any(symbol => sdkSymbols.MayDiffer(symbol) && !definedInFile.Contains(symbol));
}
