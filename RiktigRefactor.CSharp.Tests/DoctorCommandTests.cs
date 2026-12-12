using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class DoctorCommandTests : IDisposable
{
    static readonly DoctorCommand.Refactoring[] Refactorings = [new("rename", Experimental: false), new("unroll-loop", Experimental: true)];

    readonly string _root = Directory.CreateTempSubdirectory("riktig-cs-doctor-").FullName;

    readonly Dictionary<string, string> _variables = [];

    Func<CancellationToken, Task<IReadOnlyDictionary<string, string>>> _fetchDistTags = _ => Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string> { ["latest"] = "0.1.1" });

    Func<string, CancellationToken, Task<string>> _loadWorkspace = (_, _) => Task.FromResult(".NET SDK 10.0.100");

    public void Dispose()
    {
        Directory.Delete(this._root, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task WithoutAWorkspaceItSkipsTheWorkspaceAndGitChecks()
    {
        var (exitCode, report) = await RunAsync(workspace: null);

        Assert.Equal(0, exitCode);
        await Verify(report);
    }

    [Fact]
    public async Task AWorkspaceThatLoadsInAGitRepositoryIsReported()
    {
        var workspace = CreateWorkspace("project");
        await GitInitAsync("project");

        var (exitCode, report) = await RunAsync(workspace);

        Assert.Equal(0, exitCode);
        await Verify(report);
    }

    [Fact]
    public async Task AMissingWorkspaceFileFailsAndSaysWhatARefactoringWouldGet()
    {
        var (exitCode, report) = await RunAsync(Path.Combine(this._root, "Missing.csproj"));

        Assert.Equal(2, exitCode);
        await Verify(report);
    }

    [Fact]
    public async Task AWorkspaceThatDoesNotLoadFailsWithTheLoaderMessage()
    {
        var workspace = CreateWorkspace("project");
        this._loadWorkspace = (_, _) => throw new WorkspaceLoadException("Failed to load `App.csproj`: no SDK");

        var (exitCode, report) = await RunAsync(workspace);

        Assert.Equal(2, exitCode);
        await Verify(report);
    }

    [Fact]
    public async Task AWorkspaceOutsideAGitRepositoryIsReportedButStillExitsWith0()
    {
        var workspace = CreateWorkspace("project");

        var (exitCode, report) = await RunAsync(workspace);

        Assert.Equal(0, exitCode);
        Assert.Contains("is not in a git repository", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ANewerVersionIsReportedWithoutChangingTheExitCode()
    {
        this._fetchDistTags = _ => Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string> { ["latest"] = "0.2.0" });

        var (exitCode, report) = await RunAsync(workspace: null);

        Assert.Equal(0, exitCode);
        Assert.Contains("riktig-cs 0.2.0 is available; this is 0.1.1. Update with: npm install --global riktig-cs@latest", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnUnreachableRegistryIsReportedWithoutChangingTheExitCode()
    {
        this._fetchDistTags = _ => throw new HttpRequestException("connection refused");

        var (exitCode, report) = await RunAsync(workspace: null);

        Assert.Equal(0, exitCode);
        Assert.Contains("could not ask the npm registry: connection refused", report, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("CI")]
    [InlineData("NO_UPDATE_NOTIFIER")]
    [InlineData("RIKTIG_NO_UPDATE_CHECK")]
    public async Task TheNewerVersionCheckIsSkippedUnderTheSameConditionsAsTheNotice(string variable)
    {
        this._variables[variable] = "1";
        this._fetchDistTags = _ => throw new InvalidOperationException("the registry must not be asked");

        var (_, report) = await RunAsync(workspace: null);

        Assert.Contains($"not checked: {variable} is set", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASkillInTheProjectAndInTheUsersClaudeDirectoryAreBothReported()
    {
        this._variables["CLAUDECODE"] = "1";
        Directory.CreateDirectory(Path.Combine(this._root, "project", ".git"));
        WriteSkill("project", ".claude");
        WriteSkill("home", ".claude");

        var (_, report) = await RunAsync(workspace: null, currentDirectory: Path.Combine("project", "src"));

        await Verify(report);
    }

    [Fact]
    public async Task ASkillAboveTheGitRootIsNotLookedFor()
    {
        this._variables["CLAUDECODE"] = "1";
        Directory.CreateDirectory(Path.Combine(this._root, "project", ".git"));
        WriteSkill("", ".claude");

        var (_, report) = await RunAsync(workspace: null, currentDirectory: "project");

        Assert.Contains("no skill found", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ClaudeConfigDirReplacesTheClaudeDirectoryInTheHome()
    {
        this._variables["CLAUDECODE"] = "1";
        this._variables["CLAUDE_CONFIG_DIR"] = Path.Combine(this._root, "elsewhere");
        WriteSkill("elsewhere", "");
        WriteSkill("home", ".claude");

        var (_, report) = await RunAsync(workspace: null, currentDirectory: "project");

        Assert.Contains("found: <root>/elsewhere/skills/riktig-cs/SKILL.md", report, StringComparison.Ordinal);
        Assert.DoesNotContain("<root>/home", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task WithNoSkillItSuggestsInstall()
    {
        this._variables["CLAUDECODE"] = "1";

        var (exitCode, report) = await RunAsync(workspace: null);

        Assert.Equal(0, exitCode);
        await Verify(report);
    }

    [Fact]
    public async Task OutsideClaudeCodeTheSkillCheckIsSkipped()
    {
        WriteSkill("home", ".claude");

        var (_, report) = await RunAsync(workspace: null);

        Assert.Contains("not checked: not running under Claude Code", report, StringComparison.Ordinal);
        Assert.DoesNotContain("found:", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task JsonReportsTheSameThings()
    {
        var workspace = CreateWorkspace("project");

        var (exitCode, report) = await RunAsync(workspace, json: true);

        Assert.Equal(0, exitCode);
        using var document = JsonDocument.Parse(report);
        Assert.Equal("riktig-cs", document.RootElement.GetProperty("tool").GetProperty("name").GetString());
        Assert.Equal("loaded", document.RootElement.GetProperty("workspace").GetProperty("status").GetString());
        Assert.True(document.RootElement.GetProperty("refactorings")[1].GetProperty("experimental").GetBoolean());
        Assert.Equal("skipped", document.RootElement.GetProperty("skill").GetProperty("status").GetString());
        await Verify(report);
    }

    [Fact]
    public async Task TheCommandIsListedInTheHelp()
    {
        var (_, help, _) = await ExperimentalRefactoringsTests.RunToolAsync("doctor", "--help");

        Assert.Contains("--workspace", help, StringComparison.Ordinal);
        Assert.Contains("--json", help, StringComparison.Ordinal);
    }

    string CreateWorkspace(string directory)
    {
        var path = Path.Combine(this._root, directory, "App.csproj");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "<Project />");
        return path;
    }

    void WriteSkill(string directory, string claudeDirectory)
    {
        var path = Path.Combine(this._root, directory, claudeDirectory, "skills", "riktig-cs", "SKILL.md");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "---\nname: riktig-cs\n---\n");
    }

    async Task GitInitAsync(string directory)
    {
        var start = new ProcessStartInfo("git", ["init", "--quiet"]) { WorkingDirectory = Path.Combine(this._root, directory), RedirectStandardOutput = true, RedirectStandardError = true };
        using var process = Process.Start(start)!;
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, process.ExitCode);
    }

    /// <summary>Runs doctor in a made-up environment, and shows the temporary directory as &lt;root&gt;.</summary>
    async Task<(int ExitCode, string Report)> RunAsync(string? workspace, bool json = false, string currentDirectory = "project")
    {
        Directory.CreateDirectory(Path.Combine(this._root, currentDirectory));
        var environment = new DoctorCommand.Environment(
            "0.1.1",
            "TestOS 1.0",
            ".NET 10.0.1",
            Path.Combine(this._root, currentDirectory),
            Path.Combine(this._root, "home"),
            name => this._variables.GetValueOrDefault(name),
            this._fetchDistTags,
            this._loadWorkspace,
            Refactorings);
        var output = new StringWriter();

        var exitCode = await DoctorCommand.RunAsync(workspace, json, environment, output, TestContext.Current.CancellationToken);

        return (exitCode, output.ToString().Replace(this._root.Replace("\\", "\\\\", StringComparison.Ordinal), "<root>", StringComparison.Ordinal).Replace(this._root, "<root>", StringComparison.Ordinal).Replace("\\\\", "/", StringComparison.Ordinal).Replace('\\', '/').ReplaceLineEndings("\n"));
    }
}
