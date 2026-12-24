using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the reorder-parameters command logic against a small restored project on disk.</summary>
public class ReorderParametersCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = """
        class Order
        {
            public static int Quote(int price, int qty, params int[] extras) => price * qty + extras.Length;

            static int Next(int value) => value + 1;

            static void Main()
            {
                System.Console.WriteLine(Quote(3, 4));
                System.Console.WriteLine(Quote(Next(1), Next(2)));
            }
        }

        """;

    const string SourceThatNeedsTheOption = """
        class Order
        {
            public static int Quote(int price, int qty, params int[] extras) => price * qty + extras.Length;

            static int Next(int value) => value + 1;

            static void Main()
            {
                System.Console.WriteLine(Quote(Next(1), Next(2), 3));
                System.Console.WriteLine(Quote(3, 4, 5));
                System.Console.WriteLine(Quote(Next(6), Next(7), 8, 9));
            }
        }

        """;

    static readonly string[] NewOrder = ["qty", "price", "extras"];

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyReordersTheParametersAndTheArguments()
    {
        await CreateProjectAsync(ProgramSource);

        var (exitCode, _, error) = await RunAsync(NewOrder, apply: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(
            ProgramSource
                .Replace("int price, int qty", "int qty, int price", StringComparison.Ordinal)
                .Replace("Quote(3, 4)", "Quote(4, 3)", StringComparison.Ordinal)
                .Replace("Quote(Next(1), Next(2))", "Quote(price: Next(1), qty: Next(2))", StringComparison.Ordinal),
            ReadProgram());
    }

    [Fact]
    public async Task JsonHasTheEditsAndWritesNothing()
    {
        await CreateProjectAsync(ProgramSource);

        var (exitCode, output, _) = await RunAsync(NewOrder, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal("success", document.RootElement.GetProperty("status").GetString());
        Assert.NotEmpty(document.RootElement.GetProperty("edits").EnumerateArray());
        Assert.Equal(ProgramSource, ReadProgram());
    }

    [Fact]
    public async Task JsonRefusalHasAReasonForEveryBlockingCall()
    {
        await CreateProjectAsync(SourceThatNeedsTheOption);

        var (exitCode, output, _) = await RunAsync(NewOrder, apply: true, json: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        using var document = JsonDocument.Parse(output);
        var reasons = document.RootElement.GetProperty("reasons").EnumerateArray().ToList();
        Assert.All(reasons, reason => Assert.Equal("evaluation-order", reason.GetProperty("code").GetString()));
        Assert.All(reasons, reason => Assert.Contains("--allow-evaluation-order-changes", reason.GetProperty("suggestion").GetString(), StringComparison.Ordinal));
        Assert.Equal([9, 11], reasons.Select(reason => reason.GetProperty("location").GetProperty("start").GetProperty("line").GetInt32()));
        Assert.Equal(SourceThatNeedsTheOption, ReadProgram());
    }

    [Fact]
    public async Task AllowedChangeOfTheOrderIsReportedAsAWarningAtEachCallThatNeedsIt()
    {
        await CreateProjectAsync(SourceThatNeedsTheOption);

        var (exitCode, _, error) = await RunAsync(NewOrder, apply: true, allowEvaluationOrderChanges: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(2, error.Split("Warning (evaluation-order-changed)").Length - 1);
        Assert.Contains("Quote(Next(2), Next(1), 3)", ReadProgram(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task CommitMessageIsThatOfAProvenRefactoring()
    {
        await CreateProjectAsync(ProgramSource);

        var (exitCode, output, error) = await RunForCommitMessageAsync();

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains(
            ". r Reorder Parameters of `Order.Quote`\n\nBehavior-preserving Reorder Parameters in 1 file.\n\nRefactor: reorder-parameters csharp Program.cs:3:23 {\"parameters\":[\"qty\",\"price\",\"extras\"]}\n",
            output,
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task CommitMessageKeepsTheProvenPrefixWhenTheOptionWasNotNeeded()
    {
        await CreateProjectAsync(ProgramSource);

        var (_, output, _) = await RunForCommitMessageAsync("--allow-evaluation-order-changes");

        Assert.Contains(". r Reorder Parameters of `Order.Quote`\n\nBehavior-preserving Reorder Parameters in 1 file.\n", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CommitMessageSaysThatBehaviorMayChangeWhenTheOptionWasNeeded()
    {
        await CreateProjectAsync(SourceThatNeedsTheOption);

        var (_, output, _) = await RunForCommitMessageAsync("--allow-evaluation-order-changes");

        Assert.Contains(
            "! r Reorder Parameters of `Order.Quote`\n\nReorder Parameters in 1 file.\nBehavior may change: relied on allowEvaluationOrderChanges.\n\nRefactor: reorder-parameters csharp Program.cs:3:23 {\"allowEvaluationOrderChanges\":true,\"parameters\":[\"qty\",\"price\",\"extras\"]}\n",
            output,
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task AMissingNameIsRefused()
    {
        await CreateProjectAsync(ProgramSource);

        var (exitCode, _, error) = await RunAsync(["qty", "price"], apply: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (invalid-order): The parameter `extras` is missing", error, StringComparison.Ordinal);
        Assert.Equal(ProgramSource, ReadProgram());
    }

    [Fact]
    public async Task TheBuiltToolTakesTheOptions()
    {
        await CreateProjectAsync(SourceThatNeedsTheOption);

        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync(
            "reorder-parameters", "--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--at", "3:23", "--parameters", "qty", "price", "extras", "--allow-evaluation-order-changes", "--experimental");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("+    public static int Quote(int qty, int price, params int[] extras)", output, StringComparison.Ordinal);
        Assert.Contains("Warning (evaluation-order-changed)", error, StringComparison.Ordinal);
    }

    Task<(int ExitCode, string Output, string Error)> RunForCommitMessageAsync(params string[] flags)
        => CommandLineRun.RunAsync("reorder-parameters", ["--workspace", PathOf("Sample.csproj"), "--file", PathOf("Program.cs"), "--at", "3:23", "--parameters", "qty", "price", "extras", "--commit-message", .. flags]);

    string ReadProgram() => File.ReadAllText(PathOf("Program.cs"));

    async Task CreateProjectAsync(string source)
    {
        WriteProject(source);
        await RestoreAsync();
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(IReadOnlyList<string> parameters, bool apply = false, bool json = false, bool allowEvaluationOrderChanges = false)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ReorderParametersArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), "3:23", parameters, apply, json, allowEvaluationOrderChanges);
        var exitCode = await ReorderParametersCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
