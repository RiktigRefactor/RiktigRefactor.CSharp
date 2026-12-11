using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;
using RiktigRefactor.CSharp.UnrollLoop;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the unroll-loop command logic against a small restored project on disk.</summary>
public class UnrollLoopCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        var total = 0;\n        for (int i = 0; i < 2; i++)\n        {\n            total += i + 1;\n        }\n\n        System.Console.WriteLine(total);\n    }\n}\n";

    const string BreakingProgramSource = "class Program\n{\n    static void Main()\n    {\n        var total = 0;\n        for (int i = 0; i < 5; i++)\n        {\n            if (i == 2)\n            {\n                break;\n            }\n\n            total += i;\n        }\n\n        System.Console.WriteLine(total);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesOneCopyPerIteration()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "6:9", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.DoesNotContain("for (", text);
        Assert.Contains("int i = 0;", text);
        Assert.Contains("i = 1;", text);
        Assert.Equal(2, text.Split("total += i + 1;").Length - 1);
    }

    [Fact]
    public async Task JsonPrintsOneEditAndLeavesTheFileAlone()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "6:9", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edit = Assert.Single(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal("Program.cs", edit.GetProperty("file").GetString());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffALoopIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:9", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-symbol", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task BreakOutOfTheLoopIsRefused()
    {
        WriteProject(BreakingProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "6:9", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("non-local-control-flow", error);
        Assert.Equal(BreakingProgramSource, File.ReadAllText(PathOf("Program.cs")));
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, bool apply, bool json)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new CursorArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, apply, json);
        var exitCode = await CursorCommand.RunAsync(arguments, UnrollLoopRefactoring.UnrollAsync, CommitDescriptions.InMember("unroll-loop", "unroll loop"), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
