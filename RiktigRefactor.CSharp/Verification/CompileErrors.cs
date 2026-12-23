using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.CompiledCode;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>Finds compile errors that a change adds.</summary>
public static class CompileErrors
{
    /// <returns>The first new error of each kind and file, or an empty list.</returns>
    /// <remarks>
    /// A warning is not counted, even where the project treats it as an error: adding or removing one changes nothing the program does, so it is no reason to refuse.
    /// </remarks>
    public static async Task<List<Diagnostic>> FindNewAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        var before = await CountAsync(oldSolution, cancellationToken).ConfigureAwait(false);
        var after = await CountAsync(newSolution, cancellationToken).ConfigureAwait(false);
        return [.. after.Where(pair => pair.Value.Count > (before.TryGetValue(pair.Key, out var old) ? old.Count : 0)).Select(pair => pair.Value.First)];
    }

    /// <summary>
    /// Refuses when the compiler could no longer write an assembly.
    /// Some errors are found only then, such as a missing member that compiled `async` methods call by name.
    /// </summary>
    public static async Task<RefusalReason?> FindNewOnEmitAsync(Solution oldSolution, Solution newSolution, CancellationToken cancellationToken)
    {
        foreach (var project in newSolution.Projects)
        {
            var errors = await EmitErrorsAsync(project, cancellationToken).ConfigureAwait(false);
            if (errors.Count == 0)
            {
                continue;
            }

            var errorsBefore = await EmitErrorsAsync(oldSolution.GetProject(project.Id)!, cancellationToken).ConfigureAwait(false);
            var added = errors.FirstOrDefault(error => errors.Count(other => other.Id == error.Id) > errorsBefore.Count(other => other.Id == error.Id));
            if (added is not null)
            {
                return new RefusalReason(
                    RefusalCodes.WouldIntroduceErrors,
                    $"The change would not compile: {added.Id}: {added.GetMessage(System.Globalization.CultureInfo.InvariantCulture)}",
                    added.Location.IsInSource ? Ranges.FromLocation(added.Location) : null,
                    null);
            }
        }

        return null;
    }

    static async Task<IReadOnlyList<Diagnostic>> EmitErrorsAsync(Project project, CancellationToken cancellationToken)
    {
        var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        return EmittedAssembly.For(compilation!, cancellationToken).Errors;
    }

    static async Task<Dictionary<(string File, string Id), (int Count, Diagnostic First)>> CountAsync(Solution solution, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<(string File, string Id), (int Count, Diagnostic First)>();
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var error in compilation?.GetDiagnostics(cancellationToken).Where(IsError) ?? [])
            {
                var key = (error.Location.SourceTree?.FilePath ?? project.Name, error.Id);
                var existing = counts.TryGetValue(key, out var found) ? found : (Count: 0, First: error);
                counts[key] = (existing.Count + 1, existing.First);
            }
        }

        return counts;
    }

    /// <summary>An error, and not a warning that the project's options make one.</summary>
    public static bool IsError(Diagnostic diagnostic) => diagnostic.Severity == DiagnosticSeverity.Error && !diagnostic.IsWarningAsError;

    /// <summary>
    /// Code that does not compile has no certain meaning, and its errors hide those the change would add,
    /// since the checks after a change can only compare errors before and after.
    /// </summary>
    public static async Task<RefusalReason?> FindInInputAsync(Document document, CancellationToken cancellationToken)
    {
        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var error = compilation?.GetDiagnostics(cancellationToken).FirstOrDefault(IsError);
        return error is null
            ? null
            : new RefusalReason(
                RefusalCodes.InputHasErrors,
                $"The project does not compile, so the meaning of its code can't be known: {error.Id}: {error.GetMessage(System.Globalization.CultureInfo.InvariantCulture)}",
                error.Location.IsInSource ? Ranges.FromLocation(error.Location) : null,
                "Fix the compile errors first.");
    }
}
