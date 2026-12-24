using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Runs the extract-variable command logic against a small project on disk.
/// Like extract-iife, extraction needs the types of expressions, so the project is restored first.
/// </summary>
public class ExtractVariableCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        var a = 20;\n        System.Console.WriteLine(a * 2 + 2);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesTheDeclarationAndTheUse()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, _) = await RunAsync(from: "6:34", to: "6:39", name: "doubled", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Equal(ProgramSource.Replace("        System.Console.WriteLine(a * 2 + 2);", "        var doubled = a * 2;\n        System.Console.WriteLine(doubled + 2);"), File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFile()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:34", to: "6:39", name: "doubled", apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("+        var doubled = a * 2;", output);
        Assert.Contains("+        System.Console.WriteLine(doubled + 2);", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsTheEdits()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:34", to: "6:39", name: "doubled", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.NotEmpty(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task InvalidNameIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "6:34", to: "6:39", name: "class", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-identifier", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PartialExpressionIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "6:35", to: "6:39", name: "doubled", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-selection", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task EndBeforeStartExitsWithTwo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(from: "6:39", to: "6:34", name: "doubled", apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("is before", error);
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string from, string to, string name, bool apply, bool json)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractVariableArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), from, to, name, apply, json);
        var exitCode = await ExtractVariableCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
