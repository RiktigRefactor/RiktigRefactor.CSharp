using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the extract-object-from-arguments command logic against a small restored project on disk.</summary>
public class ExtractObjectFromArgumentsCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static int Distance(int x, int y)\n    {\n        return x * x + y * y;\n    }\n\n    static void Main()\n    {\n        System.Console.WriteLine(Distance(3, 4));\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyGroupsTheParametersAndRewritesTheCalls()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", parameters: ["x", "y"], apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("static int Distance(Point point)", text);
        Assert.Contains("return point.X * point.X + point.Y * point.Y;", text);
        Assert.Contains("System.Console.WriteLine(Distance(new Point(3, 4)));", text);
        Assert.Contains("public record Point(int X, int Y);", text);
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFileAlone()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "10:34", parameters: ["x", "y"], apply: false, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("-    static int Distance(int x, int y)", output);
        Assert.Contains("+    static int Distance(Point point)", output);
        Assert.Contains("+public record Point(int X, int Y);", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsTheEdits()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "3:16", parameters: ["x", "y"], apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.True(document.RootElement.GetProperty("edits").GetArrayLength() >= 3);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task ParameterNameOptionNamesTheNewParameter()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", parameters: ["x", "y"], apply: true, json: false, parameterName: "corner");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("static int Distance(Point corner)", File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task UnknownParameterIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:16", parameters: ["x", "z"], apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-such-parameter", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffAMethodIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:16", parameters: ["x", "y"], apply: true, json: false);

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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, IReadOnlyList<string> parameters, bool apply, bool json, string? parameterName = null)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractObjectArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, parameters, "Point", parameterName, apply, json);
        var exitCode = await ExtractObjectCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
