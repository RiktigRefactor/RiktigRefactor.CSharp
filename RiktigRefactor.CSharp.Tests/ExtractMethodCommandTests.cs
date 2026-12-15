using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Runs the extract-method command logic against a small project on disk.
/// Unlike rename, extraction needs the types of expressions, so the project is restored first; without that, every type is unknown and the tool refuses.
/// </summary>
public class ExtractMethodCommandTests : IDisposable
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

    const string MethodGroupInGenericMethodSource = "class Program\n{\n    static T Make<T>() => default!;\n\n    static bool Same<T>()\n    {\n        System.Func<T> first = Make<T>;\n        System.Func<T> second = Make<T>;\n        return first == second;\n    }\n\n    static void Main() => System.Console.WriteLine(Same<int>());\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ApplyWritesTheMethodAndTheCall()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, _) = await RunAsync(from: "6:21", to: "6:26", apply: true, json: false);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        var changed = File.ReadAllText(PathOf("Program.cs"));
        Assert.Contains("var total = Twice(a) + 2;", changed);
        Assert.Contains("\n\n    private static int Twice(int a) => a * 2;\n", changed);
    }

    [Fact]
    public async Task JsonPrintsTheCallAndTheMethod()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:21", to: "6:26", apply: false, json: true);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var edits = document.RootElement.GetProperty("edits").EnumerateArray().ToList();
        Assert.Equal(["Twice(a)", "\n\n    private static int Twice(int a) => a * 2;"], edits.Select(edit => edit.GetProperty("newText").GetString()));
        Assert.All(edits, edit => Assert.Equal("Program.cs", edit.GetProperty("file").GetString()));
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
    public async Task CommitMessageNamesTheMethodAndTheMemberItCameFrom()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, output, _) = await RunAsync(from: "6:21", to: "6:26", apply: false, json: true, commit: CommitRequest.MessageOnly);

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        using var document = JsonDocument.Parse(output);
        var commit = document.RootElement.GetProperty("commit");
        Assert.Equal(". r extract method `Program.Twice` from `Program.Main`", commit.GetProperty("subject").GetString());
        Assert.StartsWith("Refactor: extract-method csharp Program.cs:6:21-6:26 --new-name Twice\n", commit.GetProperty("trailer").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task NameThatIsUsedIsRefused()
    {
        WriteProject();
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "6:21", to: "6:26", apply: true, json: false, newName: "total");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("name-collision", error);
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
    public async Task EndPastTheLastLineSaysSo()
    {
        WriteProject();

        var (exitCode, _, error) = await RunAsync(from: "6:21", to: "40:1", apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("Line 40 is past the end of the file", error);
    }

    // Another project, not in the workspace, may compile a file that the project links from outside its directory.
    [Fact]
    public async Task EditOfALinkedFileOutsideTheWorkspaceIsRefused()
    {
        const string sharedSource = "static class Shared\n{\n    public static int Twice(int a) => a * 2;\n}\n";
        Directory.CreateDirectory(PathOf("App"));
        Directory.CreateDirectory(PathOf("Shared"));
        File.WriteAllText(PathOf("App/Sample.csproj"), ProjectFile.Replace("</Project>", "  <ItemGroup><Compile Include=\"../Shared/Shared.cs\" /></ItemGroup>\n</Project>", StringComparison.Ordinal));
        File.WriteAllText(PathOf("App/Program.cs"), "class Program\n{\n    static void Main() => System.Console.WriteLine(Shared.Twice(2));\n}\n");
        File.WriteAllText(PathOf("Shared/Shared.cs"), sharedSource);
        await RestoreAsync("App/Sample.csproj");

        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractMethodArguments(PathOf("App/Sample.csproj"), PathOf("Shared/Shared.cs"), "3:39", "3:44", "Product", Apply: true, Json: false);
        var exitCode = await ExtractMethodCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("file-outside-workspace", error.ToString());
        Assert.Equal(sharedSource, File.ReadAllText(PathOf("Shared/Shared.cs")));
    }

    [Fact]
    public async Task AllowedDelegateIdentityChangeIsReportedAsAWarning()
    {
        WriteProject(MethodGroupInGenericMethodSource);
        await RestoreAsync();

        var (exitCode, _, error) = await RunAsync(from: "8:9", to: "8:41", apply: true, json: false, newName: "MakeSecond", allowDelegateIdentityChanges: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("Warning (delegate-identity-changed): `Make<T>`", error);
        Assert.Contains("System.Func<T> second = MakeSecond<T>();", File.ReadAllText(PathOf("Program.cs")));
    }

    string PathOf(string name) => Path.Combine(this._directory, name);

    void WriteProject(string source = ProgramSource)
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Program.cs"), source);
    }

    async Task RestoreAsync(string project = "Sample.csproj")
    {
        var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
        var startInfo = new ProcessStartInfo(dotnet, ["restore", PathOf(project)])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var restore = Process.Start(startInfo)!;
        var output = await restore.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await restore.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(restore.ExitCode == 0, output);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string from, string to, bool apply, bool json, string newName = "Twice", CommitRequest commit = CommitRequest.None, bool allowDelegateIdentityChanges = false)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new ExtractMethodArguments(PathOf("Sample.csproj"), PathOf("Program.cs"), from, to, newName, apply, json, AllowDelegateIdentityChanges: allowDelegateIdentityChanges, Commit: commit);
        var exitCode = await ExtractMethodCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
