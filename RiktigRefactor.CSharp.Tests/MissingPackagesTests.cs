using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Whether the packages of a project are restored, which decides whether its code means what it does in the build, even when it compiles.</summary>
public class MissingPackagesTests : IDisposable
{
    const string Reference = """<ItemGroup><PackageReference Include="Humanizer.Core" Version="2.14.1" /></ItemGroup>""";

    const string CentralVersions = "<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void WithoutPackagesThereIsNothingToRestore() => Assert.Null(FindProblem("<ItemGroup />"));

    [Fact]
    public void APackageThatWasNeverRestoredIsMissing()
    {
        var problem = FindProblem(Reference);

        Assert.Equal(RefusalCodes.InputHasErrors, problem?.Code);
        Assert.Contains("dotnet restore", problem?.Suggestion, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCaseOfTheItemTypeDoesNotMatter()
        => Assert.Equal(RefusalCodes.InputHasErrors, FindProblem("""<ItemGroup><packageReference Include="Humanizer.Core" Version="2.14.1" /></ItemGroup>""")?.Code);

    [Fact]
    public void ARestoredPackageIsNotMissing()
    {
        WriteAssets("obj", "humanizer.core");

        Assert.Null(FindProblem(Reference));
    }

    [Fact]
    public void APackageThatWasAddedSinceTheLastRestoreIsMissing()
    {
        WriteAssets("obj", "Other");

        Assert.Contains("`Humanizer.Core`", FindProblem(Reference)?.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""<ItemGroup Condition="'$(UseIt)' == 'true'"><PackageReference Include="Humanizer.Core" Version="2.14.1" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><PackageReference Include="$(Library)" Version="2.14.1" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><PackageReference Include="Humanizer.Core" Version="2.14.1" /><PackageReference Remove="Humanizer.Core" /></ItemGroup>""")]
    public void APackageThatTheProjectMayNotUseIsNotMissingAfterARestore(string content)
    {
        WriteAssets("obj", "Other");

        Assert.Null(FindProblem(content));
    }

    // NuGet adds it to the packages of every project with central package versions.
    [Fact]
    public void AGlobalPackageThatIsNotRestoredIsMissing()
    {
        WriteCentralPackageVersions(CentralVersions);

        Assert.Equal(RefusalCodes.InputHasErrors, FindProblem(string.Empty)?.Code);

        WriteAssets("obj", "Other");

        Assert.Contains("`Humanizer.Core`", FindProblem(string.Empty)?.Message, StringComparison.Ordinal);

        WriteAssets("obj", "Humanizer.Core");

        Assert.Null(FindProblem(string.Empty));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>", "")]
    [InlineData(CentralVersions, "<PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup>")]
    [InlineData(CentralVersions + "<RestoreEnableGlobalPackageReference>false</RestoreEnableGlobalPackageReference>", "")]
    [InlineData("""<ManagePackageVersionsCentrally Condition="'$(UseIt)' == 'true'">true</ManagePackageVersionsCentrally>""", "")]
    [InlineData(CentralVersions, """<ItemGroup><GlobalPackageReference Remove="Humanizer.Core" /></ItemGroup>""")]
    public void AGlobalPackageThatTheProjectMayNotUseIsNotMissingAfterARestore(string properties, string projectContent)
    {
        WriteCentralPackageVersions(properties);
        WriteAssets("obj", "Other");

        Assert.Null(FindProblem(projectContent));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>")]
    public void AGlobalPackageThatNuGetIgnoresNeedNotBeRestored(string properties)
    {
        WriteCentralPackageVersions(properties);

        Assert.Null(FindProblem(string.Empty));
    }

    // A `PackageReference` is removed before NuGet adds the global one.
    [Fact]
    public void RemovingTheOrdinaryReferenceKeepsTheGlobalOne()
    {
        WriteCentralPackageVersions(CentralVersions);
        WriteAssets("obj", "Other");

        Assert.Contains("`Humanizer.Core`", FindProblem("""<ItemGroup><PackageReference Remove="Humanizer.Core" /></ItemGroup>""")?.Message, StringComparison.Ordinal);
    }

    // The restore wrote the file where the property says, which this test does not work out.
    [Fact]
    public void WhereAPropertyMovesTheFileOnlyTheCompilerTells()
        => Assert.Null(FindProblem($"<PropertyGroup><ArtifactsPath>../out</ArtifactsPath></PropertyGroup>{Reference}"));

    [Fact]
    public void AFileInAnotherPlaceIsFoundThroughTheGeneratedSources()
    {
        WriteAssets(Path.Combine("artifacts", "obj", "App"), "Other");

        var problem = FindProblem($"<PropertyGroup><UseArtifactsOutput>true</UseArtifactsOutput></PropertyGroup>{Reference}", Path.Combine("artifacts", "obj", "App", "debug", "App.AssemblyInfo.cs"));

        Assert.Contains("`Humanizer.Core`", problem?.Message, StringComparison.Ordinal);
    }

    RefusalReason? FindProblem(string projectContent, string sourceFile = "Program.cs")
    {
        var project = Path.Combine(this._directory, "App.csproj");
        File.WriteAllText(project, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""");
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [Path.Combine(this._directory, sourceFile)] = "class Program;" });
        return MissingPackages.FindProblem(solution.WithProjectFilePath(solution.ProjectIds[0], project).Projects);
    }

    void WriteCentralPackageVersions(string properties)
        => File.WriteAllText(
            Path.Combine(this._directory, "Directory.Packages.props"),
            $"""<Project><PropertyGroup>{properties}</PropertyGroup><ItemGroup><GlobalPackageReference Include="Humanizer.Core" Version="2.14.1" /></ItemGroup></Project>""");

    void WriteAssets(string directory, string package)
    {
        Directory.CreateDirectory(Path.Combine(this._directory, directory));
        var assets = "{ \"project\": { \"frameworks\": { \"net11.0\": { \"dependencies\": { \"PACKAGE\": { \"target\": \"Package\" } } } } } }";
        File.WriteAllText(Path.Combine(this._directory, directory, "project.assets.json"), assets.Replace("PACKAGE", package, StringComparison.Ordinal));
    }
}
