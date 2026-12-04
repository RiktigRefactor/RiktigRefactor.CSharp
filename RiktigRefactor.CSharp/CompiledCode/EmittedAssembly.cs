using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>The assembly that the compiler writes for a project, or the errors that stop it.</summary>
public class EmittedAssembly
{
    static readonly ConditionalWeakTable<Compilation, EmittedAssembly> Emitted = new();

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
        var result = compilation.Emit(stream, cancellationToken: cancellationToken);
        var errors = result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();
        return new EmittedAssembly(result.Success ? ImmutableArray.Create(stream.ToArray()) : null, errors);
    }
}
