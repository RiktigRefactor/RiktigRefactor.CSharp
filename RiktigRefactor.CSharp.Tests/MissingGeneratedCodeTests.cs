using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Whether the code that the source generators of a project write is there.
/// Without it the project may still compile, and the code that the build generates could use what a refactoring changes.
/// </summary>
public class MissingGeneratedCodeTests : IDisposable
{
    const string Program = "class Program { static void Main() { } }";
    const string Generator = """
        [Microsoft.CodeAnalysis.Generator]
        public class Generator : Microsoft.CodeAnalysis.IIncrementalGenerator
        {
            public void Initialize(Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext context) { }
        }
        """;

    const string Analyzer = """
        using System.Collections.Immutable;
        using Microsoft.CodeAnalysis;
        using Microsoft.CodeAnalysis.Diagnostics;

        [DiagnosticAnalyzer(LanguageNames.CSharp)]
        public class Analyzer : DiagnosticAnalyzer
        {
            public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [];
            public override void Initialize(AnalysisContext context) { }
        }
        """;

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task AGeneratorThatDoesNotLoadIsAReason()
    {
        var reason = Assert.Single(await ReasonsWithAsync(new AnalyzerFileReference(Compile(Generator), new FailingLoader())));

        Assert.Equal(RefusalCodes.InputHasErrors, reason.Code);
        Assert.Contains("`Extension.dll`", reason.Message, StringComparison.Ordinal);
        Assert.Contains("System.Runtime, Version=99.0.0.0", reason.Message, StringComparison.Ordinal);
        Assert.Contains("DOTNET_ROLL_FORWARD=LatestMajor", reason.Suggestion, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AGeneratorThatLoadsIsNoReason()
        => Assert.Empty(await ReasonsWithAsync(new AnalyzerFileReference(Compile(Generator), new Loader())));

    [Fact]
    public async Task AGeneratorForANewerCompilerIsAReasonToUpdateTheTool()
    {
        var newerCompiler = CSharpCompilation.Create(
            "Microsoft.CodeAnalysis",
            [CSharpSyntaxTree.ParseText("""
                [assembly: System.Reflection.AssemblyVersion("99.0.0.0")]
                namespace Microsoft.CodeAnalysis;
                public class GeneratorAttribute : System.Attribute { }
                public class IncrementalGeneratorInitializationContext { }
                public interface IIncrementalGenerator { void Initialize(IncrementalGeneratorInitializationContext context); }
                """, cancellationToken: TestContext.Current.CancellationToken)],
            ProgramRunner.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var reason = Assert.Single(await ReasonsWithAsync(new AnalyzerFileReference(Compile(Generator, newerCompiler.ToMetadataReference()), new Loader())));

        Assert.Contains("needs version 99.0.0.0 of the compiler", reason.Message, StringComparison.Ordinal);
        Assert.StartsWith("Update the tool", reason.Suggestion, StringComparison.Ordinal);
        Assert.DoesNotContain("DOTNET_ROLL_FORWARD", reason.Suggestion, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AGeneratorThatWasBuiltAgainAfterItWasLoadedIsAReasonToRestart()
    {
        var path = Compile(Generator);
        var loaded = Assembly.Load(await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
        Compile(Generator.Replace("{ }", "{ context.ToString(); }", StringComparison.Ordinal));

        var reason = Assert.Single(await ReasonsWithAsync(new AnalyzerFileReference(path, new KeepingLoader(loaded))));

        Assert.Contains("`Extension.dll`", reason.Message, StringComparison.Ordinal);
        Assert.Contains("Restart", reason.Suggestion, StringComparison.Ordinal);
    }

    // Only the build uses what an analyzer reports.
    [Fact]
    public async Task AnAnalyzerThatDoesNotLoadIsNoReason()
        => Assert.Empty(await ReasonsWithAsync(new AnalyzerFileReference(Compile(Analyzer), new FailingLoader())));

    [Fact]
    public async Task AFileThatIsNotBuiltYetIsAReason()
    {
        var path = Path.Combine(this._directory, "NotBuilt.dll");
        foreach (var reference in new AnalyzerReference[] { new AnalyzerFileReference(path, new Loader()), new UnresolvedAnalyzerReference(path) })
        {
            var reason = Assert.Single(await ReasonsWithAsync(reference));

            Assert.Equal(RefusalCodes.InputHasErrors, reason.Code);
            Assert.Contains("NotBuilt.dll", reason.Message, StringComparison.Ordinal);
            Assert.Contains("dotnet build", reason.Suggestion, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task AFileThatIsNoAssemblyIsAReason()
    {
        var path = Path.Combine(this._directory, "Damaged.dll");
        await File.WriteAllTextAsync(path, "not an assembly", TestContext.Current.CancellationToken);

        Assert.Contains("`Damaged.dll`", Assert.Single(await ReasonsWithAsync(new AnalyzerFileReference(path, new Loader()))).Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Throws.marker", "The template is broken.")]
    [InlineData("ReportsError.marker", "TEST001")]
    public async Task AGeneratorThatFailsIsAReason(string marker, string why)
    {
        var solution = GeneratorWorkspace.AddDocument(GeneratorWorkspace.ProjectWithGenerator(marker, string.Empty), "Program.cs", Program);

        var reason = Assert.Single(await ReasonsAsync(solution, "Program.cs"));

        Assert.Equal(RefusalCodes.InputHasErrors, reason.Code);
        Assert.Contains(nameof(FailingSourceGenerator), reason.Message, StringComparison.Ordinal);
        Assert.Contains(why, reason.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("DOTNET_ROLL_FORWARD", reason.Suggestion, StringComparison.Ordinal);
    }

    // The same projects matter as for a compile error.
    [Theory]
    [InlineData("Used", true)]
    [InlineData("User", true)]
    [InlineData("Unrelated", false)]
    public async Task OnlyAProjectThatCanMatterIsAReason(string project, bool refused)
    {
        var projects = new Dictionary<string, IReadOnlyList<string>> { ["Unrelated"] = [], ["Used"] = [], ["App"] = ["Used"], ["User"] = ["App"] };
        var files = projects.Keys.ToDictionary(name => $"{name}/{name}.cs", name => $"public class {name} {{ }}");
        files["User/Program.cs"] = Program;
        var solution = TestWorkspace.CreateSolution(files, projects);
        solution = solution.AddAnalyzerReference(solution.Projects.Single(candidate => candidate.Name == project).Id, new UnresolvedAnalyzerReference("NotBuilt.dll"));

        Assert.Equal(refused ? 1 : 0, (await ReasonsAsync(solution, "App/App.cs")).Count);
    }

    static Task<IReadOnlyList<RefusalReason>> ReasonsWithAsync(AnalyzerReference reference)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Program });
        return ReasonsAsync(solution.AddAnalyzerReference(solution.ProjectIds[0], reference), "Program.cs");
    }

    /// <summary>The reasons not to rename the class that <paramref name="file"/> starts with.</summary>
    static async Task<IReadOnlyList<RefusalReason>> ReasonsAsync(Solution solution, string file)
    {
        var document = TestWorkspace.FindDocument(solution, file);
        var text = (await solution.GetDocument(document)!.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var result = await RenameRefactoring.RenameAsync(solution, document, text.IndexOf("class ", StringComparison.Ordinal) + "class ".Length, "Renamed", cancellationToken: TestContext.Current.CancellationToken);
        return result.Reasons;
    }

    string Compile(string extension, MetadataReference? compiler = null)
    {
        var path = Path.Combine(this._directory, "Extension.dll");
        var compilation = CSharpCompilation.Create(
            "Extension",
            [CSharpSyntaxTree.ParseText(extension, cancellationToken: TestContext.Current.CancellationToken)],
            [.. ProgramRunner.References, compiler ?? MetadataReference.CreateFromFile(typeof(IIncrementalGenerator).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var emitted = compilation.Emit(path, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics));
        return path;
    }

    class Loader : IAnalyzerAssemblyLoader
    {
        public void AddDependencyLocation(string fullPath)
        {
        }

        public virtual Assembly LoadFromPath(string fullPath) => Assembly.Load(File.ReadAllBytes(fullPath));
    }

    class KeepingLoader(Assembly loaded) : Loader
    {
        public override Assembly LoadFromPath(string fullPath) => loaded;
    }

    class FailingLoader : Loader
    {
        public override Assembly LoadFromPath(string fullPath) => throw new FileNotFoundException("Could not load file or assembly 'System.Runtime, Version=99.0.0.0'.");
    }
}
