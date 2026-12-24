using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the make-method-static command logic against a small restored project on disk.</summary>
public class MakeMethodStaticCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Order\n{\n    int price = 2;\n\n    public int Total(int qty) => price * qty;\n\n    static void Main()\n    {\n        var order = new Order();\n        System.Console.WriteLine(order.Total(3));\n    }\n}\n";

    const string CallerArgumentExpressionSource = "using System.Runtime.CompilerServices;\n\nclass Order\n{\n    public int Total(int qty) => 2 * qty;\n\n    static void Main()\n    {\n        var order = new Order();\n        System.Console.WriteLine(Log.Expr(order.Total(3)));\n    }\n}\n\nstatic class Log\n{\n    public static string Expr(int value, [CallerArgumentExpression(\"value\")] string text = \"\") => text;\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyRewritesTheMethodAndItsCall()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:16", receiverName: null, apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("public static int Total(Order order, int qty) => order.price * qty;", text);
        Assert.Contains("System.Console.WriteLine(Order.Total(order, 3));", text);
    }

    [Fact]
    public async Task JsonUsesTheReceiverName()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "10:40", receiverName: "self", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Contains(document.RootElement.GetProperty("edits").EnumerateArray(), edit => edit.GetProperty("newText").GetString()!.Contains("Order self", StringComparison.Ordinal));
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CursorOffAMethodIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:5", receiverName: null, apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-symbol", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task ChangedCallerInfoIsRefusedWithASuggestion()
    {
        WriteProject(CallerArgumentExpressionSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:16", receiverName: null, apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (caller-info): `Log.Expr(order.Total(3))`", error);
        Assert.Contains("--allow-caller-info-changes", error);
        Assert.Equal(CallerArgumentExpressionSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task AllowedCallerInfoChangeIsReportedAsAWarning()
    {
        WriteProject(CallerArgumentExpressionSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "5:16", receiverName: null, apply: true, json: false, allowCallerInfoChanges: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("Warning (caller-info-changed): `Log.Expr(order.Total(3))`", error);
        Assert.Contains("Log.Expr(Order.Total(order, 3))", File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CommitMessageSaysThatBehaviorMayChangeWhenTheOptionWasNeeded()
    {
        WriteProject(CallerArgumentExpressionSource);
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "5:16", receiverName: null, apply: false, json: false, allowCallerInfoChanges: true, commit: CommitRequest.MessageOnly);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("! r Make Static `Order.Total`\n\nMake Method Static in 1 file.\nBehavior may change: relied on allowCallerInfoChanges.\n", output);
    }

    [Fact]
    public async Task CommitMessageKeepsTheProvenPrefixWhenTheOptionWasNotNeeded()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, error) = await RunAsync(at: "5:16", receiverName: null, apply: false, json: false, allowCallerInfoChanges: true, commit: CommitRequest.MessageOnly);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains(". r Make Static `Order.Total`\n\nBehavior-preserving Make Method Static in 1 file.\n", output);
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

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, string? receiverName, bool apply, bool json, bool allowCallerInfoChanges = false, CommitRequest commit = CommitRequest.None)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new MakeMethodStaticArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, receiverName, apply, json, allowCallerInfoChanges, commit);
        var exitCode = await MakeMethodStaticCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
