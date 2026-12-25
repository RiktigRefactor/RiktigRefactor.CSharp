using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Loads small projects on disk.</summary>
public class WorkspaceLoaderTests : IDisposable
{
    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task LoadingLeavesNoBuildDirectories()
    {
        var solution = await LoadAsync(string.Empty);

        Assert.Equal(["App.csproj", "Program.cs"], Directory.EnumerateFileSystemEntries(this._directory).Select(path => Path.GetFileName(path)).Order(StringComparer.Ordinal));
        var compilation = await solution.Projects.Single().GetCompilationAsync(TestContext.Current.CancellationToken);
        Assert.Contains(compilation!.Assembly.GetAttributes(), attribute => attribute.AttributeClass?.Name == "AssemblyCompanyAttribute");
    }

    [Fact]
    public async Task ABuildDirectoryThatWasThereStaysAsItWas()
    {
        Directory.CreateDirectory(PathOf("bin"));
        await File.WriteAllTextAsync(PathOf("bin/notes.txt"), "mine", TestContext.Current.CancellationToken);
        await Task.Delay(TimeSpan.FromSeconds(0.1), TestContext.Current.CancellationToken);

        await LoadAsync(string.Empty);

        Assert.Equal([PathOf("bin/notes.txt")], Directory.EnumerateFileSystemEntries(PathOf("bin")).Select(path => path.Replace('\\', '/')));
        Assert.False(Directory.Exists(PathOf("obj")));
    }

    // Source Link warns like this in a repository whose remote is a local path.
    [Fact]
    public async Task AWarningOfTheBuildIsNoReasonNotToLoad()
    {
        var solution = await LoadAsync("""<Target Name="Warn" BeforeTargets="CoreCompile"><Warning Text="The remote is not known: 'x'." /><Warning Code="ABC123" Text="Nor is this." /></Target>""");

        Assert.Single(solution.Projects);
    }

    [Theory]
    [InlineData("")]
    [InlineData("""<Warning Text="Something else." />""")]
    public async Task AnErrorOfTheBuildIsAReason(string warning)
    {
        var exception = await Assert.ThrowsAsync<WorkspaceLoadException>(() => LoadAsync($"""<Target Name="Fail" BeforeTargets="CoreCompile">{warning}<Error Text="No generator." /></Target>"""));

        Assert.Contains("No generator.", exception.Message, StringComparison.Ordinal);
        Assert.False(Directory.Exists(PathOf("obj")));
    }

    [Fact]
    public async Task ASourceFileThatTheBuildHasYetToWriteIsAReason()
    {
        var exception = await Assert.ThrowsAsync<WorkspaceLoadException>(() => LoadAsync("""<ItemGroup><Compile Include="Generated.cs" /></ItemGroup>"""));

        Assert.Contains("Generated.cs", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnSdkThatIsNotInstalledIsAReason()
    {
        await File.WriteAllTextAsync(PathOf("global.json"), """{ "sdk": { "version": "1.0.42", "rollForward": "disable" } }""", TestContext.Current.CancellationToken);

        var exception = await Assert.ThrowsAsync<WorkspaceLoadException>(() => LoadAsync(string.Empty));

        Assert.StartsWith("The .NET SDK to load `", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Requested SDK version: 1.0.42", exception.Message, StringComparison.Ordinal);
        Assert.Contains("global.json", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("   at ", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("""<ItemGroup><Analyzer Include="NotBuilt.dll" /></ItemGroup>""", true)]
    public async Task AGeneratorThatIsNotBuiltIsFoundAmongThoseOfTheSdk(string projectContent, bool isMissing)
    {
        var solution = await LoadAsync(projectContent);

        Assert.NotEmpty(solution.Projects.Single().AnalyzerReferences);
        var problem = await MissingGeneratedCode.FindProblemAsync(solution.Projects, TestContext.Current.CancellationToken);
        Assert.Equal(isMissing, problem?.Message.Contains("NotBuilt.dll", StringComparison.Ordinal) ?? false);
        Assert.Equal(isMissing, problem is not null);
    }

    string PathOf(string name) => this._directory.Replace('\\', '/') + "/" + name;

    async Task<Solution> LoadAsync(string projectContent)
    {
        await File.WriteAllTextAsync(PathOf("App.csproj"), $"""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net11.0</TargetFramework></PropertyGroup>{projectContent}</Project>""", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(PathOf("Program.cs"), "class Program { static void Main() { } }", TestContext.Current.CancellationToken);
        return await WorkspaceLoader.LoadAsync(Path.GetFullPath(PathOf("App.csproj")), TestContext.Current.CancellationToken);
    }
}
