using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Files that no proven refactoring may edit.</summary>
public class EditedFilesTests
{
    const string Code = "class Program { static int Two() => 1 + int.Parse(\"1\"); static void Main() => Two(); } class Target { }";

    // The next build would write the file again, without the change.
    [Fact]
    public async Task EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["/app/obj/Debug/Program.cs"] = Code });
        solution = solution.WithProjectFilePath(solution.ProjectIds[0], "/app/App.csproj");

        var results = await RefactorAsync(solution);

        Assert.All(results, result => Assert.Equal("generated-code", Assert.Single(result.Reasons).Code));
    }

    [Theory]
    [InlineData("""<Target Name="Generate" BeforeTargets="CoreCompile"><WriteLinesToFile File="Program.cs" Lines="class Program;" Overwrite="true" /></Target>""")]
    [InlineData("""<Target Name="Generate" BeforeTargets="CoreCompile"><Copy SourceFiles="Program.txt" DestinationFiles="Code/Program.cs" /></Target>""")]
    [InlineData("""<PropertyGroup><GeneratedFile>Program.cs</GeneratedFile></PropertyGroup>""")]
    [InlineData("""<ItemGroup><None Update="Program.tt"><LastGenOutput>Program.cs</LastGenOutput></None></ItemGroup>""")]
    [InlineData("""<ItemGroup><None Update="Program.tt" LastGenOutput="Program.cs" /></ItemGroup>""")]
    public async Task EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite(string projectContent)
    {
        var results = await RefactorInProjectAsync(projectContent);

        Assert.All(results, result => Assert.Equal("generated-code", Assert.Single(result.Reasons).Code));
    }

    [Theory]
    [InlineData("""<ItemGroup><Compile Update="Program.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><compile Update="Program.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><Compile Include="../Shared/Program.cs" Link="Program.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><None Update="Program.txt" DependentUpon="Program.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><Template>Old.Program.cs</Template></PropertyGroup>""")]
    public async Task EditsAFileThatTheBuildOnlyReads(string projectContent)
    {
        var results = await RefactorInProjectAsync(projectContent);

        Assert.All(results, result => Assert.Empty(result.Reasons));
    }

    // The build names the resource `Program.resources` after the first class in the file.
    [Fact]
    public async Task RenameRefusesWhenAResourceFileIsNamedAfterAClass()
    {
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "Program.resx"), "<root />", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [Path.Combine(directory.FullName, "Program.cs")] = Code });
            var document = solution.Projects.Single().DocumentIds[0];

            var rename = await RenameRefactoring.RenameAsync(solution, document, Code.IndexOf("Target", StringComparison.Ordinal), "Goal", cancellationToken: TestContext.Current.CancellationToken);
            var renameOfMember = await RenameRefactoring.RenameAsync(solution, document, Code.IndexOf("Two", StringComparison.Ordinal), "Second", cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal("string-names-symbol", Assert.Single(rename.Reasons).Code);
            Assert.Empty(renameOfMember.Reasons);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    // The build names the resources `App.Target.resources` and `App.Data.txt`, and code can find them by the type `App.Target` and its namespace.
    [Theory]
    [InlineData("Target.resx", "Target", true)]
    [InlineData("Data.txt", "App", true)]
    [InlineData("Other.resx", "Target", false)]
    public async Task RenameRefusesWhenAnEmbeddedResourceIsNamedLikeTheTypeOrNamespace(string resource, string renamed, bool refused)
    {
        const string code = "namespace App { class Target { static void Main() { } } }";
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            var projectPath = Path.Combine(directory.FullName, "App.csproj");
            await File.WriteAllTextAsync(projectPath, """<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><EmbeddedResource Include="Data.txt" /></ItemGroup></Project>""", TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, resource), "<root />", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [Path.Combine(directory.FullName, "Program.cs")] = code });
            solution = solution.WithProjectFilePath(solution.ProjectIds[0], projectPath).WithProjectDefaultNamespace(solution.ProjectIds[0], "App");

            var result = await RenameRefactoring.RenameAsync(solution, solution.Projects.Single().DocumentIds[0], code.IndexOf(renamed, StringComparison.Ordinal), "Renamed", cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal(refused, result.Reasons.Any(reason => reason.Code == "string-names-symbol"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    // The build names the resource as the project says, and code can find it by the type `App.Target`.
    [Theory]
    [InlineData("""<EmbeddedResource Include="Data.txt"><LogicalName>App.Target.Data</LogicalName></EmbeddedResource>""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" LogicalName="App.Target.Data" />""", true)]
    [InlineData("""<embeddedResource Include="Data.txt" logicalName="App.Target.Data" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" LogicalName="App.Other.Data" />""", false)]
    public Task RenameRefusesWhenAResourceHasALogicalNameLikeTheType(string item, bool refused) => AssertRenameOfTargetAsync(item, refused);

    // The build names the resource after its `Link`, and the SDK gives one to every file outside the project's directory.
    [Theory]
    [InlineData("""<EmbeddedResource Include="Data.txt" Link="Target\Data.txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt"><Link>Target/Data.txt</Link></EmbeddedResource>""", true)]
    [InlineData("""<embeddedResource Include="Data.txt" link="Target.txt" />""", true)]
    [InlineData("""<EmbeddedResource Update="Data.resx" Link="Target/Data.resx" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" TargetPath="Target/Data.txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" Link="$(Place)/Data.txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" Link="Tar$(Place).txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="../Shared/Data.txt" LinkBase="Target" />""", true)]
    [InlineData("""<EmbeddedResource Include="../Shared/Target.txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="..\Shared\**\*.json" />""", true)]
    [InlineData("""<EmbeddedResource Include="../Shared/**/*.json" Link="Target/%(Filename)%(Extension)" />""", true)]
    [InlineData("""<EmbeddedResource Include="$(Shared)Target.txt" />""", true)]
    [InlineData("""<EmbeddedResource Include="Data.txt" Link="Other/Data.txt" />""", false)]
    [InlineData("""<EmbeddedResource Include="Data.txt" Link="Other/$(Place).txt" />""", false)]
    [InlineData("""<EmbeddedResource Include="Data.txt" LinkBase="Target" />""", false)]
    [InlineData("""<EmbeddedResource Include="../Shared/Data.txt" />""", false)]
    [InlineData("""<EmbeddedResource Include="../Shared/**/*.json" Link="Other/%(RecursiveDir)%(Filename)%(Extension)" />""", false)]
    [InlineData("""<EmbeddedResource Include="$(Shared)Data.txt" />""", false)]
    [InlineData("""<None Include="Data.txt" Link="Target/Data.txt" />""", false)]
    public Task RenameRefusesWhenAResourceHasALinkLikeTheType(string item, bool refused) => AssertRenameOfTargetAsync(item, refused);

    // The build names the resource `Data.resources` after the first class in the file.
    [Theory]
    [InlineData("""<EmbeddedResource Update="Data.resx"><DependentUpon>Program.cs</DependentUpon></EmbeddedResource>""", true)]
    [InlineData("""<EmbeddedResource Update="Data.resx" DependentUpon="Program.cs" />""", true)]
    [InlineData("""<embeddedResource Update="Data.resx" dependentUpon="Program.cs" />""", true)]
    [InlineData("""<EmbeddedResource Update="Data.resx" DependentUpon="Other.cs" />""", false)]
    public Task RenameRefusesWhenAResourceDependsOnTheFile(string item, bool refused) => AssertRenameOfTargetAsync(item, refused);

    // The build names the resource `App.Texts.Data.json`, and code can find it by a type in the namespace `App.Texts`.
    [Theory]
    [InlineData("""Texts/*.json""", true)]
    [InlineData("""**/*.json""", true)]
    [InlineData("""$(TextsDirectory)/Data.json""", true)]
    [InlineData("""Texts/*.png""", false)]
    public async Task RenameRefusesWhenAPatternEmbedsAResourceNamedLikeTheNamespace(string pattern, bool refused)
    {
        const string code = "namespace App.Texts { class Target { static void Main() { } } }";
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            var projectPath = Path.Combine(directory.FullName, "App.csproj");
            await File.WriteAllTextAsync(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><EmbeddedResource Include="{pattern}" /></ItemGroup></Project>""", TestContext.Current.CancellationToken);
            directory.CreateSubdirectory("Texts");
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "Texts", "Data.json"), "{}", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [Path.Combine(directory.FullName, "Program.cs")] = code });
            solution = solution.WithProjectFilePath(solution.ProjectIds[0], projectPath).WithProjectDefaultNamespace(solution.ProjectIds[0], "App");

            var result = await RenameRefactoring.RenameAsync(solution, solution.Projects.Single().DocumentIds[0], code.IndexOf("Texts", StringComparison.Ordinal), "Renamed", cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal(refused, result.Reasons.Any(reason => reason.Code == "string-names-symbol"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    static async Task AssertRenameOfTargetAsync(string item, bool refused)
    {
        const string code = "namespace App { class Target { static void Main() { } } }";
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            directory.CreateSubdirectory("Shared/Target");
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "Shared", "Target", "Data.json"), "{}", TestContext.Current.CancellationToken);
            var projectPath = Path.Combine(directory.CreateSubdirectory("App").FullName, "App.csproj");
            await File.WriteAllTextAsync(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk"><ItemGroup>{item}</ItemGroup></Project>""", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [Path.Combine(directory.FullName, "App", "Program.cs")] = code });
            solution = solution.WithProjectFilePath(solution.ProjectIds[0], projectPath).WithProjectDefaultNamespace(solution.ProjectIds[0], "App");

            var result = await RenameRefactoring.RenameAsync(solution, solution.Projects.Single().DocumentIds[0], code.IndexOf("Target", StringComparison.Ordinal), "Renamed", cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal(refused, result.Reasons.Any(reason => reason.Code == "string-names-symbol"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    // The interceptor names a call by line and column, which every one of these edits can shift.
    [Fact]
    public async Task EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor()
    {
        var results = await RefactorAsync(WithInterceptor("static class Zero { [System.Runtime.CompilerServices.InterceptsLocation(\"Program.cs\", 1, 79)] public static int Two() => 0; }"));

        Assert.All(results, result => Assert.Equal("unsupported-construct", Assert.Single(result.Reasons).Code));
    }

    // The alias hides the attribute's name where it is applied.
    [Fact]
    public async Task EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias()
    {
        var results = await RefactorAsync(WithInterceptor("using At = System.Runtime.CompilerServices.InterceptsLocationAttribute;\nstatic class Zero { [At(\"Program.cs\", 1, 79)] public static int Two() => 0; }"));

        Assert.All(results, result => Assert.Equal("unsupported-construct", Assert.Single(result.Reasons).Code));
    }

    static Solution WithInterceptor(string interceptor)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>
        {
            ["Program.cs"] = Code,
            ["Zero.cs"] = $"namespace Interceptors {{ {interceptor} }}",
            ["Support.cs"] = "namespace System.Runtime.CompilerServices { class InterceptsLocationAttribute(string file, int line, int column) : Attribute { public object[] Place => [file, line, column]; } }",
        });
        var project = solution.Projects.Single();
        return solution.WithProjectParseOptions(project.Id, project.ParseOptions!.WithFeatures([new("InterceptorsNamespaces", "Interceptors")]));
    }

    static async Task<RefactoringResult[]> RefactorInProjectAsync(string projectContent)
    {
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            var projectPath = Path.Combine(directory.FullName, "App.csproj");
            await File.WriteAllTextAsync(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Code });
            return await RefactorAsync(solution.WithProjectFilePath(solution.ProjectIds[0], projectPath));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    static async Task<RefactoringResult[]> RefactorAsync(Solution solution)
    {
        var document = solution.Projects.Single().DocumentIds[0];
        var method = Code.IndexOf("Two", StringComparison.Ordinal);
        var selection = new TextSpan(Code.IndexOf("int.Parse", StringComparison.Ordinal), "int.Parse(\"1\")".Length);
        return
        [
            await RenameRefactoring.RenameAsync(solution, document, method, "Second", cancellationToken: TestContext.Current.CancellationToken),
            await ExtractIifeRefactoring.ExtractAsync(solution, document, selection, cancellationToken: TestContext.Current.CancellationToken),
            await ExtractMethodRefactoring.ExtractAsync(solution, document, selection, "Parsed", cancellationToken: TestContext.Current.CancellationToken),
            await MoveStaticMemberRefactoring.MoveAsync(solution, document, method, "Target", widenAccessibility: true, cancellationToken: TestContext.Current.CancellationToken),
        ];
    }
}
