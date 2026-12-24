using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Runs the extract-constant command logic against a small project on disk.
/// Unlike rename, extraction needs the types of expressions, so the project is restored first; without that, every type is unknown and the tool refuses.
/// </summary>
public class ExtractConstantCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        var a = 20;\n        var total = a * 2 + 2;\n        System.Console.WriteLine(total);\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesTheConstantAndReplacesTheAdditionalOccurrence()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, _) = await RunAsync(from: "6:25", to: "6:26", name: "Factor", additional: ["6:29-6:30"], apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        var written = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("private const int Factor = 2;", written);
        Assert.Contains("var total = a * Factor + Factor;", written);
    }

    [Fact]
    public async Task JsonPrintsTheEditsWithoutWriting()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:25", to: "6:26", name: "Factor", additional: ["6:29-6:30"], apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edits = document.RootElement.GetProperty("edits").EnumerateArray().ToList();
        Assert.Equal(3, edits.Count);
        Assert.All(edits, edit => Assert.Equal("Program.cs", edit.GetProperty("file").GetString()));
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task SelectionThatIsNotALiteralIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "6:21", to: "6:22", name: "Factor", additional: [], apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-selection", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task KeywordNameIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "6:25", to: "6:26", name: "class", additional: [], apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-identifier", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task EndBeforeStartExitsWithTwo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(from: "6:26", to: "6:25", name: "Factor", additional: [], apply: false, json: false);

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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string from, string to, string name, string[] additional, bool apply, bool json)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractConstantArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), from, to, name, additional, apply, json);
        var exitCode = await ExtractConstantCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
