using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Reports whether the tool can refactor in a workspace. Changes nothing.</summary>
public static class DoctorCommand
{
    public const string Skipped = "skipped";

    static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    public static Environment CurrentEnvironment(IReadOnlyList<Refactoring> refactorings)
    {
        Func<string, string?> getVariable = System.Environment.GetEnvironmentVariable;
        return new Environment(
            ReportIssueCommand.ToolVersion(),
            RuntimeInformation.OSDescription,
            RuntimeInformation.FrameworkDescription,
            System.Environment.CurrentDirectory,
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),
            getVariable,
            cancellationToken => NewerVersion.FetchDistTagsAsync(ReportIssueCommand.ToolName, getVariable, cancellationToken),
            LoadWorkspaceAsync,
            refactorings);
    }

    public static async Task<int> RunAsync(string? workspace, bool json, Environment environment, TextWriter standardOutput, CancellationToken cancellationToken)
    {
        var report = await CheckAsync(workspace, environment, cancellationToken).ConfigureAwait(false);
        await standardOutput.WriteAsync(json ? JsonSerializer.Serialize(report, JsonOptions) + "\n" : Render(report), cancellationToken).ConfigureAwait(false);
        return report.Workspace.Status == "failed" ? RefactoringCommand.ExitError : RefactoringCommand.ExitSuccess;
    }

    public static async Task<Report> CheckAsync(string? workspace, Environment environment, CancellationToken cancellationToken)
    {
        var newerVersion = await CheckNewerVersionAsync(environment, cancellationToken).ConfigureAwait(false);
        var workspaceSection = await CheckWorkspaceAsync(workspace, environment, cancellationToken).ConfigureAwait(false);
        var git = await CheckGitAsync(workspace, environment).ConfigureAwait(false);
        return new Report(
            new ToolSection(ReportIssueCommand.ToolName, environment.ToolVersion, environment.OperatingSystem, environment.Runtime),
            newerVersion,
            workspaceSection,
            environment.Refactorings,
            git,
            CheckSkill(environment));
    }

    static async Task<NewerVersionSection> CheckNewerVersionAsync(Environment environment, CancellationToken cancellationToken)
    {
        if (NewerVersion.ReasonToSkip(environment.ToolVersion, environment.GetVariable) is { } reason)
        {
            return new NewerVersionSection(Skipped, $"not checked: {reason}");
        }

        try
        {
            var distTags = await environment.FetchDistTags(cancellationToken).ConfigureAwait(false);
            return NewerVersion.Of(environment.ToolVersion, distTags) is { } newer
                ? new NewerVersionSection("available", $"{ReportIssueCommand.ToolName} {newer.Version} is available; this is {environment.ToolVersion}. Update with: npm install --global {ReportIssueCommand.ToolName}@{newer.Tag}", newer.Version, newer.Tag)
                : new NewerVersionSection("current", "no newer version on npm");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
        {
            return new NewerVersionSection("error", $"could not ask the npm registry: {exception.Message}");
        }
    }

    static async Task<WorkspaceSection> CheckWorkspaceAsync(string? workspace, Environment environment, CancellationToken cancellationToken)
    {
        if (workspace is null)
        {
            return new WorkspaceSection(Skipped, null, null, "no --workspace given, so the workspace and git checks were skipped", null);
        }

        var path = Path.GetFullPath(workspace, environment.CurrentDirectory);
        if (!File.Exists(path))
        {
            // The C# tool needs no build file beyond the workspace itself, and a refactoring with a missing one is an error, not a refusal.
            return new WorkspaceSection("failed", path, null, $"`{path}` was not found; a refactoring would exit with an error (exit code {RefactoringCommand.ExitError}), not a refusal", null);
        }

        try
        {
            var loadedWith = await environment.LoadWorkspace(path, cancellationToken).ConfigureAwait(false);
            return new WorkspaceSection("loaded", path, loadedWith, null, null);
        }
        catch (Exception exception) when (exception is WorkspaceLoadException or IOException or InvalidOperationException)
        {
            return new WorkspaceSection("failed", path, null, exception.Message, null);
        }
    }

    static async Task<string> LoadWorkspaceAsync(string path, CancellationToken cancellationToken)
    {
        await WorkspaceLoader.LoadAsync(path, cancellationToken).ConfigureAwait(false);
        return $".NET SDK {await DotnetSdkVersionAsync(Path.GetDirectoryName(path)!).ConfigureAwait(false)}";
    }

    static async Task<string> DotnetSdkVersionAsync(string directory)
    {
        try
        {
            var start = new ProcessStartInfo("dotnet", ["--version"]) { WorkingDirectory = directory, RedirectStandardOutput = true, RedirectStandardError = true };
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync().ConfigureAwait(false);
            return process.ExitCode == 0 ? (await output.ConfigureAwait(false)).Trim() : "(version unknown)";
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return "(version unknown)";
        }
    }

    static async Task<GitSection> CheckGitAsync(string? workspace, Environment environment)
    {
        if (workspace is null)
        {
            return new GitSection(Skipped, "not checked: no --workspace given");
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(workspace, environment.CurrentDirectory))!;
        if (!Directory.Exists(directory) || !await GitRepository.IsOnPathAsync().ConfigureAwait(false))
        {
            return new GitSection("missing", "git is not on the path; --commit needs it");
        }

        return await GitRepository.FindAsync(directory).ConfigureAwait(false) is null
            ? new GitSection("not-a-repository", $"`{directory}` is not in a git repository; --commit would refuse with not-a-git-repository")
            : new GitSection("ok", "git is on the path and the workspace is in a git repository");
    }

    static SkillSection CheckSkill(Environment environment)
    {
        if (environment.GetVariable("CLAUDECODE") != "1")
        {
            return new SkillSection(Skipped, "not checked: not running under Claude Code (CLAUDECODE is not 1)", []);
        }

        var skillPath = Path.Combine("skills", ReportIssueCommand.ToolName, "SKILL.md");
        List<string> candidates = [];
        var gitRoot = FindGitRoot(environment.CurrentDirectory);
        for (var directory = new DirectoryInfo(environment.CurrentDirectory); directory is not null; directory = directory.Parent)
        {
            candidates.Add(Path.Combine(directory.FullName, ".claude", skillPath));
            if (directory.FullName == gitRoot || gitRoot is null)
            {
                break;
            }
        }

        var configDirectory = environment.GetVariable("CLAUDE_CONFIG_DIR") is { Length: > 0 } configured ? configured : Path.Combine(environment.HomeDirectory, ".claude");
        candidates.Add(Path.Combine(configDirectory, skillPath));

        var found = candidates.Where(File.Exists).ToList();
        return found.Count > 0
            ? new SkillSection("found", "Claude Code can find the skill", found)
            : new SkillSection("not-found", $"no skill found; Claude Code may still have it from a place doctor cannot see, such as a plugin. To install one, run: {ReportIssueCommand.ToolName} install", []);
    }

    static string? FindGitRoot(string directory)
    {
        for (var current = new DirectoryInfo(directory); current is not null; current = current.Parent)
        {
            var dotGit = Path.Combine(current.FullName, ".git");
            if (Directory.Exists(dotGit) || File.Exists(dotGit))
            {
                return current.FullName;
            }
        }

        return null;
    }

    public static string Render(Report report)
    {
        var lines = new List<string>
        {
            "Tool",
            $"  {report.Tool.Name} {report.Tool.Version}",
            $"  {report.Tool.OperatingSystem}",
            $"  {report.Tool.Runtime}",
            "",
            "Newer version",
            $"  {report.NewerVersion.Detail}",
            "",
            "Workspace",
        };
        var workspace = report.Workspace;
        lines.Add(workspace.Status switch
        {
            "loaded" => $"  loaded {workspace.Path} with {workspace.LoadedWith}",
            "failed" => $"  FAILED {workspace.Message}",
            _ => $"  {workspace.Message}",
        });
        lines.Add("");
        lines.Add("Refactorings");
        lines.AddRange(report.Refactorings.Select(refactoring => $"  {refactoring.Name}{(refactoring.Experimental ? " (experimental, needs --experimental)" : "")}"));
        lines.Add("");
        lines.Add("Git");
        lines.Add($"  {report.Git.Detail}");
        lines.Add("");
        lines.Add("Skill");
        lines.Add($"  {report.Skill.Detail}");
        lines.AddRange(report.Skill.Locations.Select(location => $"  found: {location}"));
        return string.Join("\n", lines) + "\n";
    }

    public record Refactoring(string Name, bool Experimental);

    /// <summary>Everything <c>doctor</c> reads from the machine, so that tests can control it.</summary>
    public record Environment(
        string ToolVersion,
        string OperatingSystem,
        string Runtime,
        string CurrentDirectory,
        string HomeDirectory,
        Func<string, string?> GetVariable,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string>>> FetchDistTags,
        Func<string, CancellationToken, Task<string>> LoadWorkspace,
        IReadOnlyList<Refactoring> Refactorings);

    public record ToolSection(string Name, string Version, string OperatingSystem, string Runtime);

    public record NewerVersionSection(string Status, string? Detail, string? Version = null, string? Tag = null);

    public record WorkspaceSection(string Status, string? Path, string? LoadedWith, string? Message, string? RefusalCode);

    public record GitSection(string Status, string? Detail);

    public record SkillSection(string Status, string? Detail, IReadOnlyList<string> Locations);

    public record Report(ToolSection Tool, NewerVersionSection NewerVersion, WorkspaceSection Workspace, IReadOnlyList<Refactoring> Refactorings, GitSection Git, SkillSection Skill);
}
