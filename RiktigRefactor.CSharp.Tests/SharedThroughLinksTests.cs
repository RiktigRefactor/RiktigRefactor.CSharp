using System.Diagnostics;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Two projects that compile one file on disk, each under a path of its own, and files whose path leads out of the workspace.</summary>
public class SharedThroughLinksTests : IDisposable
{
    const string LibraryProject = """<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup></Project>""";

    const string Shared = "namespace Common;\n\npublic static partial class Shared\n{\n    public static string Tag(int value) => value > 0 ? \"positive\" : \"other\";\n}\n";

    const string Caller = "namespace Common;\n\npublic static class Caller\n{\n    public static string Run() => Shared.Tag(1);\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    string Workspace => Path.Combine(this._directory, "workspace");

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ARenameChangesTheReferencesInEveryProjectThatCompilesTheFile(bool throughDirectory)
    {
        WriteTwoProjects(throughDirectory, Caller);

        var (exitCode, error) = await RenameAsync(throughDirectory ? "App/Linked/Shared.cs" : "App/Shared.cs");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("string Label(int value)", Read("Common/Shared.cs"), StringComparison.Ordinal);
        Assert.Contains("Shared.Label(1)", Read("App/Caller.cs"), StringComparison.Ordinal);
        Assert.Contains("Shared.Label(1)", Read("Lib/Caller.cs"), StringComparison.Ordinal);
        Assert.NotNull(new FileInfo(PathOf(throughDirectory ? "App/Linked" : "App/Shared.cs")).LinkTarget);
    }

    // `Label(1)` in the second project would bind to the new method.
    [Fact]
    public async Task AChangeThatIsWrongInTheOtherProjectIsRefused()
    {
        WriteTwoProjects(throughDirectory: false, Caller.Replace("Shared.Tag(1)", "Shared.Label(1)", StringComparison.Ordinal) + "\npublic static partial class Shared { public static string Label(long value) => \"long\"; }\n");

        var (exitCode, error) = await RenameAsync("App/Shared.cs");

        Assert.True(exitCode == RefactoringCommand.ExitRefused, error);
        Assert.Equal(Shared, Read("Common/Shared.cs"));
    }

    // Each project has a `Caller` of its own, and only the one of the first gets another name.
    [Fact]
    public async Task AChangeThatDiffersBetweenTheProjectsIsRefused()
    {
        WriteTwoProjects(throughDirectory: false, Caller);
        var shared = Shared + "\npublic static class Again { public static string Run() => Caller.Run(); }\n";
        Write("Common/Shared.cs", shared);

        var (exitCode, error) = await RenameAsync("App/Caller.cs");

        Assert.True(exitCode == RefactoringCommand.ExitRefused, error);
        Assert.Contains("differently in each", error, StringComparison.Ordinal);
        Assert.Equal(shared, Read("Common/Shared.cs"));
    }

    [Fact]
    public async Task AFileWithTwoNamesOnDiskIsRefused()
    {
        WriteTwoProjects(throughDirectory: false, Caller);
        File.Delete(PathOf("App/Shared.cs"));
        await HardLinkAsync("App/Shared.cs", "Common/Shared.cs");

        var (exitCode, error) = await RenameAsync("App/Shared.cs");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("several-file-names", error, StringComparison.Ordinal);
        Assert.Contains("hard links", error, StringComparison.Ordinal);
        Assert.Equal(Shared, Read("Common/Shared.cs"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NothingIsWrittenThroughALinkOutOfTheWorkspace(bool apply)
    {
        WriteTwoProjects(throughDirectory: false, Caller);
        var outside = Path.Combine(this._directory, "Outside.cs");
        File.Move(PathOf("Common/Shared.cs"), outside);
        File.CreateSymbolicLink(PathOf("Common/Shared.cs"), outside);

        var (exitCode, error) = await RenameAsync("App/Shared.cs", apply);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("Outside.cs", error, StringComparison.Ordinal);
        Assert.Equal(Shared, await File.ReadAllTextAsync(outside, TestContext.Current.CancellationToken));
        Assert.Equal(Caller, Read("App/Caller.cs"));
    }

    [Fact]
    public async Task AWorkspaceThatIsReachedThroughALinkIsFine()
    {
        WriteTwoProjects(throughDirectory: false, Caller);
        var link = Path.Combine(this._directory, "link");
        Directory.CreateSymbolicLink(link, Workspace);

        var (exitCode, error) = await RenameAsync("App/Shared.cs", workspace: link);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("Shared.Label(1)", Read("Lib/Caller.cs"), StringComparison.Ordinal);
    }

    string PathOf(string file) => Path.Combine(Workspace, file);

    string Read(string file) => File.ReadAllText(PathOf(file));

    void Write(string file, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PathOf(file))!);
        File.WriteAllText(PathOf(file), text);
    }

    /// <summary>`App` and `Lib` both have a link to `Common/Shared.cs`, or to its directory.</summary>
    void WriteTwoProjects(bool throughDirectory, string callerInLib)
    {
        Write("All.slnx", """<Solution><Project Path="App/App.csproj" /><Project Path="Lib/Lib.csproj" /></Solution>""");
        Write("Common/Shared.cs", Shared);
        foreach (var (project, caller) in new[] { ("App", Caller), ("Lib", callerInLib) })
        {
            Write($"{project}/{project}.csproj", LibraryProject);
            Write($"{project}/Caller.cs", caller);
            if (throughDirectory)
            {
                Directory.CreateSymbolicLink(PathOf($"{project}/Linked"), PathOf("Common"));
            }
            else
            {
                File.CreateSymbolicLink(PathOf($"{project}/Shared.cs"), Path.Combine("..", "Common", "Shared.cs"));
            }
        }
    }

    async Task HardLinkAsync(string newName, string existing)
    {
        string[] command = OperatingSystem.IsWindows()
            ? ["cmd", "/c", "mklink", "/H", PathOf(newName).Replace('/', '\\'), PathOf(existing).Replace('/', '\\')]
            : ["ln", PathOf(existing), PathOf(newName)];
        using var process = Process.Start(new ProcessStartInfo(command[0], command[1..]))!;
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, process.ExitCode);
    }

    async Task<(int ExitCode, string Error)> RenameAsync(string file, bool apply = true, string? workspace = null)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var directory = workspace ?? Workspace;
        var arguments = new RenameArguments(Path.Combine(directory, "All.slnx"), Path.Combine(directory, file), "5:26", "Label", apply, Json: false);
        var exitCode = await RenameCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        return (exitCode, error.ToString());
    }
}
