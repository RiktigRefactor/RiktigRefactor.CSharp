using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the replace-duplicate-method command logic against a small restored project on disk.</summary>
public class ReplaceDuplicateMethodCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net11.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Order\n{\n    public static int Total(int qty) => 2 * qty;\n\n    public static int Sum(int count) => 2 * count;\n\n    static void Main()\n    {\n        System.Console.WriteLine(Order.Sum(3));\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyRetargetsTheCallAndDeletesTheDuplicate()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:23", keepFile: null, keepAt: "3:23", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.DoesNotContain("Sum", text, StringComparison.Ordinal);
        Assert.Contains("System.Console.WriteLine(Order.Total(3));", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task JsonPrintsTheEditsAndWarnsAboutAPublicDuplicate()
    {
        var source = ProgramSource.Replace("class Order", "public class Order", StringComparison.Ordinal);
        WriteProject(source);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "9:40", keepFile: PathOf("Program.cs"), keepAt: "3:23", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal(2, document.RootElement.GetProperty("edits").GetArrayLength());
        var warning = Assert.Single(document.RootElement.GetProperty("warnings").EnumerateArray());
        Assert.Equal("visible-outside-workspace", warning.GetProperty("code").GetString());
        Assert.Equal(source, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task DifferentBodiesAreRefused()
    {
        var source = ProgramSource.Replace("2 * qty", "3 * qty", StringComparison.Ordinal);
        WriteProject(source);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:23", keepFile: null, keepAt: "3:23", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("not-equivalent", error, StringComparison.Ordinal);
        Assert.Equal(source, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CommitSubjectSaysThatTheReplacedMethodIsADuplicate()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "5:23", keepFile: null, keepAt: "3:23", apply: false, json: false, commit: CommitRequest.MessageOnly);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains(". r Replace Duplicate `Order.Sum` with `Order.Total`\n", output, StringComparison.Ordinal);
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, string? keepFile, string keepAt, bool apply, bool json, CommitRequest commit = CommitRequest.None)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ReplaceDuplicateMethodArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, keepFile, keepAt, apply, json, Commit: commit);
        var exitCode = await ReplaceDuplicateMethodCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
