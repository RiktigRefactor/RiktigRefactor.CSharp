using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds code that another build configuration may compile differently: an `#if` or `#elif` whose condition depends on a symbol that can differ between configurations, such as `DEBUG`.
/// Only one configuration is loaded, and code it does not compile can change the types and members that any code binds to, so what was checked in this one may not hold in another.
/// It can't where the file has the same declarations in every configuration (<see cref="DeclarationsByConfiguration"/>): then it matters only in the member that has the directive.
/// The symbols that the SDK defines for the target framework and its platform are the same in every configuration, and every target framework is loaded, and so are symbols a file defines or undefines itself.
/// </summary>
public static class ConfigurationDependentCode
{
    /// <summary>
    /// What the SDK's targets named <c>Generate...DefineConstants</c> define, in <c>Microsoft.NET.Sdk.BeforeCommon.targets</c>.
    /// The platforms are those that a target framework can name, as <c>net10.0-ios</c>: each <c>SdkSupportedTargetPlatformIdentifier</c>, of which all but Windows come with a workload, and `browser` and `wasi`, which the WebAssembly workloads support.
    /// Others, such as `LINUX`, are not among them, so a project that uses one defines it itself.
    /// </summary>
    static readonly Regex FrameworkSymbol = new(
        @"^(NETFRAMEWORK|NET(\d+(_\d+)*(_OR_GREATER)?)?|(NETCOREAPP|NETSTANDARD|WINDOWS|ANDROID|IOS|MACCATALYST|MACOS|TVOS|BROWSER|WASI)(\d+(_\d+)*(_OR_GREATER)?)?)$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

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

            var compilation = await current.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var tree in compilation?.SyntaxTrees ?? [])
            {
                if (Find(await tree.GetRootAsync(cancellationToken).ConfigureAwait(false)) is { } directive && !DeclarationsByConfiguration.AreTheSame(tree, MayDiffer, cancellationToken))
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
    public static RefusalReason? FindInMember(SyntaxNode node)
    {
        var member = node.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault(ancestor => ancestor is not GlobalStatementSyntax) ?? node.SyntaxTree.GetRoot();
        return Find(member) is { } directive
            ? new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                $"`{directive.ToString().Trim()}` gives the member other code in another configuration, which can't be checked.",
                Ranges.FromSpan(directive.SyntaxTree, directive.Span),
                null)
            : null;
    }

    /// <summary>True if another configuration may compile other code in <paramref name="root"/>.</summary>
    public static bool IsIn(SyntaxNode root) => Find(root) is not null;

    static DirectiveTriviaSyntax? Find(SyntaxNode root)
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
            .FirstOrDefault(directive => directive.GetRelatedDirectives().OfType<ConditionalDirectiveTriviaSyntax>().Any(related => DependsOnConfiguration(related.Condition, definedInFile)));
    }

    static bool DependsOnConfiguration(ExpressionSyntax condition, HashSet<string> definedInFile)
        => condition.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(name => name.Identifier.ValueText)
            .Any(symbol => MayDiffer(symbol) && !definedInFile.Contains(symbol));

    static bool MayDiffer(string symbol) => !FrameworkSymbol.IsMatch(symbol);
}
