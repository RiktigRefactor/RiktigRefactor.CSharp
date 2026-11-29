using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>When the project has an additional file named <c>TypeNames.marker</c>, emits a class listing the names of all classes, without mentioning any of them in its own code.</summary>
/// <remarks>Only loaded into test workspaces, never into a real compiler, so the analyzer packaging rules don't apply.</remarks>
#pragma warning disable RS1036, RS1038, RS1041
[Generator]
public class TypeNamesSourceGenerator : IIncrementalGenerator
#pragma warning restore RS1036, RS1038, RS1041
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var typeNames = context.SyntaxProvider
            .CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (syntaxContext, _) => ((ClassDeclarationSyntax)syntaxContext.Node).Identifier.ValueText)
            .Collect();
        var hasMarker = context.AdditionalTextsProvider
            .Where(file => Path.GetFileName(file.Path) == "TypeNames.marker")
            .Collect();
        context.RegisterSourceOutput(typeNames.Combine(hasMarker), (output, pair) =>
        {
            if (pair.Right.Length > 0)
            {
                output.AddSource("TypeNames.g.cs", $"static class TypeNames {{ public const string All = \"{string.Join(",", pair.Left.OrderBy(name => name, StringComparer.Ordinal))}\"; }}");
            }
        });
    }
}
