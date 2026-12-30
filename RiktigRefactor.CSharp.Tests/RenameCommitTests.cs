using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs rename with <c>--commit-message</c> and <c>--commit</c> against a small project in a temporary git repository.</summary>
public partial class RenameCommitTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net11.0</TargetFramework>
          </PropertyGroup>
          <ItemGroup>
            <Compile Remove="Excluded.cs" />
          </ItemGroup>
        </Project>
        """;

    const string CalculatorSource = "static class Calculator\n{\n    public static int Double(int value) => value * 2;\n}\n";

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        System.Console.WriteLine(Calculator.Double(21));\n    }\n}\n";

    const string ExpectedMessage = """
        . r Rename `Calculator.Double` -> `Calculator.Twice`

        Behavior-preserving Rename in 2 files.

        Refactor: rename csharp Calculator.cs:3:23 {"newName":"Twice"}
        Refactor-Tool: riktig-cs <version>
        """;

    readonly string _parentDirectory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;
    readonly string _directory;

    public RenameCommitTests()
    {
        this._directory = Directory.CreateDirectory(Path.Combine(this._parentDirectory, "Sample")).FullName;
    }

    public void Dispose()
    {
        foreach (var file in Directory.EnumerateFiles(this._parentDirectory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }

        Directory.Delete(this._parentDirectory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task CommitMessageIsPrintedAndNothingIsWritten()
    {
        await CreateRepositoryWithProjectAsync();

        var (exitCode, output, _) = await RunAsync(CommitRequest.MessageOnly, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var commit = document.RootElement.GetProperty("commit");
        var message = $"{commit.GetProperty("subject").GetString()}\n\n{commit.GetProperty("body").GetString()}\n\n{commit.GetProperty("trailer").GetString()}";
        Assert.Equal(ExpectedMessage, WithoutVersion(message));
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(string.Empty, await GitAsync("status", "--porcelain"));
    }

    [Fact]
    public async Task CommitMessageIsPrintedAfterTheDiffInText()
    {
        await CreateRepositoryWithProjectAsync();

        var (_, output, _) = await RunAsync(CommitRequest.MessageOnly, json: false);

        Assert.Contains("+    public static int Twice(int value) => value * 2;", output);
        Assert.Contains(ExpectedMessage.Split('\n')[0], output);
    }

    [Fact]
    public async Task CommitContainsOnlyTheEditedFilesAndTheMessage()
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf("Notes.txt"), "changed, and unrelated\n");
        File.WriteAllText(PathOf("Scratch.txt"), "untracked\n");

        var (exitCode, _, _) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Equal(ExpectedMessage, WithoutVersion(await GitAsync("log", "-1", "--format=%B")).TrimEnd());
        Assert.Equal("Calculator.cs\nProgram.cs\n", await GitAsync("show", "--name-only", "--format="));
        Assert.Equal(" M Notes.txt\n?? Scratch.txt\n", await GitAsync("status", "--porcelain"));
        Assert.Equal(CalculatorSource.Replace("Double", "Twice", StringComparison.Ordinal), File.ReadAllText(PathOf("Calculator.cs")));
    }

    [Fact]
    public async Task CommitKeepsCharactersOutsideAsciiInTheTrailer()
    {
        await CreateRepositoryWithProjectAsync();

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false, newName: "Två");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("\nRefactor: rename csharp Calculator.cs:3:23 {\"newName\":\"Två\"}\n", await GitAsync("-c", "i18n.logOutputEncoding=utf-8", "log", "-1", "--format=%B"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task WithoutACommitFlagTheResultHasNoCommit()
    {
        await CreateRepositoryWithProjectAsync();

        var (_, output, _) = await CommandLineRun.RunAsync("rename", "--workspace", PathOf("Sample.csproj"), "--file", PathOf("Calculator.cs"), "--at", "3:23", "--new-name", "Twice", "--json");

        using var document = JsonDocument.Parse(output);
        Assert.False(document.RootElement.TryGetProperty("commit", out _));
    }

    [Fact]
    public async Task EditedFileWithUncommittedChangesIsRefusedAndNothingIsTouched()
    {
        await CreateRepositoryWithProjectAsync();
        var dirtyCalculator = CalculatorSource + "// not committed\n";
        File.WriteAllText(PathOf("Calculator.cs"), dirtyCalculator);
        var headBefore = await GitAsync("rev-parse", "HEAD");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (uncommitted-changes)", error);
        Assert.Equal(dirtyCalculator, File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
        Assert.Equal(headBefore, await GitAsync("rev-parse", "HEAD"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Calculator.cs\n")]
    public async Task EditedFileThatGitDoesNotTrackIsRefused(string ignored)
    {
        await CreateRepositoryWithProjectAsync();
        await GitAsync("rm", "--cached", "Calculator.cs");
        File.AppendAllText(PathOf(".gitignore"), "\n" + ignored);
        await GitAsync("commit", "--all", "--message", "Untrack");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (uncommitted-changes)", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    [Fact]
    public async Task EditedFileWithStagedChangesIsRefused()
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf("Program.cs"), ProgramSource + "// staged\n");
        await GitAsync("add", "Program.cs");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (uncommitted-changes)", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    // The commit would not have the changes that the rename was checked with, so it could change behavior.
    [Theory]
    [InlineData("Other.cs", "class Other { int changed; }\n")]
    [InlineData("Sample.csproj", ProjectFile + "\n")]
    [InlineData("New.cs", "class New { }\n")]
    [InlineData("Größe.cs", "class New { }\n")]
    [InlineData("Directory.Build.props", "<Project />\n")]
    public async Task UncommittedChangeInAnotherBuildInputIsRefusedAndNothingIsTouched(string file, string content)
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf(file), content);

        await AssertRefusedForAsync(file);
    }

    [Fact]
    public async Task StagedChangeInAnotherSourceFileIsRefused()
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf("Other.cs"), "class Other { int changed; }\n");
        await GitAsync("add", "Other.cs");

        await AssertRefusedForAsync("Other.cs");
    }

    // The deleted file is not loaded, but the commit still has it.
    [Fact]
    public async Task DeletedSourceFileIsRefused()
    {
        await CreateRepositoryWithProjectAsync();
        File.Delete(PathOf("Other.cs"));

        await AssertRefusedForAsync("Other.cs");
    }

    [Fact]
    public async Task ChangeAboveTheDirectoryOfTheWorkspaceIsRefused()
    {
        await CreateRepositoryWithProjectAsync(gitDirectory: Path.GetDirectoryName(this._directory)!);
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(this._directory)!, "Directory.Build.props"), "<Project />\n");

        await AssertRefusedForAsync("Directory.Build.props");
    }

    [Fact]
    public async Task ChangedSourceFileThatTheWorkspaceDoesNotCompileIsNoObstacle()
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf("Excluded.cs"), "class Excluded { }\n");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(string.Empty, error);
        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
    }

    [Fact]
    public async Task GeneratedFilesThatGitDoesNotIgnoreAreNoObstacle()
    {
        await CreateRepositoryWithProjectAsync();
        File.WriteAllText(PathOf(".gitignore"), "bin/\n");
        await GitAsync("commit", "--all", "--message", "Do not ignore obj");
        Directory.CreateDirectory(PathOf("obj"));
        File.WriteAllText(PathOf("obj/Sample.csproj.nuget.g.props"), "<Project />\n");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(string.Empty, error);
        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
    }

    [Fact]
    public async Task OutsideAGitRepositoryIsRefusedAndNothingIsTouched()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (not-a-git-repository)", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task FailingHookLeavesTheEditsAppliedAndWarnsThatTheCommitFailed()
    {
        await CreateRepositoryWithProjectAsync();
        var headBefore = await GitAsync("rev-parse", "HEAD");
        AddFailingHook();

        var (exitCode, output, _) = await RunAsync(CommitRequest.Commit, json: true);

        Assert.Equal(RefactoringCommand.ExitCommitFailed, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal("success", document.RootElement.GetProperty("status").GetString());
        var warning = Assert.Single(document.RootElement.GetProperty("warnings").EnumerateArray());
        Assert.Equal("commit-failed", warning.GetProperty("code").GetString());
        Assert.Contains("hook says no", warning.GetProperty("message").GetString());
        Assert.Equal(CalculatorSource.Replace("Double", "Twice", StringComparison.Ordinal), File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(headBefore, await GitAsync("rev-parse", "HEAD"));
    }

    /// <summary>Git runs the hook before it reads the message, so it exits while a message longer than the buffer of the pipe is still being written.</summary>
    [Fact]
    public async Task HookThatFailsBeforeGitReadsTheMessageIsAFailedCommit()
    {
        await CreateRepositoryWithProjectAsync();
        AddFailingHook();
        File.AppendAllText(PathOf("Notes.txt"), "changed\n");
        var repository = await GitRepository.FindAsync(this._directory);

        var failure = await repository!.CommitAsync([PathOf("Notes.txt")], new string('x', 1_000_000));

        Assert.Equal("hook says no", failure);
    }

    [GeneratedRegex("riktig-cs .*")]
    private static partial Regex ToolVersion();

    static string WithoutVersion(string message) => ToolVersion().Replace(message, "riktig-cs <version>");

    string PathOf(string file) => Path.Combine(this._directory, file);

    void WriteProject()
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Calculator.cs"), CalculatorSource);
        File.WriteAllText(PathOf("Program.cs"), ProgramSource);
        File.WriteAllText(PathOf("Other.cs"), "class Other { }\n");
        File.WriteAllText(PathOf("Notes.txt"), "committed\n");
        File.WriteAllText(PathOf(".gitignore"), "obj/\nbin/\n");
    }

    void AddFailingHook()
    {
        Directory.CreateDirectory(PathOf(".git/hooks"));
        var hook = PathOf(".git/hooks/pre-commit");
        File.WriteAllText(hook, "#!/bin/sh\necho hook says no >&2\nexit 1\n");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    /// <param name="gitDirectory">The root of the repository, if it is not the directory of the project.</param>
    async Task CreateRepositoryWithProjectAsync(string? gitDirectory = null)
    {
        WriteProject();
        await GitAsync("init", gitDirectory ?? this._directory);
        await GitAsync("config", "user.name", "Test");
        await GitAsync("config", "user.email", "test@example.com");
        await GitAsync("config", "commit.gpgsign", "false");
        await GitAsync("config", "core.autocrlf", "false");
        await GitAsync("add", ".");
        await GitAsync("commit", "--message", "Start");
    }

    /// <summary>Runs the rename, which edits Calculator.cs and Program.cs, and checks that it names <paramref name="file"/> as the obstacle and changes nothing.</summary>
    async Task AssertRefusedForAsync(string file)
    {
        var headBefore = await GitAsync("rev-parse", "HEAD");

        var (exitCode, _, error) = await RunAsync(CommitRequest.Commit, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (uncommitted-changes)", error);
        Assert.Contains(file, error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
        Assert.Equal(headBefore, await GitAsync("rev-parse", "HEAD"));
    }

    async Task<string> GitAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = this._directory, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = System.Text.Encoding.UTF8 };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start)!;
        var output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = await process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(process.ExitCode == 0, $"git {string.Join(' ', arguments)} failed: {error}");
        return output.Replace("\r\n", "\n", StringComparison.Ordinal);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(CommitRequest commit, bool json, string newName = "Twice")
    {
        List<string> arguments = ["--workspace", PathOf("Sample.csproj"), "--file", PathOf("Calculator.cs"), "--at", "3:23", "--new-name", newName, commit == CommitRequest.Commit ? "--commit" : "--commit-message"];
        if (json)
        {
            arguments.Add("--json");
        }

        return await CommandLineRun.RunAsync("rename", [.. arguments]);
    }
}
