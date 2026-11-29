using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the move-static-member command logic against a small restored project on disk.</summary>
public class MoveStaticMemberCommandTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Order\n{\n    public static int Total(int qty) => 2 * qty;\n\n    static void Main()\n    {\n        System.Console.WriteLine(Order.Total(3));\n    }\n}\n\nclass Pricing\n{\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyMovesTheMemberAndUpdatesItsReference()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:23", target: "Pricing", apply: true, json: false);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        var text = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("class Pricing\n{\n    public static int Total(int qty) => 2 * qty;\n}", text);
        Assert.Contains("System.Console.WriteLine(Pricing.Total(3));", text);
    }

    [Fact]
    public async Task JsonPrintsTheEditsWithoutWriting()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "7:40", target: "Pricing", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        Assert.Equal(3, document.RootElement.GetProperty("edits").GetArrayLength());
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task UnknownTargetIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:23", target: "Nowhere", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-target", error);
        Assert.Contains("--create-target", error);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
    }

    [Fact]
    public async Task CreateTargetWritesTheNewFile()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:23", target: "Shop.Billing", apply: true, json: false, createTarget: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal("namespace Shop\n{\n    internal static class Billing\n    {\n        public static int Total(int qty) => 2 * qty;\n    }\n}\n", File.ReadAllText(PathOf("Billing.cs")));
        Assert.Contains("System.Console.WriteLine(Shop.Billing.Total(3));", File.ReadAllText(PathOf("Program.cs")));
        Assert.Contains("target-created", error);
    }

    [Fact]
    public async Task CreateTargetPrintsTheNewFileWithoutWriting()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "3:23", target: "Billing", apply: false, json: false, createTarget: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("--- /dev/null", output);
        Assert.Contains("+internal static class Billing", output);
        Assert.False(File.Exists(PathOf("Billing.cs")));
    }

    [Fact]
    public async Task CreateTargetJsonHasAnEditThatWritesTheNewFile()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "3:23", target: "Billing", apply: false, json: true, createTarget: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var created = Assert.Single(document.RootElement.GetProperty("edits").EnumerateArray(), edit => edit.GetProperty("file").GetString() == "Billing.cs");
        Assert.Equal(1, created.GetProperty("start").GetProperty("line").GetInt32());
        Assert.Equal(1, created.GetProperty("end").GetProperty("line").GetInt32());
        Assert.StartsWith("internal static class Billing", created.GetProperty("newText").GetString(), StringComparison.Ordinal);
        Assert.Contains(document.RootElement.GetProperty("warnings").EnumerateArray(), warning => warning.GetProperty("code").GetString() == "target-created");
    }

    // With default compile items off, the build would not compile a new file unless the project file listed it.
    [Fact]
    public async Task CreateTargetIsRefusedWhenTheProjectListsItsFiles()
    {
        WriteProject();
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile.Replace("</PropertyGroup>", "  <EnableDefaultCompileItems>false</EnableDefaultCompileItems>\n  </PropertyGroup>\n  <ItemGroup>\n    <Compile Include=\"Program.cs\" />\n  </ItemGroup>", StringComparison.Ordinal));
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(at: "3:23", target: "Billing", apply: true, json: false, createTarget: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("new-file-not-in-build", error);
        Assert.False(File.Exists(PathOf("Billing.cs")));
    }

    // A file that can't be written is found before anything is written, so the new file isn't left behind without the edits that go with it.
    [Fact]
    public async Task CreateTargetWritesNothingWhenAFileIsReadOnly()
    {
        WriteProject();
        await RestoreAsync();
        File.SetAttributes(PathOf("Program.cs"), FileAttributes.ReadOnly);
        try
        {
            var (exitCode, _, error) = await RunAsync(at: "3:23", target: "Billing", apply: true, json: false, createTarget: true);

            Assert.True(exitCode == RefactoringCommand.ExitError, error);
            Assert.False(File.Exists(PathOf("Billing.cs")));
            Assert.Equal(ProgramSource, File.ReadAllText(PathOf("Program.cs")));
        }
        finally
        {
            File.SetAttributes(PathOf("Program.cs"), FileAttributes.Normal);
        }
    }

    // B compiles A's `Program.cs` too, so the move would change B's code, which it doesn't check, and B wouldn't compile the new file.
    [Fact]
    public async Task CreateTargetIsRefusedForAFileLinkedIntoAnotherProject()
    {
        Directory.CreateDirectory(PathOf("A"));
        Directory.CreateDirectory(PathOf("B"));
        File.WriteAllText(PathOf("A/A.csproj"), ProjectFile);
        File.WriteAllText(PathOf("A/Program.cs"), ProgramSource);
        File.WriteAllText(PathOf("B/B.csproj"), ProjectFile.Replace("Exe", "Library", StringComparison.Ordinal).Replace("</Project>", "  <ItemGroup>\n    <Compile Include=\"..\\A\\Program.cs\" Link=\"Program.cs\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        File.WriteAllText(PathOf("All.slnx"), "<Solution>\n  <Project Path=\"A/A.csproj\" />\n  <Project Path=\"B/B.csproj\" />\n</Solution>\n");
        await RestoreAsync("All.slnx");

        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new MoveStaticMemberArguments(PathOf("All.slnx"), PathOf("A/Program.cs"), "3:23", "Billing", Apply: true, Json: false, CreateTarget: true);
        var exitCode = await MoveStaticMemberCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);

        Assert.True(exitCode == RefactoringCommand.ExitRefused, error.ToString());
        Assert.Contains("shared by several projects", error.ToString(), StringComparison.Ordinal);
        Assert.Equal(ProgramSource, File.ReadAllText(PathOf("A/Program.cs")));
        Assert.False(File.Exists(PathOf("A/Billing.cs")));
    }

    [Fact]
    public async Task WideningIsReportedAsAWarning()
    {
        WriteProject();
        File.WriteAllText(PathOf("Program.cs"), ProgramSource.Replace("public static int Total", "static int Total", StringComparison.Ordinal).Replace("Order.Total(3)", "Total(3)", StringComparison.Ordinal));
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(at: "3:16", target: "Pricing", apply: false, json: true, widenAccessibility: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var warning = Assert.Single(document.RootElement.GetProperty("warnings").EnumerateArray());
        Assert.Equal("accessibility-widened", warning.GetProperty("code").GetString());
        Assert.Equal("`Total` is widened from `private` to `internal`.", warning.GetProperty("message").GetString());
    }

    string PathOf(string name) => Path.Combine(this._directory, name);

    void WriteProject()
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Program.cs"), ProgramSource);
    }

    async Task RestoreAsync(string workspace = "Sample.csproj")
    {
        var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
        var startInfo = new ProcessStartInfo(dotnet, ["restore", PathOf(workspace)])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var restore = Process.Start(startInfo)!;
        var output = await restore.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await restore.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(restore.ExitCode == 0, output);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string at, string target, bool apply, bool json, bool widenAccessibility = false, bool createTarget = false)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new MoveStaticMemberArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), at, target, apply, json, widenAccessibility, createTarget);
        var exitCode = await MoveStaticMemberCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
