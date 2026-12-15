using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Runs the extract-iife command logic against a small project on disk.
/// Unlike rename, extraction needs the types of expressions, so the project is restored first; without that, every type is unknown and the tool refuses.
/// </summary>
public class ExtractIifeCommandTests : IDisposable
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

    const string LambdaInStaticConstructorSource = "using System;\nusing System.Collections.Generic;\n\nclass Program\n{\n    static readonly List<Action> Handlers = new();\n\n    static Program()\n    {\n        Handlers.Add(() => { });\n    }\n\n    static void Main() => Console.WriteLine(Handlers.Count);\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesTheLambda()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, _) = await RunAsync(from: "6:21", to: "6:26", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("var total = ((System.Func<int, int>)(static (a) => a * 2))(a) + 2;", File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsOneEdit()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:21", to: "6:26", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edit = Assert.Single(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal("Program.cs", edit.GetProperty("file").GetString());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task PartialTokenIsRefused()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(from: "6:22", to: "6:26", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-selection", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task EndBeforeStartExitsWithTwo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(from: "6:26", to: "6:21", apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("is before", error);
    }

    [Fact]
    public async Task DelegateIdentityChangeIsRefusedWithASuggestion()
    {
        WriteProject(LambdaInStaticConstructorSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "10:9", to: "10:33", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (method-identity-observable): `() => { }`", error);
        Assert.Contains("--allow-delegate-identity-changes", error);
        Assert.Equal(LambdaInStaticConstructorSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task AllowedDelegateIdentityChangeIsReportedAsAWarning()
    {
        WriteProject(LambdaInStaticConstructorSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "10:9", to: "10:33", apply: true, json: false, allowDelegateIdentityChanges: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("Warning (delegate-identity-changed): `() => { }`", error);
        Assert.Contains("static () =>", File.ReadAllText(PathOf("Program.cs")));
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string from, string to, bool apply, bool json, bool allowDelegateIdentityChanges = false)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractIifeArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), from, to, apply, json, AllowDelegateIdentityChanges: allowDelegateIdentityChanges);
        var exitCode = await ExtractIifeCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
