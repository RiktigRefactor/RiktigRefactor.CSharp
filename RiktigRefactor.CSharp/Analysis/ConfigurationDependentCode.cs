using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds code that another build configuration may compile differently: an `#if` or `#elif` whose condition depends on a symbol that can differ between configurations, such as `DEBUG`.
/// Only one configuration is loaded, and code it does not compile can change the types and members that any code binds to, so what was checked in this one may not hold in another.
/// The symbols of the target framework and platform are the same in every configuration, and every target framework is loaded, and so are symbols a file defines or undefines itself.
/// </summary>
public static class ConfigurationDependentCode
{
    static readonly Regex FrameworkSymbol = new(
        @"^(NET|NETCOREAPP|NETSTANDARD|NETFRAMEWORK|WINDOWS|ANDROID|IOS|MACCATALYST|MACOS|OSX|TVOS|BROWSER|WASI|LINUX|FREEBSD)(\d+(_\d+)*)?(_OR_GREATER)?$",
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
                if (Find(await tree.GetRootAsync(cancellationToken).ConfigureAwait(false)) is { } directive)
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
        return directives.FirstOrDefault(directive => directive switch
        {
            IfDirectiveTriviaSyntax ifDirective => DependsOnConfiguration(ifDirective.Condition, definedInFile),
            ElifDirectiveTriviaSyntax elifDirective => DependsOnConfiguration(elifDirective.Condition, definedInFile),
            _ => false,
        });
    }

    static bool DependsOnConfiguration(ExpressionSyntax condition, HashSet<string> definedInFile)
        => condition.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(name => name.Identifier.ValueText)
            .Any(symbol => !FrameworkSymbol.IsMatch(symbol) && !definedInFile.Contains(symbol));
}
