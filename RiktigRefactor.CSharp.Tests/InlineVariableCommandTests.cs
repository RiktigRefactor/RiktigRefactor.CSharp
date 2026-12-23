using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the inline-variable command logic against a small restored project on disk.</summary>
public class InlineVariableCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        var rate = 3;\n        System.Console.WriteLine(rate * 2 + rate);\n    }\n}\n";

    const string ReassignedSource = "class Program\n{\n    static void Main()\n    {\n        var rate = 3;\n        rate = 4;\n        System.Console.WriteLine(rate * 2);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyInlinesTheUsesAndDeletesTheDeclaration()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:13", apply: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal("class Program\n{\n    static void Main()\n    {\n        System.Console.WriteLine(3 * 2 + 3);\n    }\n}\n", File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PreviewPrintsADiffAndLeavesTheFile()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "6:34", apply: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("-        var rate = 3;", output);
        Assert.Contains("+        System.Console.WriteLine(3 * 2 + 3);", output);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task ReassignedVariableIsRefused()
    {
        WriteProject(ReassignedSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:13", apply: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("not-assigned-once", error);
        Assert.Equal(ReassignedSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CommitSubjectNamesTheVariableAndItsMember()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (_, output, _) = await RunAsync(at: "6:34", apply: false, json: true, CommitRequest.MessageOnly);

        using var document = JsonDocument.Parse(output);
        Assert.Equal(". r Inline Variable `rate` in `Program.Main`", document.RootElement.GetProperty("commit").GetProperty("subject").GetString());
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, bool apply, bool json = false, CommitRequest commit = CommitRequest.None)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new CursorArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, apply, json, Commit: commit);
        var exitCode = await CursorCommand.RunAsync(arguments, InlineVariableRefactoring.InlineAsync, CommitDescriptions.LocalInMember("inline-variable", "Inline Variable"), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
