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
    public void IsTheOnlySolutionOrElseTheOnlyProject(string expected, params string[] files)
    {
        Create(files);

        Assert.Equal(Path.Combine(this._directory, expected), DefaultWorkspace.FindIn(this._directory));
    }

    [Theory]
    [InlineData("has no .sln, .slnx or .csproj", "Program.cs", "App.slnf")]
    [InlineData("has several workspaces: App.csproj, Tests.csproj.", "App.csproj", "Tests.csproj")]
    [InlineData("has several workspaces: App.sln, App.slnx.", "App.sln", "App.slnx", "App.csproj")]
    public void IsAMistakeWhenThereIsNotExactlyOne(string message, params string[] files)
    {
        Create(files);

        Assert.Contains(message, Assert.Throws<ArgumentException>(() => DefaultWorkspace.FindIn(this._directory)).Message);
    }

    [Fact]
    public async Task IsUsedByTheTool()
    {
        using var project = new SampleProject();

        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolInAsync(Path.GetDirectoryName(project.Workspace), "rename", "--file", "Program.cs", "--at", "5:13", "--new-name", "total");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("+        var total = 0;", output);
    }

    void Create(string[] files)
    {
        foreach (var file in files)
        {
            File.WriteAllText(Path.Combine(this._directory, file), string.Empty);
        }
    }
}
