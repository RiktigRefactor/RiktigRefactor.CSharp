using RiktigRefactor.CSharp.MoveStaticMember;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Which build files of packages leave no doubt that the build compiles a new file.</summary>
public class NewFileBuildInclusionTests : IDisposable
{
    const string RunnerImport = "<Import Condition=\" '$(_Tester_PropsFile)' != '' \" Project=\"$(_Tester_PropsFile)\" />";
    const string RemovesOldProgram = "<Target Name=\"Generate\"><ItemGroup><OldProgram Include=\"@(Compile)\" Condition=\"'%(FileName)' == 'Tester.Program'\" /><Compile Remove=\"@(OldProgram)\" /></ItemGroup></Target>";

    const string ImportsOwnFile = "<PropertyGroup><AfterMicrosoftNetSdkProps>$(AfterMicrosoftNetSdkProps);$(MSBuildThisFileDirectory)tester.core.after.props</AfterMicrosoftNetSdkProps></PropertyGroup>";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData(RunnerImport)]
    [InlineData(RemovesOldProgram)]
    [InlineData(ImportsOwnFile)]
    public void ThePackageLeavesTheNewFileAlone(string packageContent)
        => Assert.Null(FindProblem(packageContent));

    [Theory]
    [InlineData("<Import Project=\"$(_Tester_PropsFile)\" />", "")]
    [InlineData("<Import Condition=\"'$(Other)' != ''\" Project=\"$(Other)\" />", "")]
    [InlineData(RunnerImport, "<PropertyGroup><_Tester_PropsFile>Runner.props</_Tester_PropsFile></PropertyGroup>")]
    [InlineData(RunnerImport, "<Target Name=\"Set\"><CreateProperty Value=\"Runner.props\"><Output TaskParameter=\"Value\" PropertyName=\"_tester_PropsFile\" /></CreateProperty></Target>")]
    [InlineData(RunnerImport + "<PropertyGroup><_Tester_PropsFile>Runner.props</_Tester_PropsFile></PropertyGroup>", "")]
    [InlineData("<ItemGroup><Compile Remove=\"@(OldProgram)\" /></ItemGroup>", "")]
    [InlineData("<ItemGroup><OldProgram Include=\"@(Compile)\" /><Compile Remove=\"@(OldProgram)\" /></ItemGroup>", "")]
    [InlineData("<ItemGroup><OldProgram Include=\"@(Compile)\" Condition=\"'%(FileName)' == 'numbers'\" /><Compile Remove=\"@(OldProgram)\" /></ItemGroup>", "")]
    [InlineData("<ItemGroup><OldProgram Include=\"@(Compile)\" Condition=\"'%(FileName)' != 'Tester.Program'\" /><Compile Remove=\"@(OldProgram)\" /></ItemGroup>", "")]
    [InlineData(RemovesOldProgram, "<ItemGroup><OldProgram Include=\"Numbers.cs\" /></ItemGroup>")]
    [InlineData("<ItemGroup><compile Remove=\"Numbers.cs\" /></ItemGroup>", "")]
    [InlineData("<PropertyGroup><PublishProfile>Folder</PublishProfile></PropertyGroup>", "")]
    [InlineData("<PropertyGroup><AfterMicrosoftNetSdkProps>$(MSBuildProjectDirectory)/more.props</AfterMicrosoftNetSdkProps></PropertyGroup>", "")]
    public void ThePackageMayChangeWhatIsCompiled(string packageContent, string projectContent)
        => Assert.Equal("new-file-not-in-build", FindProblem(packageContent, projectContent)?.Code);

    [Theory]
    [InlineData("<ItemGroup><compile Remove=\"Numbers.cs\" /></ItemGroup>")]
    [InlineData("<PropertyGroup><AfterMicrosoftNETSdkTargets>more.targets</AfterMicrosoftNETSdkTargets></PropertyGroup>")]
    [InlineData("<PropertyGroup><customAfterMicrosoftCommonTargets>more.targets</customAfterMicrosoftCommonTargets></PropertyGroup>")]
    [InlineData("<PropertyGroup><MSBuildUserExtensionsPath>extensions</MSBuildUserExtensionsPath></PropertyGroup>")]
    [InlineData("<PropertyGroup><RoslynTargetsPath>compiler</RoslynTargetsPath></PropertyGroup>")]
    public void TheProjectMayChangeWhatIsCompiled(string projectContent)
        => Assert.Equal("new-file-not-in-build", FindProblem(string.Empty, projectContent)?.Code);

    [Theory]
    [InlineData("Folder", false)]
    [InlineData("DefaultContainer", true)]
    public void ThePublishProfileMayChangeWhatIsCompiledWhenItIsInTheProject(string profile, bool compilesNewFile)
    {
        var profiles = Directory.CreateDirectory(Path.Combine(this._directory, "App", "Properties", "PublishProfiles"));
        File.WriteAllText(Path.Combine(profiles.FullName, "Folder.pubxml"), "<Project><ItemGroup><Compile Remove=\"Numbers.cs\" /></ItemGroup></Project>");

        Assert.Equal(compilesNewFile, FindProblem(string.Empty, $"<PropertyGroup><PublishProfile>{profile}</PublishProfile></PropertyGroup>") is null);
    }

    [Fact]
    public void AnOrdinaryProjectCompilesTheNewFile()
        => Assert.Null(FindProblem(string.Empty, "<PropertyGroup><Optimize>true</Optimize></PropertyGroup><ItemGroup><None Remove=\"notes.txt\" /></ItemGroup>"));

    Protocol.RefusalReason? FindProblem(string packageContent, string projectContent = "")
    {
        string PathOf(string name) => Path.Combine(this._directory, name);
        Directory.CreateDirectory(PathOf("App/obj"));
        Directory.CreateDirectory(PathOf("packages/tester.core/1.0.0/build"));
        File.WriteAllText(PathOf("App/App.csproj"), $"<Project Sdk=\"Microsoft.NET.Sdk\">{projectContent}</Project>");
        File.WriteAllText(PathOf("packages/tester.core/1.0.0/build/tester.core.props"), $"<Project>{packageContent}</Project>");
        File.WriteAllText(
            PathOf("App/obj/App.csproj.nuget.g.props"),
            $"<Project><PropertyGroup><NuGetPackageRoot>{PathOf("packages")}</NuGetPackageRoot></PropertyGroup><ImportGroup><Import Project=\"$(NuGetPackageRoot)tester.core\\1.0.0\\build\\tester.core.props\" /></ImportGroup></Project>");
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = "class A;" });
        var project = solution.WithProjectFilePath(solution.ProjectIds[0], PathOf("App/App.csproj")).Projects.Single();
        return NewFileBuildInclusion.FindProblem(project, PathOf("App/Numbers.cs"));
    }
}
