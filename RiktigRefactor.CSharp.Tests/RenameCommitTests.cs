using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs rename with <c>--commit-message</c> against a small project in a temporary git repository.</summary>
public partial class RenameCommitTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string CalculatorSource = "static class Calculator\n{\n    public static int Double(int value) => value * 2;\n}\n";

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        System.Console.WriteLine(Calculator.Double(21));\n    }\n}\n";

    const string ExpectedMessage = """
        . r rename `Calculator.Double` -> `Calculator.Twice`

        Behavior-preserving rename in 2 files.

        Refactor: rename csharp Calculator.cs:3:23 Double -> Twice
        Refactor-Tool: riktig-cs <version>
        """;

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        foreach (var file in Directory.EnumerateFiles(this._directory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }

        Directory.Delete(this._directory, recursive: true);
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

    [GeneratedRegex("riktig-cs .*")]
    private static partial Regex ToolVersion();

    static string WithoutVersion(string message) => ToolVersion().Replace(message, "riktig-cs <version>");

    string PathOf(string file) => Path.Combine(this._directory, file);

    void WriteProject()
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Calculator.cs"), CalculatorSource);
        File.WriteAllText(PathOf("Program.cs"), ProgramSource);
        File.WriteAllText(PathOf("Notes.txt"), "committed\n");
        File.WriteAllText(PathOf(".gitignore"), "obj/\nbin/\n");
    }

    async Task CreateRepositoryWithProjectAsync()
    {
        WriteProject();
        await GitAsync("init");
        await GitAsync("config", "user.name", "Test");
        await GitAsync("config", "user.email", "test@example.com");
        await GitAsync("config", "commit.gpgsign", "false");
        await GitAsync("config", "core.autocrlf", "false");
        await GitAsync("add", ".");
        await GitAsync("commit", "--message", "Start");
    }

    async Task<string> GitAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = this._directory, RedirectStandardOutput = true, RedirectStandardError = true };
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(CommitRequest commit, bool json)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new RenameArguments(PathOf("Sample.csproj"), PathOf("Calculator.cs"), "3:23", "Twice", Apply: false, json, commit);
        var exitCode = await RenameCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
