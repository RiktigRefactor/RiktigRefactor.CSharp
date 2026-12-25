using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Finds projects without the code that the build generates for them, because a source generator does not load or fails.
/// Roslyn leaves such a generator out without a word, and the project may even compile without its code,
/// which can use what a refactoring changes.
/// </summary>
public static class MissingGeneratedCode
{
    /// <summary>The compiler of the build runs on the .NET of its SDK, which can be newer than the one that the tool runs on.</summary>
    static readonly string UseNewerRuntime =
        $"The generator may need a newer .NET than the {Environment.Version} that the tool runs on: install that version, set the environment variable DOTNET_ROLL_FORWARD=LatestMajor, and try again. If that does not help, update the tool.";

    public static async Task<RefusalReason?> FindProblemAsync(IEnumerable<Project> projects, CancellationToken cancellationToken)
    {
        foreach (var project in projects)
        {
            var generators = new List<ISourceGenerator>();
            foreach (var reference in project.AnalyzerReferences)
            {
                if (FindLoadProblem(project, reference, generators) is { } loadProblem)
                {
                    return loadProblem;
                }
            }

            if (generators.Count > 0 && await FindFailureAsync(project, generators, cancellationToken).ConfigureAwait(false) is { } failure)
            {
                return failure;
            }
        }

        return null;
    }

    /// <summary>Adds the generators in <paramref name="reference"/> to <paramref name="generators"/>, or tells why they can't be loaded. An analyzer that does not load is no problem.</summary>
    static RefusalReason? FindLoadProblem(Project project, AnalyzerReference reference, List<ISourceGenerator> generators)
    {
        if (reference is UnresolvedAnalyzerReference || (reference is AnalyzerFileReference && !File.Exists(reference.FullPath)))
        {
            return Refuse(
                $"`{project.Name}` uses the analyzer or source generator `{reference.FullPath}`, which does not exist, so the tool can't see the code that it may generate.",
                "Run `dotnet build`, which builds a generator that is a project, and `dotnet restore` for one of a package, and try again.");
        }

        if (reference is not AnalyzerFileReference file)
        {
            generators.AddRange(reference.GetGenerators(LanguageNames.CSharp));
            return null;
        }

        // A reference tells only once why it does not load, when it is first asked, which Roslyn may have done. A new one loads the same assembly.
        var failures = new List<AnalyzerLoadFailureEventArgs>();
        var sameFile = new AnalyzerFileReference(file.FullPath, file.AssemblyLoader);
        sameFile.AnalyzerLoadFailed += (_, args) => failures.Add(args);
        generators.AddRange(sameFile.GetGenerators(LanguageNames.CSharp));
        return failures is not [var failure, ..]
            ? null
            : Refuse(
                $"A source generator that `{project.Name}` uses, in `{Path.GetFileName(file.FullPath)}`, does not load, so the tool can't see the code that it generates: {(failure.Exception?.Message ?? failure.Message).Trim()}",
                UseNewerRuntime);
    }

    /// <summary>Runs the generators again, because Roslyn's own run for the project keeps what went wrong to itself.</summary>
    static async Task<RefusalReason?> FindFailureAsync(Project project, List<ISourceGenerator> generators, CancellationToken cancellationToken)
    {
        if (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } compilation)
        {
            return null;
        }

        var generated = new List<SyntaxTree>();
        foreach (var document in await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false))
        {
            generated.Add((await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false))!);
        }

        var options = project.AnalyzerOptions;
        var result = CSharpGeneratorDriver.Create(generators, options.AdditionalFiles, (CSharpParseOptions?)project.ParseOptions, options.AnalyzerConfigOptionsProvider)
            .RunGenerators(compilation.RemoveSyntaxTrees(generated), cancellationToken)
            .GetRunResult();
        foreach (var run in result.Results)
        {
            var error = run.Diagnostics.FirstOrDefault(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error && !diagnostic.IsWarningAsError);
            var problem = run.Exception?.Message ?? (error is null ? null : $"{error.Id}: {error.GetMessage(CultureInfo.InvariantCulture)}");
            if (problem is not null)
            {
                return Refuse(
                    $"The source generator `{run.Generator.GetGeneratorType().Name}` fails in `{project.Name}`, so the tool can't see all the code that it generates: {problem.Trim()}",
                    $"Run `dotnet build`. If the generator fails there too (warning CS8784 or CS8785, or an error of its own), fix that first, and try again. {UseNewerRuntime}");
            }
        }

        return null;
    }

    static RefusalReason Refuse(string message, string suggestion) => new(RefusalCodes.InputHasErrors, message, null, suggestion);
}
