using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the CLI logic against a small project on disk, which exercises MSBuild workspace loading.</summary>
public class RenameCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string CalculatorSource = "static class Calculator\n{\n    public static int Double(int value) => value * 2;\n}\n";

    const string ProgramSource = "class Program\n{\n    static void Main()\n    {\n        System.Console.WriteLine(Calculator.Double(21));\n    }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task PreviewPrintsDiffAndLeavesFilesAlone()
    {
        WriteProject();

        var (exitCode, output, _) = await RunAsync(newName: "Twice", apply: false, json: false);

        Assert.Equal(RenameCommand.ExitSuccess, exitCode);
        Assert.Contains("-    public static int Double(int value) => value * 2;", output);
        Assert.Contains("+    public static int Twice(int value) => value * 2;", output);
        Assert.Contains("+        System.Console.WriteLine(Calculator.Twice(21));", output);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    [Fact]
    public async Task ApplyWritesFilesAcrossTheProject()
    {
        WriteProject();

        var (exitCode, _, _) = await RunAsync(newName: "Twice", apply: true, json: false);

        Assert.Equal(RenameCommand.ExitSuccess, exitCode);
        Assert.Equal(CalculatorSource.Replace("Double", "Twice", StringComparison.Ordinal), File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Equal(ProgramSource.Replace("Double", "Twice", StringComparison.Ordinal), File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task JsonPrintsEditsWithoutSolution()
    {
        WriteProject();

        var (exitCode, output, _) = await RunAsync(newName: "Twice", apply: false, json: true);

        Assert.Equal(RenameCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal("success", document.RootElement.GetProperty("status").GetString());
        var edits = document.RootElement.GetProperty("edits");
        Assert.Equal(2, edits.GetArrayLength());
        Assert.Equal("Twice", edits[0].GetProperty("newText").GetString());
        Assert.Equal(Path.GetDirectoryName(PathOf("Sample.csproj")), document.RootElement.GetProperty("workspaceRoot").GetString());
        Assert.All(edits.EnumerateArray(), edit => Assert.Matches(@"^(Calculator|Program)\.cs$", edit.GetProperty("file").GetString()!));
        Assert.Equal(3, edits[0].GetProperty("start").GetProperty("line").GetInt32());
        Assert.False(document.RootElement.TryGetProperty("newSolution", out _));
    }

    [Fact]
    public async Task RefusalExitsWithOneAndWritesNothing()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(newName: "class", apply: true, json: false);

        Assert.Equal(RenameCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-identifier", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    // A preview fails like `--apply` would, instead of promising a change that can't be made.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FailsAndWritesNothingWhenAnyFileCannotBeRewritten(bool apply)
    {
        WriteProject();
        var latin1Comment = new byte[] { (byte)'/', (byte)'/', (byte)' ', 0xE9, (byte)'\n' };
        File.WriteAllBytes(PathOf("Program.cs"), [.. System.Text.Encoding.UTF8.GetBytes(ProgramSource), .. latin1Comment]);
        File.WriteAllBytes(PathOf("A.cs"), System.Text.Encoding.UTF8.GetBytes("static class A\n{\n    static int Use() => Calculator.Double(1);\n}\n"));

        var (exitCode, output, error) = await RunAsync(newName: "Twice", apply: apply, json: false);

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Empty(output);
        Assert.Contains("UTF-8", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
        Assert.Contains("Double", File.ReadAllText(PathOf("A.cs")));
    }

    // The compiler reads each byte of the `é` as a character of its own, so writing the file as UTF-8 would change the string.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FailsAndWritesNothingWhenTheProjectReadsTheFileInAnotherEncoding(bool apply)
    {
        WriteProject();
        var projectPath = Directory.EnumerateFiles(Path.GetDirectoryName(PathOf("Calculator.cs"))!, "*.csproj").Single();
        File.WriteAllText(projectPath, File.ReadAllText(projectPath).Replace("</PropertyGroup>", "<CodePage>1252</CodePage></PropertyGroup>", StringComparison.Ordinal));
        var source = CalculatorSource + "static class Word { public const string Accented = \"é\"; }\n";
        File.WriteAllText(PathOf("Calculator.cs"), source);

        var (exitCode, output, error) = await RunAsync(newName: "Twice", apply: apply, json: false);

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Empty(output);
        Assert.Contains("another encoding", error);
        Assert.Equal(source, File.ReadAllText(PathOf("Calculator.cs")));
    }

    // An editor or a virus scanner can hold a file open, and a file that isn't read can't be changed.
    [Fact]
    public async Task AFileThatCannotBeReadExitsWithTwoAndWritesNothing()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows keeps other processes from reading a file that one holds open.");
        WriteProject();
        File.WriteAllText(PathOf("A.cs"), "static class A\n{\n    static int Use() => Calculator.Double(1);\n}\n");
        int exitCode;
        string error;
        using (new FileStream(PathOf("A.cs"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            (exitCode, _, error) = await RunAsync(newName: "Twice", apply: true, json: false);
        }

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Contains("A.cs", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    // The tool can't change the Visual Basic code, which may call what it renames.
    [Fact]
    public async Task ASolutionWithAVisualBasicProjectExitsWithTwo()
    {
        WriteProject();
        var directory = Path.GetDirectoryName(PathOf("Calculator.cs"))!;
        var projectFile = Directory.EnumerateFiles(directory, "*.csproj").Single();
        Directory.CreateDirectory(Path.Combine(directory, "Basic"));
        File.WriteAllText(Path.Combine(directory, "Basic", "Basic.vbproj"), """<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>""");
        File.WriteAllText(Path.Combine(directory, "Basic", "Module1.vb"), "Module Module1\nEnd Module\n");
        File.WriteAllText(Path.Combine(directory, "All.slnx"), $"""<Solution><Project Path="{Path.GetFileName(projectFile)}" /><Project Path="Basic/Basic.vbproj" /></Solution>""");

        var (exitCode, _, error) = await RunAsync(newName: "Twice", apply: true, json: false, workspace: Path.Combine(directory, "All.slnx"));

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Contains("Visual Basic", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    [Fact]
    public async Task UnknownFileExitsWithTwo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(newName: "Twice", apply: false, json: false, file: "Missing.cs");

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Contains("not part of the workspace", error);
    }

    [Fact]
    public async Task ApplyKeepsByteOrderMarkAndCrlfLineEndings()
    {
        WriteProject();
        var crlfSource = CalculatorSource.Replace("\n", "\r\n", StringComparison.Ordinal);
        File.WriteAllBytes(PathOf("Calculator.cs"), [0xEF, 0xBB, 0xBF, .. System.Text.Encoding.UTF8.GetBytes(crlfSource)]);

        var (exitCode, _, _) = await RunAsync(newName: "Twice", apply: true, json: false);

        Assert.Equal(RenameCommand.ExitSuccess, exitCode);
        var expected = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(System.Text.Encoding.UTF8.GetBytes(crlfSource.Replace("Double", "Twice", StringComparison.Ordinal)));
        Assert.Equal(expected, File.ReadAllBytes(PathOf("Calculator.cs")));
    }

    [Theory]
    [InlineData("3")]
    [InlineData("0:1")]
    [InlineData("a:b")]
    [InlineData("1:2:3")]
    public async Task MalformedPositionExitsWithTwoAndWritesNothing(string at)
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(newName: "Twice", apply: true, json: false, at: at);

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Contains("is not a position", error);
        Assert.Equal(CalculatorSource, File.ReadAllText(PathOf("Calculator.cs")));
    }

    [Fact]
    public async Task UnsupportedWorkspaceExtensionExitsWithTwo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(newName: "Twice", apply: false, json: false, workspace: "Calculator.cs");

        Assert.Equal(RenameCommand.ExitError, exitCode);
        Assert.Contains("Unsupported workspace", error);
    }

    string PathOf(string name) => Path.Combine(this._directory, name);

    void WriteProject()
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Calculator.cs"), CalculatorSource);
        File.WriteAllText(PathOf("Program.cs"), ProgramSource);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string newName, bool apply, bool json, string file = "Calculator.cs", string at = "3:23", string workspace = "Sample.csproj")
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new RenameArguments(PathOf(workspace), PathOf(file), at, newName, apply, json);
        var exitCode = await RenameCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
