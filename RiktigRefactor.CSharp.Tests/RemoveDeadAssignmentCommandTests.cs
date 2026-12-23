using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the remove-dead-assignment command logic against a small restored project on disk.</summary>
public class RemoveDeadAssignmentCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        var scratch = 0;\n        scratch = 42;\n        var total = 1;\n        System.Console.WriteLine(total);\n    }\n}\n";

    const string ReadSource = "class Program\n{\n    static void Main()\n    {\n        var scratch = 0;\n        scratch = 42;\n        System.Console.WriteLine(scratch);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyDeletesTheAssignment()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "6:9", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(ProgramSource.Replace("        scratch = 42;\n", string.Empty, StringComparison.Ordinal), File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFile()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "6:9", apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("-        scratch = 42;", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsOneEdit()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "6:9", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edit = Assert.Single(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal("Program.cs", edit.GetProperty("file").GetString());
    }

    [Fact]
    public async Task ReadVariableIsRefused()
    {
        WriteProject(ReadSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "6:9", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("variable-is-read", error);
        Assert.Equal(ReadSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CommitSubjectNamesTheVariableAndItsMember()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (_, output, _) = await RunAsync(at: "6:9", apply: false, json: true, CommitRequest.MessageOnly);

        using var document = JsonDocument.Parse(output);
        Assert.Equal(". r Remove Dead Assignment `scratch` in `Program.Main`", document.RootElement.GetProperty("commit").GetProperty("subject").GetString());
    }

    string PathOf(string name) => Path.Combine(this._directory, name);

    void WriteProject(string source)
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Program.cs"), source);
    }

    async Task RestoreAsync()
    {
        var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
        var startInfo = new ProcessStartInfo(dotnet, ["restore", PathOf("Sample.csproj")])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var restore = Process.Start(startInfo)!;
        var output = await restore.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await restore.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(restore.ExitCode == 0, output);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, bool apply, bool json, CommitRequest commit = CommitRequest.None)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new CursorArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, apply, json, Commit: commit);
        var exitCode = await CursorCommand.RunAsync(arguments, RemoveDeadAssignmentRefactoring.RemoveAsync, CommitDescriptions.LocalInMember("remove-dead-assignment", "Remove Dead Assignment"), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
