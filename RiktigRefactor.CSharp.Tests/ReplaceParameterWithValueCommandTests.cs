using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the replace-parameter-with-value command logic against a small restored project on disk.</summary>
public class ReplaceParameterWithValueCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static int Scale(int value, int factor)\n    {\n        return value * factor;\n    }\n\n    static void Main()\n    {\n        System.Console.WriteLine(Scale(4, 3));\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyMovesTheLiteralIntoTheMethod()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:37", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("static int Scale(int value)", text);
        Assert.Contains("        int factor = 3;", text);
        Assert.Contains("System.Console.WriteLine(Scale(4));", text);
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFileAlone()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "5:24", apply: false, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("-    static int Scale(int value, int factor)", output);
        Assert.Contains("+    static int Scale(int value)", output);
        Assert.Contains("+        int factor = 3;", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsTheEdits()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "3:37", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal(3, document.RootElement.GetProperty("edits").GetArrayLength());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task DifferentValuesAreRefused()
    {
        var source = ProgramSource.Replace("Scale(4, 3));", "Scale(4, 3) + Scale(4, 2));", StringComparison.Ordinal);
        WriteProject(source);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:37", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("arguments-differ", error);
        Assert.Equal(source, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffAParameterIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-symbol", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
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
        var exitCode = await CursorCommand.RunAsync(arguments, ReplaceParameterWithValueRefactoring.ReplaceAsync, CommitDescriptions.ReplaceParameterWithValueAsync, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
