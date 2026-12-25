using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Throws when the project has an additional file named <c>Throws.marker</c>, and reports an error when it has one named <c>ReportsError.marker</c>.</summary>
/// <remarks>Only loaded into test workspaces, never into a real compiler, so the analyzer packaging rules don't apply.</remarks>
#pragma warning disable RS1036, RS1038, RS1041, RS2008
[Generator]
public class FailingSourceGenerator : IIncrementalGenerator
#pragma warning restore RS1036, RS1038, RS1041
{
    static readonly DiagnosticDescriptor NoTemplate = new("TEST001", "No template", "There is no template", "Test", DiagnosticSeverity.Error, isEnabledByDefault: true);
#pragma warning restore RS2008

    public void Initialize(IncrementalGeneratorInitializationContext context)
        => context.RegisterSourceOutput(context.AdditionalTextsProvider, (output, file) =>
        {
            switch (Path.GetFileName(file.Path))
            {
                case "Throws.marker":
                    throw new InvalidOperationException("The template is broken.");
                case "ReportsError.marker":
                    output.ReportDiagnostic(Diagnostic.Create(NoTemplate, Location.None));
                    break;
            }
        });
}
