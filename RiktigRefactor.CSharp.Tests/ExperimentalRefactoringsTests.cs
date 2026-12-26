using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the built command-line tool, because which commands are experimental is decided where it defines them.</summary>
public class ExperimentalRefactoringsTests
{
    static readonly string[] CommandsThatRunWithoutTheOption = ["skill", "install", "report-issue", "doctor", "request", "explain-refusal", "mcp", "rename", "extract-iife", "extract-method", "move-static-member"];

    static readonly string[] ProvenRefactorings = ["RenameRefactoring", "ExtractIifeRefactoring", "ExtractMethodRefactoring", "MoveStaticMemberRefactoring"];

    [Fact]
    public async Task EveryCommandButTheProvenOnesNeedsTheOption()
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

    /// <summary>The check is in the library, so that an interface that forgets it can't run one of these.</summary>
    [Fact]
    public async Task EveryExperimentalRefactoringInTheLibraryRefusesWithoutTheOption()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = "class Program { static void Main() { } }" });
        var document = solution.Projects.Single().DocumentIds[0];
        var refactorings = typeof(RefactoringResult).Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Refactoring", StringComparison.Ordinal) && !ProvenRefactorings.Contains(type.Name))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.ReturnType == typeof(Task<RefactoringResult>))
            .ToList();

        Assert.Equal(23, refactorings.Count);
        foreach (var refactoring in refactorings)
        {
            object?[] arguments = [.. refactoring.GetParameters().Select(parameter => parameter switch
            {
                { HasDefaultValue: true } => parameter.ParameterType.IsValueType && parameter.DefaultValue is null ? Activator.CreateInstance(parameter.ParameterType) : parameter.DefaultValue,
                _ when parameter.ParameterType == typeof(Solution) => solution,
                _ when parameter.ParameterType == typeof(IReadOnlyDictionary<string, string>) => new Dictionary<string, string>(),
                _ when parameter.ParameterType == typeof(DocumentId) => document,
                _ when parameter.ParameterType == typeof(string) => "name",
                _ when parameter.ParameterType == typeof(IReadOnlyList<string>) => Array.Empty<string>(),
                _ => Activator.CreateInstance(parameter.ParameterType),
            })];
            var result = await (Task<RefactoringResult>)refactoring.Invoke(null, arguments)!;

            Assert.True(result.Reasons is [{ Code: RefusalCodes.ExperimentalRefactoring }], $"{refactoring.DeclaringType!.Name} ran without the option.");
        }
    }

    internal static Task<(int ExitCode, string Output, string Error)> RunToolAsync(params string[] arguments)
        => RunToolInAsync(null, arguments);

    /// <param name="directory">The current directory of the tool, or null for that of the tests.</param>
    internal static async Task<(int ExitCode, string Output, string Error)> RunToolInAsync(string? directory, params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet", [typeof(RefactoringCommand).Assembly.Location, .. arguments]) { RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = directory ?? string.Empty };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return (process.ExitCode, await output, await error);
    }
}
