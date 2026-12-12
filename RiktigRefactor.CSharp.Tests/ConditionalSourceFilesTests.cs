using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Only the files of one configuration are loaded, so a project that compiles others in another configuration can't be checked.</summary>
public class ConditionalSourceFilesTests : IDisposable
{
    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(OS)' == 'Windows_NT'"><Compile Include="../Windows.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$([MSBuild]::IsOSPlatform('Windows'))"><Compile Include="../Windows.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><Compile Include="../$(Configuration)/Settings.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><Extra Condition="'$(Configuration)' == 'Debug'">true</Extra></PropertyGroup><ItemGroup Condition="'$(Extra)' == 'true'"><Compile Include="../Extra.cs" /></ItemGroup>""")]
    [InlineData("""<Choose><When Condition="'$(Configuration)' == 'Debug'" /><Otherwise><ItemGroup><Compile Include="../Release.cs" /></ItemGroup></Otherwise></Choose>""")]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Optimize)' != 'true'" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(DebugSymbols)' == 'true'"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$(DefineConstants.Contains('DEBUG'))"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" /></ItemGroup><Target Name="Add" BeforeTargets="CoreCompile" Condition="'$(Optimize)' == 'true'"><ItemGroup><Compile Include="Debug.cs" /></ItemGroup></Target>""")]
    [InlineData("""<ItemGroup><Extra Include="Debug.cs" Condition="'$(Optimize)' == 'true'" /><Compile Include="@(Extra)" /></ItemGroup>""")]
    [InlineData("""<Target Name="Add"><CreateItem Include="$(Configuration).cs"><Output TaskParameter="Include" ItemName="Compile" /></CreateItem></Target>""")]
    [InlineData("""<ItemGroup Condition="'$([System.Environment]::GetEnvironmentVariable(CI))' == ''"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<Target Name="Add" BeforeTargets="BeforeBuild"><ItemGroup><Compile Include="Extra.txt" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Add" BeforeTargets="BeforeBuild"><ItemGroup><Compile Remove="Program.cs" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Define" BeforeTargets="BeforeBuild"><PropertyGroup><DefineConstants>$(DefineConstants);FOO</DefineConstants></PropertyGroup></Target>""")]
    [InlineData("""<PropertyGroup><CompilerResponseFile>extra.rsp</CompilerResponseFile></PropertyGroup>""")]
    [InlineData("""<Import Project="$(BuildDirectory)common.targets" />""")]
    public void Refuses(string content)
        => Assert.Equal("conditional-source-file", FindProblemInProject(content)?.Code);

    [Theory]
    [InlineData("")]
    [InlineData("""<ItemGroup><Compile Include="../Shared.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(TargetFramework)' == 'net8.0'"><Compile Include="../Old.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup Condition="'$(Configuration)' == 'Release'"><Optimize>true</Optimize></PropertyGroup>""")]
    [InlineData("""<PropertyGroup><Shared>../Shared</Shared></PropertyGroup><ItemGroup><Compile Include="$(Shared)/*.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)', 'net8.0'))"><Compile Remove="Old.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><DefaultItemExcludes>$(DefaultItemExcludes);samples/**</DefaultItemExcludes></PropertyGroup>""")]
    [InlineData("""<Target Name="Add"><ItemGroup><Compile Include="$(IntermediateOutputPath)Program.cs" /></ItemGroup></Target>""")]
    [InlineData("""<Import Project="$([MSBuild]::GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../'))" />""")]
    [InlineData("""<Import Project="missing.props" Condition="Exists('missing.props')" />""")]
    public void Accepts(string content)
        => Assert.Null(FindProblemInProject(content));

    [Fact]
    public void RefusesWhenABuildFileAboveTheProjectHasTheCondition()
    {
        File.WriteAllText(Path.Combine(this._directory, "Directory.Build.props"), """<Project><Import Project="Files.props" /></Project>""");
        File.WriteAllText(Path.Combine(this._directory, "Files.props"), """<Project><ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject(string.Empty)?.Code);
    }

    [Theory]
    [InlineData("Files.props")]
    [InlineData("*.props")]
    public void RefusesWhenAFileIsImportedInOneConfiguration(string imported)
    {
        Directory.CreateDirectory(Path.Combine(this._directory, "App"));
        File.WriteAllText(Path.Combine(this._directory, "App", "Files.props"), """<Project><ItemGroup><Compile Remove="Debug.cs" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject($"""<Import Project="{imported}" Condition="'$(Optimize)' == 'true'" />""")?.Code);
    }

    [Fact]
    public async Task EveryProvenRefactoringRefuses()
    {
        const string code = "class Program { static int Two() => 1 + int.Parse(\"1\"); static void Main() => Two(); } class Target { }";
        var solution = CreateSolution("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""", code);
        var document = solution.Projects.Single().DocumentIds.Single();
        var method = code.IndexOf("Two", StringComparison.Ordinal);
        var selection = new TextSpan(code.IndexOf("int.Parse", StringComparison.Ordinal), "int.Parse(\"1\")".Length);

        RefactoringResult[] results =
        [
            await RenameRefactoring.RenameAsync(solution, document, method, "Second", TestContext.Current.CancellationToken),
            await ExtractIifeRefactoring.ExtractAsync(solution, document, selection, cancellationToken: TestContext.Current.CancellationToken),
            await ExtractMethodRefactoring.ExtractAsync(solution, document, selection, "Parsed", cancellationToken: TestContext.Current.CancellationToken),
            await MoveStaticMemberRefactoring.MoveAsync(solution, document, method, "Target", cancellationToken: TestContext.Current.CancellationToken),
        ];

        Assert.All(results, result => Assert.Equal("conditional-source-file", Assert.Single(result.Reasons).Code));
    }

    RefusalReason? FindProblemInProject(string content) => ConditionalSourceFiles.FindProblem(CreateSolution(content, "class Program;"));

    Solution CreateSolution(string projectContent, string code)
    {
        var projectPath = Path.Combine(Directory.CreateDirectory(Path.Combine(this._directory, "App")).FullName, "App.csproj");
        File.WriteAllText(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""");
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = code });
        return solution.WithProjectFilePath(solution.ProjectIds[0], projectPath);
    }
}
