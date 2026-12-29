using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>When the project has an additional file named <c>TextLength.marker</c>, emits the length of all source files, as a generator does that names places in a file.</summary>
/// <remarks>Only loaded into test workspaces, never into a real compiler, so the analyzer packaging rules don't apply.</remarks>
#pragma warning disable RS1036, RS1038, RS1041
[Generator]
public class TextLengthSourceGenerator : IIncrementalGenerator
#pragma warning restore RS1036, RS1038, RS1041
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var length = context.CompilationProvider.Select((compilation, _) => compilation.SyntaxTrees.Sum(tree => tree.Length));
        var hasMarker = context.AdditionalTextsProvider.Where(file => Path.GetFileName(file.Path) == "TextLength.marker").Collect();
        context.RegisterSourceOutput(length.Combine(hasMarker), (output, pair) =>
        {
            if (pair.Right.Length > 0)
            {
                output.AddSource("TextLength.g.cs", $"static class TextLength {{ public const int All = {pair.Left}; }}");
            }
        });
    }
}
