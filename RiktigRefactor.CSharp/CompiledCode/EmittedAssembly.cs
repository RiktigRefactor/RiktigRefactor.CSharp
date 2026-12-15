using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>The assembly that the compiler writes for a project, or the errors that stop it.</summary>
public class EmittedAssembly
{
    static readonly ConditionalWeakTable<Compilation, EmittedAssembly> Emitted = [];

    EmittedAssembly(ImmutableArray<byte>? image, IReadOnlyList<Diagnostic> errors)
    {
        Image = image;
        Errors = errors;
    }

    /// <summary>Null when there are errors.</summary>
    public ImmutableArray<byte>? Image { get; }

    public IReadOnlyList<Diagnostic> Errors { get; }

    public static EmittedAssembly For(Compilation compilation, CancellationToken cancellationToken)
        => Emitted.GetValue(compilation, key => Emit(key, cancellationToken));

    static EmittedAssembly Emit(Compilation compilation, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream();
        var result = WithoutWarningsAsErrors(compilation).Emit(stream, cancellationToken: cancellationToken);
        var errors = result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();
        return new EmittedAssembly(result.Success ? ImmutableArray.Create(stream.ToArray()) : null, errors);
    }

    /// <summary>A warning changes nothing the program does, so one that the project's options make an error must not stop the assembly from being written and compared.</summary>
    static Compilation WithoutWarningsAsErrors(Compilation compilation)
    {
        var options = compilation.Options;
        var hasWarningsAsErrors = options.GeneralDiagnosticOption == ReportDiagnostic.Error || options.SpecificDiagnosticOptions.ContainsValue(ReportDiagnostic.Error);
        if (!hasWarningsAsErrors)
        {
            return compilation;
        }

        var specific = options.SpecificDiagnosticOptions.ToDictionary(pair => pair.Key, pair => pair.Value == ReportDiagnostic.Error ? ReportDiagnostic.Warn : pair.Value);
        return compilation.WithOptions(options.WithGeneralDiagnosticOption(ReportDiagnostic.Default).WithSpecificDiagnosticOptions(specific));
    }
}
