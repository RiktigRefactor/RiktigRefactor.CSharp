using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the inline-function command logic against a small restored project on disk.</summary>
public class InlineFunctionCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static int Area(int width, int height)\n    {\n        return width * height;\n    }\n\n    static void Main()\n    {\n        var w = 3;\n        System.Console.WriteLine(Area(w + 1, 2) * 2);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesTheLocalsAndTheExpression()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "11:34", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var expected = ProgramSource.Replace("        System.Console.WriteLine(Area(w + 1, 2) * 2);", "        int width = w + 1;\n        int height = 2;\n        System.Console.WriteLine((width * height) * 2);", StringComparison.Ordinal);
        Assert.Equal(expected, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFileAlone()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "11:34", apply: false, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("+        int width = w + 1;", output);
        Assert.Contains("+        System.Console.WriteLine((width * height) * 2);", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsTheEdits()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "11:34", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.NotEmpty(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffACallIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "11:39", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-symbol", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task NameCollisionIsRefused()
    {
        var source = ProgramSource.Replace("var w = 3;", "var w = 3;\n        var width = 1;", StringComparison.Ordinal);
        WriteProject(source);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "12:34", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("name-collision", error);
        Assert.Equal(source, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task ANewNameAvoidsTheCollisionAndIsInTheTrailer()
    {
        WriteProject(ProgramSource.Replace("var w = 3;", "var w = 3;\n        var width = 1;", StringComparison.Ordinal));
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "12:34", apply: true, json: false, "--new-local-name", "width=areaWidth", "--commit-message");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("int areaWidth = w + 1;", File.ReadAllText(PathOf("Program.cs")));
        Assert.Contains("{\"newLocalNames\":{\"width\":\"areaWidth\"}}", output);
    }

    [Fact]
    public async Task InlineAllStartsFromTheDeclarationAndDeletesIt()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", apply: true, json: false, "--inline-all");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.DoesNotContain("Area", File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task InlineAllWarnsAboutAStringThatEqualsTheName()
    {
        WriteProject(ProgramSource + "\nclass Names { public const string Reflected = \"Area\"; }\n");
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", apply: false, json: false, "--inline-all");

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("Warning (string-matches-old-name): A string equals the name `Area` of the deleted method.", error);
    }

    [Fact]
    public async Task AMalformedNewNameIsAMistake()
    {
        var (exitCode, _, error) = await RunAsync(at: "3:16", apply: true, json: false, "--new-local-name", "width");

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("is not OLD=NEW", error);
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, bool apply, bool json, params string[] options)
    {
        List<string> arguments = ["--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--at", at, .. options];
        arguments.AddRange(apply ? ["--apply"] : []);
        arguments.AddRange(json ? ["--json"] : []);
        return await CommandLineRun.RunAsync("inline-function", [.. arguments]);
    }
}
