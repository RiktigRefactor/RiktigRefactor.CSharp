using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What `--workspace` is when it is left out.</summary>
public class DefaultWorkspaceTests : IDisposable
{
    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData("App.csproj", "App.csproj", "Program.cs", "App.csproj.user")]
    [InlineData("App.slnx", "App.slnx")]
    [InlineData("App.sln", "App.sln", "Core.csproj", "Tests.csproj", "App.sln.DotSettings")]
    public async Task IsTheOnlySolutionOrElseTheOnlyProject(string expected, params string[] files)
    {
        Create(files);

        Assert.Equal((Path.Combine(this._directory, expected), false), await FindInAsync("."));
    }

    [Theory]
    [InlineData("has no .sln, .slnx or .csproj", "Program.cs")]
    [InlineData("has the solution filter `Part.slnf`", "Part.slnf", "App.csproj")]
    [InlineData("has several workspaces: App.csproj, Tests.csproj.", "App.csproj", "Tests.csproj")]
    [InlineData("has several workspaces: App.sln, App.slnx.", "App.sln", "App.slnx", "App.csproj")]
    public async Task IsAMistakeWhenThereIsNotExactlyOne(string message, params string[] files)
    {
        Create(files);

        Assert.Contains(message, (await Assert.ThrowsAsync<ArgumentException>(() => FindInAsync("."))).Message);
    }

    // `Tests` uses `Lib`, and would not be loaded with the project alone.
    [Theory]
    [InlineData("All.slnx", "All.slnx", "Lib/Lib.csproj", "Tests/Tests.csproj")]
    [InlineData("Lib/Lib.csproj", "Other.slnx", "Tests/Tests.csproj")]
    public async Task IsTheSolutionAboveThatHasTheProject(string expected, string solution, params string[] projects)
    {
        Create(".git", "Lib/Lib.csproj", "Part.slnf");
        WriteSolution(solution, projects);

        Assert.Equal((Path.GetFullPath(expected, this._directory), expected == solution), await FindInAsync("Lib"));
    }

    [Fact]
    public async Task IsAMistakeWhenSeveralSolutionsAboveHaveTheProject()
    {
        Create(".git", "src/Lib/Lib.csproj");
        WriteSolution("All.slnx", "src/Lib/Lib.csproj");
        WriteSolution("src/Libraries.slnx", "Lib/Lib.csproj");

        var message = (await Assert.ThrowsAsync<ArgumentException>(() => FindInAsync("src/Lib"))).Message;

        Assert.Contains("All.slnx", message);
        Assert.Contains("Libraries.slnx", message);
    }

    [Fact]
    public async Task StopsAtTheRootOfTheRepository()
    {
        Create("Lib/.git", "Lib/Lib.csproj");
        WriteSolution("All.slnx", "Lib/Lib.csproj");

        Assert.EndsWith("Lib.csproj", (await FindInAsync("Lib")).Path);
    }

    [Fact]
    public async Task IsUsedByTheTool()
    {
        using var project = new SampleProject();

        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolInAsync(Path.GetDirectoryName(project.Workspace), "rename", "--file", "Program.cs", "--at", "5:13", "--new-name", "total");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("+        var total = 0;", output);
    }

    Task<(string Path, bool IsElsewhere)> FindInAsync(string directory)
        => DefaultWorkspace.FindAsync(Path.GetFullPath(directory, this._directory), TestContext.Current.CancellationToken);

    void WriteSolution(string name, params string[] projects)
        => File.WriteAllText(Path.Combine(this._directory, name), $"<Solution>{string.Concat(projects.Select(project => $"<Project Path=\"{project}\" />"))}</Solution>");

    void Create(params string[] files)
    {
        foreach (var file in files)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(this._directory, file))!);
            File.WriteAllText(Path.Combine(this._directory, file), string.Empty);
        }
    }
}
