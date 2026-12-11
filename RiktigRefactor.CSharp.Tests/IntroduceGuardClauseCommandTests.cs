using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the introduce-guard-clause command logic against a small restored project on disk.</summary>
public class IntroduceGuardClauseCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Greet(bool loud)\n    {\n        if (loud)\n        {\n            System.Console.WriteLine(\"HELLO\");\n        }\n    }\n\n    static void Main() => Greet(true);\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyInvertsTheIf()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:9", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("        if (!loud)\n            return;\n        System.Console.WriteLine(\"HELLO\");\n    }", File.ReadAllText(PathOf("Program.cs")).Replace("\r\n", "\n"));
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFileAlone()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "5:9", apply: false, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("-        if (loud)", output);
        Assert.Contains("+        if (!loud)", output);
        Assert.Contains("+            return;", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsTheEdits()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "5:9", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.NotEqual(0, document.RootElement.GetProperty("edits").GetArrayLength());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffTheIfIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "11:5", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-guard-form", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    string PathOf(string name) => Path.Combine(this._directory, name);

    void WriteProject()
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Program.cs"), ProgramSource);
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
        var exitCode = await CursorCommand.RunAsync(arguments, IntroduceGuardClauseRefactoring.IntroduceAsync, CommitDescriptions.InMember("introduce-guard-clause", "introduce guard clause"), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
