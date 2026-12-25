using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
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
        $"The generator may need a newer .NET than the {Environment.Version} that the tool runs on: install that version, set the environment variable DOTNET_ROLL_FORWARD=LatestMajor, and try again, after a restart if the tool runs as an MCP server. If that does not help, update the tool.";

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
        if (failures is [var failure, ..])
        {
            return ExplainLoadFailure(project, file, failure);
        }

        return FindChangedSinceLoaded(file.FullPath, generators) is { } changed
            ? Refuse(
                $"`{changed}`, which generates code for `{project.Name}`, was built again after the tool loaded it, so the tool can't see the code that it generates now.",
                "Restart the MCP server, and try again.")
            : null;
    }

    static RefusalReason ExplainLoadFailure(Project project, AnalyzerFileReference file, AnalyzerLoadFailureEventArgs failure)
    {
        var problem = $"A source generator that `{project.Name}` uses, in `{Path.GetFileName(file.FullPath)}`, does not load, so the tool can't see the code that it generates";
        return failure.ErrorCode == AnalyzerLoadFailureEventArgs.FailureErrorCode.ReferencesNewerCompiler
            ? Refuse(
                $"{problem}: it needs version {failure.ReferencedCompilerVersion} of the compiler, and the tool has {typeof(Compilation).Assembly.GetName().Version}.",
                "Update the tool, or use an earlier version of the generator until there is an update.")
            : Refuse($"{problem}: {(failure.Exception?.Message ?? failure.Message).Trim()}", UseNewerRuntime);
    }

    /// <summary>
    /// A process loads an assembly once, so one that answers several requests goes on with the generator, or the library of it, that it loaded first.
    /// </summary>
    static string? FindChangedSinceLoaded(string path, IEnumerable<ISourceGenerator> generators)
        => generators.Select(generator => generator.GetGeneratorType().Assembly)
            .Distinct()
            .SelectMany(assembly => AssemblyLoadContext.GetLoadContext(assembly) is { } context && context != AssemblyLoadContext.Default ? context.Assemblies : [assembly])
            .Distinct()
            .Select(assembly => (Path: Path.Combine(Path.GetDirectoryName(path)!, assembly.GetName().Name + ".dll"), Loaded: assembly.ManifestModule.ModuleVersionId))
            .Where(file => File.Exists(file.Path) && VersionOf(file.Path) != file.Loaded)
            .Select(file => Path.GetFileName(file.Path))
            .FirstOrDefault();

    static Guid VersionOf(string path)
    {
        using var file = new PEReader(File.OpenRead(path));
        var metadata = file.GetMetadataReader();
        return metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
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
                var advice = "Run `dotnet build`. If the generator fails there too (warning CS8784 or CS8785, or an error of its own), fix that first, and try again.";
                return Refuse(
                    $"The source generator `{run.Generator.GetGeneratorType().Name}` fails in `{project.Name}`, so the tool can't see all the code that it generates: {problem.Trim()}",
                    IsAboutMissingCode(run.Exception) ? $"{advice} {UseNewerRuntime}" : advice);
            }
        }

        return null;
    }

    /// <summary>True if the generator found no assembly, type or member of the version it needs, as on a .NET that is too old for it.</summary>
    static bool IsAboutMissingCode(Exception? exception)
        => exception is IOException or TypeLoadException or MissingMemberException || (exception?.InnerException is { } inner && IsAboutMissingCode(inner));

    static RefusalReason Refuse(string message, string suggestion) => new(RefusalCodes.InputHasErrors, message, null, suggestion);
}
