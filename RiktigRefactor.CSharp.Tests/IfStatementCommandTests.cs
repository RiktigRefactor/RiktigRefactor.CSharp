using System.Diagnostics;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the built command-line tool with the refactorings that restructure `if` statements against a small project in a temporary git repository.</summary>
public class IfStatementCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public static TheoryData<string, string, string, string, string> Changes { get; } = new()
    {
        {
            "split-and-condition",
            "8:9",
            "if (a && b)\n{\n    Log();\n}",
            "if (a)\n{\n    if (b)\n    {\n        Log();\n    }\n}",
            ". r Split And-Condition in `Program.Run`"
        },
        {
            "join-nested-ifs",
            "8:9",
            "if (a)\n{\n    if (b)\n    {\n        Log();\n    }\n}",
            "if (a && b)\n{\n    Log();\n}",
            ". r Join Nested Ifs in `Program.Run`"
        },
        {
            "chain-exclusive-ifs",
            "8:9",
            "if (n == 0)\n{\n    Log();\n}\nif (n == 1)\n{\n    Log();\n}",
            "if (n == 0)\n{\n    Log();\n}\nelse if (n == 1)\n{\n    Log();\n}",
            ". r Chain Exclusive Ifs in `Program.Run`"
        },
        {
            "consolidate-duplicate-conditional-fragments",
            "8:9",
            "if (a)\n{\n    n = 1;\n    Log();\n}\nelse\n{\n    Log();\n}",
            "if (a)\n{\n    n = 1;\n}\nelse\n{\n}\nLog();",
            ". r Consolidate Duplicate Conditional Fragments in `Program.Run`"
        },
        {
            "move-statement-into-branches",
            "15:9",
            "if (a)\n{\n    n = 1;\n}\nelse\n{\n}\nLog();",
            "if (a)\n{\n    n = 1;\n    Log();\n}\nelse\n{\n    Log();\n}",
            ". r Move Statement into Branches in `Program.Run`"
        },
        {
            "simplify-constant-condition",
            "8:9",
            "if (1 == 2)\n{\n    n = 1;\n}\nelse\n{\n    Log();\n}",
            "Log();",
            ". r Simplify Constant Condition in `Program.Run`"
        },
    };

    public void Dispose()
    {
        foreach (var file in Directory.EnumerateFiles(this._directory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }

        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task PreviewWritesNothingAndCommitAppliesAndCommits(string command, string at, string before, string after, string subject)
    {
        await File.WriteAllTextAsync(PathOf("Sample.csproj"), ProjectFile, TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(PathOf(".gitignore"), "bin/\nobj/\n", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(PathOf("Program.cs"), ProgramWith(before), TestContext.Current.CancellationToken);
        await RunProcessAsync("dotnet", "restore", PathOf("Sample.csproj"));
        await CommitEverythingAsync();
        string[] arguments = [command, "--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--at", at, "--experimental"];

        var preview = await ExperimentalRefactoringsTests.RunToolAsync(arguments);

        Assert.True(preview.ExitCode == RefactoringCommand.ExitSuccess, preview.Error);
        Assert.Equal(ProgramWith(before), await ReadProgramAsync());

        var commit = await ExperimentalRefactoringsTests.RunToolAsync([.. arguments, "--commit"]);

        Assert.True(commit.ExitCode == RefactoringCommand.ExitSuccess, commit.Error);
        Assert.Equal(ProgramWith(after), await ReadProgramAsync());
        Assert.Equal(string.Empty, await GitAsync("status", "--porcelain"));
        var message = await GitAsync("log", "-1", "--format=%B");
        Assert.StartsWith(subject + "\n", message, StringComparison.Ordinal);
        Assert.Contains($"Refactor: {command} csharp Program.cs:{at}", message, StringComparison.Ordinal);
    }

    static string ProgramWith(string statements)
        => "class Program\n{\n    static void Log()\n    {\n    }\n    static void Run(bool a, bool b, int n)\n    {\n        "
            + statements.Replace("\n", "\n        ", StringComparison.Ordinal)
            + "\n    }\n\n    static void Main() => Run(true, true, 1);\n}\n";

    string PathOf(string name) => Path.Combine(this._directory, name);

    async Task<string> ReadProgramAsync() => (await File.ReadAllTextAsync(PathOf("Program.cs"), TestContext.Current.CancellationToken)).ReplaceLineEndings("\n");

    async Task CommitEverythingAsync()
    {
        await GitAsync("init", "--quiet");
        await GitAsync("config", "user.name", "Test");
        await GitAsync("config", "user.email", "test@example.com");
        await GitAsync("config", "commit.gpgsign", "false");
        await GitAsync("config", "core.autocrlf", "false");
        await GitAsync("add", "--all");
        await GitAsync("commit", "--quiet", "--message", "Start");
    }

    Task<string> GitAsync(params string[] arguments) => RunProcessAsync("git", ["-C", this._directory, .. arguments]);

    static async Task<string> RunProcessAsync(string program, params string[] arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(program, arguments) { RedirectStandardOutput = true, RedirectStandardError = true })!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(process.ExitCode == 0, await output + await error);
        return (await output).ReplaceLineEndings("\n");
    }
}
