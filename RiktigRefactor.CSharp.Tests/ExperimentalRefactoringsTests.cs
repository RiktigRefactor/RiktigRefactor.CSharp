using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the built command-line tool, because which commands are experimental is decided where it defines them.</summary>
public class ExperimentalRefactoringsTests
{
    static readonly string[] CommandsThatRunWithoutTheOption = ["skill", "install", "report-issue", "doctor", "rename", "extract-iife", "extract-method", "move-static-member"];

    [Fact]
    public async Task EveryCommandButTheOnesThatRunWithoutTheOptionNeedsIt()
    {
        var (_, rootHelp, _) = await RunToolAsync("--help");
        var commands = rootHelp[rootHelp.IndexOf("Commands:", StringComparison.Ordinal)..].Split('\n').Skip(1)
            .Where(line => line.StartsWith("  ", StringComparison.Ordinal) && line[2] != ' ')
            .Select(line => line.Trim().Split(' ')[0])
            .ToList();

        Assert.Contains("unroll-loop", commands);
        foreach (var command in commands)
        {
            var (_, help, _) = await RunToolAsync(command, "--help");
            Assert.Equal(!CommandsThatRunWithoutTheOption.Contains(command), help.Contains("--experimental", StringComparison.Ordinal));
        }
    }

    [Fact]
    public async Task WithoutTheOptionItRefusesAndNamesTheOption()
    {
        var (exitCode, output, error) = await RunToolAsync("unroll-loop", "--workspace", "App.csproj", "--file", "Program.cs", "--at", "1:1");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Empty(output);
        Assert.Contains("Refused (experimental-refactoring)", error);
        Assert.Contains("--experimental", error);
    }

    [Fact]
    public async Task TheRefusalIsAvailableAsJson()
    {
        var (exitCode, output, _) = await RunToolAsync("unroll-loop", "--workspace", "App.csproj", "--file", "Program.cs", "--at", "1:1", "--json");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal("refused", document.RootElement.GetProperty("status").GetString());
        Assert.Equal("experimental-refactoring", document.RootElement.GetProperty("reasons")[0].GetProperty("code").GetString());
    }

    [Fact]
    public async Task WithTheOptionItRuns()
    {
        var (exitCode, _, error) = await RunToolAsync("unroll-loop", "--workspace", "Missing.csproj", "--file", "Program.cs", "--at", "1:1", "--experimental");

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("Missing.csproj", error);
    }

    internal static async Task<(int ExitCode, string Output, string Error)> RunToolAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet", [typeof(RefactoringCommand).Assembly.Location, .. arguments]) { RedirectStandardOutput = true, RedirectStandardError = true };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return (process.ExitCode, await output, await error);
    }
}
