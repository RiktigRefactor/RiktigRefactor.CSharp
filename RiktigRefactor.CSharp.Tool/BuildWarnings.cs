using System.ComponentModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>
/// Tells which failures to load a project are only warnings of its build.
/// Roslyn reports the errors and the warnings of the build in the same way, so where there are any, the same build runs once more to tell them apart.
/// </summary>
public static partial class BuildWarnings
{
    /// <summary>The build that Roslyn runs to find out what the compiler gets: these are the properties of its `ProjectBuildManager`.</summary>
    static readonly string[] LoadingBuild =
    [
        "-nologo", "-verbosity:quiet", "-nodeReuse:false", "-target:Compile;CoreCompile",
        "-property:DesignTimeBuild=true", "-property:NonExistentFile=__NonExistentSubDir__\\__NonExistentFile__", "-property:BuildProjectReferences=false", "-property:BuildingProject=false",
        "-property:ProvideCommandLineArgs=true", "-property:SkipCompilerExecution=true", "-property:ContinueOnError=ErrorAndContinue", "-property:ShouldUnsetParentConfigurationAndPlatform=false",
    ];

    /// <summary>The failures that are not the text of a warning, or all of them if the build of a project that they name has an error or can't run.</summary>
    public static async Task<IReadOnlyList<string>> WithoutWarningsAsync(IReadOnlyList<string> failures, Solution solution, CancellationToken cancellationToken)
    {
        var warnings = new List<string>();
        foreach (var project in solution.Projects.Where(project => project.FilePath is { } path && failures.Any(failure => failure.Contains(path, StringComparison.Ordinal))).DistinctBy(project => (project.FilePath, project.Name)))
        {
            if (await FindWarningsAsync(project, cancellationToken).ConfigureAwait(false) is not { } found)
            {
                return failures;
            }

            warnings.AddRange(found);
        }

        return [.. failures.Where(failure => !warnings.Any(warning => failure.EndsWith(": " + warning, StringComparison.Ordinal)))];
    }

    /// <returns>The texts of the warnings, or null if there is an error.</returns>
    static async Task<IEnumerable<string>?> FindWarningsAsync(Project project, CancellationToken cancellationToken)
    {
        // A project with several target frameworks is loaded once for each, with the framework in its name.
        var framework = TargetFrameworkInName().Match(project.Name);
        var start = new ProcessStartInfo("dotnet", ["msbuild", project.FilePath!, .. LoadingBuild, .. framework.Success ? [$"-property:TargetFramework={framework.Groups[1].Value}"] : Array.Empty<string>()])
        {
            WorkingDirectory = Path.GetDirectoryName(project.FilePath)!,
            // As in GitRepository: the input of `riktig-cs mcp` is not the child's to read.
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        try
        {
            using var process = Process.Start(start)!;
            process.StandardInput.Close();
            var output = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var error = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            var lines = (await output.ConfigureAwait(false) + await error.ConfigureAwait(false)).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var reports = lines.Select(line => Report().Match(line)).ToList();
            return process.ExitCode == 0 && reports.All(report => report.Success && report.Groups["kind"].Value == "warning")
                ? reports.Select(report => report.Groups["text"].Value)
                : null;
        }
        catch (Win32Exception)
        {
            return null;
        }
    }

    [GeneratedRegex(@"\((net[^()]*)\)$", RegexOptions.CultureInvariant)]
    private static partial Regex TargetFrameworkInName();

    /// <summary>The form that MSBuild gives errors and warnings: <c>origin : warning CODE: text [project]</c>, where the code can be missing.</summary>
    [GeneratedRegex(@"^.*?\s*: (?<kind>error|warning)( [A-Za-z]+[0-9]+)?\s*: (?<text>.*?)( \[[^\[\]]*\])?$", RegexOptions.CultureInvariant)]
    private static partial Regex Report();
}
