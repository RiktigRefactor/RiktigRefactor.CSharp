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

    const string RepeatedSource = "class Program\n{\n    static void Main()\n    {\n        var a = 20;\n        System.Console.WriteLine(a * 2 + 2);\n        System.Console.WriteLine(a * 2 + 3);\n        System.Console.WriteLine(a * 2 + 4);\n    }\n}\n";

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

    void WriteProject(string source = ProgramSource)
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

    [Fact]
    public async Task AllReplacesEveryOccurrenceAndCountsThem()
    {
        WriteProject(RepeatedSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunOptionsAsync("--all", "--json", "--apply");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(3, JsonElement.Parse(output).GetProperty("replacedOccurrences").GetInt32());
        Assert.Equal(1, File.ReadAllText(PathOf("Program.cs")).Split("a * 2").Length - 1);
    }

    [Fact]
    public async Task AlsoReplacesOnlyTheOccurrencesThatItNames()
    {
        WriteProject(RepeatedSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunOptionsAsync("--also", "7:34-7:39", "--commit-message");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.DoesNotContain("-        System.Console.WriteLine(a * 2 + 4);", output);
        Assert.Contains("+        System.Console.WriteLine(doubled + 3);", output);
        Assert.Contains("""{"additionalOccurrences":[{"end":{"column":39,"line":7},"start":{"column":34,"line":7}}],"newName":"doubled"}""", output);
    }

    [Fact]
    public async Task TheSuggestedRangesAreThoseInTheFileWithItsMarkers()
    {
        const string Marked = "class Program\n{\n    static void Main()\n    {\n        var a = 20;\n        System.Console.WriteLine(/*[*/a * 2/*]*/ + a * 2);\n        a = 5;\n        System.Console.WriteLine(a * 2);\n    }\n}\n";
        WriteProject(Marked);
        await RestoreAsync();
        string[] common = ["--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--new-name", "doubled"];

        var (exitCode, _, error) = await CommandLineRun.RunAsync("extract-variable", [.. common, "--all"]);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("`--from 6:39 --to 6:44 --also 6:52-6:57`", error);
        var (followed, _, problem) = await CommandLineRun.RunAsync("extract-variable", [.. common, "--from", "6:39", "--to", "6:44", "--also", "6:52-6:57"]);
        Assert.True(followed == RefactoringCommand.ExitSuccess, problem);
    }

    [Fact]
    public async Task AllWithAlsoIsAMistake()
    {
        WriteProject(RepeatedSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunOptionsAsync("--all", "--also", "7:34-7:39");

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("`allOccurrences` replaces every occurrence", error);
    }

    async Task<(int ExitCode, string Output, string Error)> RunOptionsAsync(params string[] options)
        => await CommandLineRun.RunAsync("extract-variable", ["--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--from", "6:34", "--to", "6:39", "--new-name", "doubled", .. options]);

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string from, string to, string name, bool apply, bool json)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractVariableArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), from, to, name, apply, json);
        var exitCode = await ExtractVariableCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
