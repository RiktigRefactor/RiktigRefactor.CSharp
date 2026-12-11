using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.RemoveUnusedUsing;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the unroll-loop command logic against a small restored project on disk.</summary>
public class RemoveUnusedUsingCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "using System;\nusing System.Text;\n\nclass Program\n{\n    static void Main()\n    {\n        Console.WriteLine(1);\n    }\n}\n";

    const string UsedProgramSource = "using System;\nusing System.Text;\n\nclass Program\n{\n    static void Main()\n    {\n        Console.WriteLine(new StringBuilder(\"a\"));\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyDeletesTheUnusedDirective()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "2:1", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(ProgramSource.Replace("using System.Text;\n", string.Empty, StringComparison.Ordinal), File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsOneEditAndLeavesTheFileAlone()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "2:1", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edit = Assert.Single(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal("Program.cs", edit.GetProperty("file").GetString());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task UsedDirectiveIsRefused()
    {
        WriteProject(UsedProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "2:1", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("name-is-used", error);
        Assert.Equal(UsedProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffAUsingIsRefused()
    {
        WriteProject(ProgramSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "4:1", apply: true, json: false);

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
        var exitCode = await CursorCommand.RunAsync(arguments, RemoveUnusedUsingRefactoring.RemoveAsync, CommitDescriptions.InMember("remove-unused-using", "remove unused using"), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
