using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChangeComment;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Change Comment and Remove Comment in a project that may compile files that are not loaded, which the other refactorings refuse.
/// A comment there matters only to a file that is not loaded, or an option, that reads the text of the edited file or names a place in it.
/// </summary>
public class ChangeCommentConditionalFilesTests : IDisposable
{
    const string FilesOfDebug = """<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""";

    const string Statement = "class Program\n{\n    static void Main()\n    {\n        // one\n        Log(1);\n    }\n\n    static void Log(params int[] values) { }\n}\n";

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    /// <summary>The program compiles it, and a file that is not loaded could change what it calls.</summary>
    public static TheoryData<string> CommentsInExpressions { get; } =
    [
        "Log(1 /* one */ + 2);",
        "Log(new[] { 1, /* one */ 2 });",
        "Run(() => { /* one */ Log(1); });",
        "var text = (1 /* one */ + 2).ToString();",
        "var numbers = new List<int> { 1 /* one */ + 2 };",
        "var text = $\"{1 /* one */ + 2}\";",
        "foreach (var number in Numbers() /* one */ .Where(number => number > 1)) { }",
        "var numbers = from number in Numbers() /* one */ where number > 1 select number;",
        "Log(1 +\n#if NEW\n2 +\n#endif\n/* one */ 3);",
        "\n#if NEW\nRun(() => {\n#endif\n/* one */ Log(1);\n#if NEW\n});\n#endif\n",
    ];

    public static TheoryData<string> CommentsOutsideExpressions { get; } =
    [
        "/* one */ Log(1);",
        "Log(1 /* one */);",
        "Log(1, /* one */ 2);",
        "var sum = 1 /* one */ + 2;",
        "Action action = () => { /* one */ Log(1); };",
        "var number = /* one */ Numbers().First();",
        "\n#if NEW\nLog(2);\n#endif\n/* one */ Log(1);",
    ];

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData(FilesOfDebug)]
    [InlineData("""<ItemGroup Condition="'$(OS)' == 'Windows_NT'"><Compile Include="../Windows.cs" /></ItemGroup>""")]
    [InlineData("""<Target Name="Add" BeforeTargets="BeforeBuild"><ItemGroup><Compile Include="Extra.txt" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Define" BeforeTargets="BeforeBuild"><PropertyGroup><DefineConstants>$(DefineConstants);NEW</DefineConstants></PropertyGroup></Target>""")]
    [InlineData("""<Target Name="Old" BeforeTargets="BeforeBuild"><PropertyGroup><LangVersion>9</LangVersion></PropertyGroup></Target>""")]
    [InlineData("""<Target Name="Less" BeforeTargets="BeforeBuild"><ItemGroup><Analyzer Remove="Checks.dll" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Pack"><ItemGroup><PackageReference Condition="'%(PackageReference.PrivateAssets)' == ''"><PrivateAssets>contentfiles;analyzers;build</PrivateAssets></PackageReference></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Pack"><ItemGroup><PackageReference Update="Checks" PrivateAssets="All" /></ItemGroup></Target>""")]
    public async Task ACommentIsChangedAndRemovedWhereFilesAreNotLoaded(string projectContent)
    {
        var solution = CreateSolution(projectContent, Statement);

        await AssertAcceptedAsync(solution, "// one");
    }

    /// <summary>The program without the file is the same, and with it the edited file is one more that has the same code.</summary>
    [Fact]
    public async Task ACommentInTheConditionalFileItselfIsChangedAndRemoved()
        => await AssertAcceptedAsync(CreateSolution("""<ItemGroup><Compile Remove="Program.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""", Statement), "// one");

    [Fact]
    public async Task ACommentInAFileThatAnotherProjectLinksInOneConfigurationIsChangedAndRemoved()
    {
        var solution = CreateSolution(string.Empty, Statement);
        var other = Path.Combine(this._directory, "Other.csproj");
        await File.WriteAllTextAsync(other, """<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><Compile Include="App/Program.cs" Condition="'$(Configuration)' == 'Debug'" /></ItemGroup></Project>""", TestContext.Current.CancellationToken);

        await AssertAcceptedAsync(solution.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(), VersionStamp.Create(), "Other", "Other", LanguageNames.CSharp, filePath: other)), "// one");
    }

    [Theory]
    [InlineData("""<PropertyGroup><CompilerResponseFile>extra.rsp</CompilerResponseFile></PropertyGroup>""")]
    [InlineData("""<Target Name="Compile"><Csc Sources="Program.cs" /></Target>""")]
    [InlineData("""<Import Project="$(BuildDirectory)common.targets" />""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><PropertyGroup><CodePage>28591</CodePage></PropertyGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><PropertyGroup><Features>strict</Features></PropertyGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><ItemGroup><Analyzer Include="Generator.dll" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><ItemGroup><ProjectReference Include="Generator.csproj" OutputItemType="Analyzer" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><ItemGroup><PackageReference Include="Generator" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><ItemGroup><PackageReference Update="Generator" PrivateAssets="build" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Read" BeforeTargets="BeforeBuild"><ItemGroup><PackageReference Update="Generator" privateAssets="build" /></ItemGroup></Target>""")]
    [InlineData("""<PropertyGroup><compilerResponseFile>extra.rsp</compilerResponseFile></PropertyGroup>""")]
    [InlineData("""<Target Name="Compile"><csc Sources="Program.cs" /></Target>""")]
    public async Task ABuildThatMayAddWhatReadsTheFileIsRefused(string projectContent)
        => await AssertRefusedAsync(CreateSolution(projectContent, Statement), "// one", "options that are not loaded");

    /// <summary>In ISO 8859-1, the second byte of the letter is a line break of C#, so the rest of the comment is code.</summary>
    [Fact]
    public void ACommentCanHideCodeOnlyInOneEncoding()
    {
        const string NewText = "// \u00c5; Log(2);\n";
        var bytes = System.Text.Encoding.UTF8.GetBytes(NewText);

        Assert.Empty(TokensOf(System.Text.Encoding.UTF8.GetString(bytes)));
        Assert.NotEmpty(TokensOf(System.Text.Encoding.Latin1.GetString(bytes)));

        static IEnumerable<string> TokensOf(string text) => CSharpSyntaxTree.ParseText(text).GetRoot().DescendantTokens().Select(token => token.Text).Where(token => token.Length > 0);
    }

    [Theory]
    [MemberData(nameof(CommentsInExpressions))]
    public async Task ACommentInAnExpressionThatACallMayReceiveAsTextIsRefused(string statement)
    {
        var refusal = await AssertRefusedAsync(CreateSolution(FilesOfDebug, ProgramWith(statement)), "/* one */", "[CallerArgumentExpression]");

        Assert.Contains("--allow-caller-info-changes", refusal.Suggestion, StringComparison.Ordinal);
        var allowed = await ChangeAsync(CreateSolution(FilesOfDebug, ProgramWith(statement)), "/* one */", "/* two */", allowCallerInfoChanges: true);
        Assert.Equal((RefactoringStatus.Success, WarningCodes.CallerInfoChanged), (allowed.Status, Assert.Single(allowed.Warnings).Code));
        await AssertAcceptedAsync(CreateSolution(string.Empty, ProgramWith(statement)), "/* one */");
    }

    [Theory]
    [MemberData(nameof(CommentsOutsideExpressions))]
    public async Task ACommentThatNoCallCanReceiveIsChangedAndRemoved(string statement)
        => await AssertAcceptedAsync(CreateSolution(FilesOfDebug, ProgramWith(statement)), "/* one */");

    /// <summary>There are too many combinations to find out whether one puts a call around the comment.</summary>
    [Fact]
    public async Task ACommentInAFileThatTestsManySymbolsIsRefused()
    {
        var conditions = string.Join('\n', Enumerable.Range(1, 9).Select(number => $"#if NEW{number}\n#endif"));
        var solution = CreateSolution(FilesOfDebug, $"{Statement}{conditions}\n");

        await AssertRefusedAsync(solution, "// one", "[CallerArgumentExpression]");
        Assert.Equal(RefactoringStatus.Success, (await ChangeAsync(solution, "// one", "// two\n// three", allowCallerInfoChanges: true)).Status);
    }

    /// <summary>The overload that only the other configuration has receives the text of the argument, with the comment.</summary>
    [Fact]
    public void AnOverloadInAFileThatIsNotLoadedReceivesTheComment()
    {
        const string Program = "using System.Runtime.CompilerServices;\npartial class Program\n{\n    static int Main() => Length(1 /* one */ + 2);\n\n    static int Length(long value) => 0;\n}\n";
        const string Debug = "using System.Runtime.CompilerServices;\npartial class Program\n{\n    static int Length(int value, [CallerArgumentExpression(\"value\")] string text = \"\") => text.Length;\n}\n";

        Assert.Equal(0, Run(Program));
        Assert.Equal(0, Run(Program.Replace("/* one */ ", string.Empty, StringComparison.Ordinal)));
        Assert.Equal("1 /* one */ + 2".Length, Run(Program, Debug));
        Assert.Equal("1 + 2".Length, Run(Program.Replace("/* one */ ", string.Empty, StringComparison.Ordinal), Debug));

        static int Run(params string[] files) => ProgramRunner.Run(files.Index().ToDictionary(file => $"File{file.Index}.cs", file => file.Item)).ExitCode;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ALineBreakInAStringInterpolationIsRefused(bool allowCallerInfoChanges)
    {
        var solution = CreateSolution(FilesOfDebug, ProgramWith("var text = $\"{1 /* one */}\";"));

        var refusal = Refusal(await ChangeAsync(solution, "/* one */", "/* one\nor two */", allowCallerInfoChanges));

        Assert.Equal(RefusalCodes.ConditionalSourceFile, refusal.Code);
        Assert.Contains("before C# 11", refusal.Message, StringComparison.Ordinal);
    }

    /// <summary>It writes the same for the loaded files, and nothing tells what it writes when there are others.</summary>
    [Fact]
    public async Task ASourceGeneratorOfAPackageIsRefused()
    {
        var generators = GeneratorWorkspace.TestGenerators(typeof(MemberNamesSourceGenerator).Assembly.Location);

        await AssertRefusedAsync(WithReference(FilesOfDebug, generators), "// one", "source generator");
        await AssertAcceptedAsync(WithReference(string.Empty, generators), "// one");
    }

    [Theory]
    [InlineData("Microsoft.NETCore.App.Ref")]
    [InlineData("microsoft.aspnetcore.app.ref")]
    public async Task ASourceGeneratorOfDotNetReadsNoComments(string pack)
    {
        var assembly = Path.Combine(Directory.CreateDirectory(Path.Combine(this._directory, pack, "11.0.1")).FullName, "Generators.dll");
        File.Copy(typeof(MemberNamesSourceGenerator).Assembly.Location, assembly);

        await AssertAcceptedAsync(WithReference(FilesOfDebug, GeneratorWorkspace.TestGenerators(assembly)), "// one");
    }

    [Theory]
    [InlineData("""<PropertyGroup><InterceptorsNamespaces>App.Generated</InterceptorsNamespaces></PropertyGroup>""")]
    [InlineData("""<PropertyGroup><InterceptorsPreviewNamespaces Condition="'$(Configuration)' == 'Debug'">App.Generated</InterceptorsPreviewNamespaces></PropertyGroup>""")]
    [InlineData("""<PropertyGroup><Features>InterceptorsPreview</Features></PropertyGroup>""")]
    public async Task AProjectThatAllowsInterceptorsIsRefused(string property)
        => await AssertRefusedAsync(CreateSolution(FilesOfDebug + property, Statement), "// one", "interceptors");

    [Fact]
    public async Task OnlyTheInterceptorsOfTheSdkAreNoReasonToRefuse()
    {
        await AssertRefusedAsync(WithInterceptorsIn("Microsoft.Extensions.Validation.Generated;App.Generated"), "// one", "interceptors");
        await AssertAcceptedAsync(WithInterceptorsIn(";Microsoft.Extensions.Validation.Generated"), "// one");

        Solution WithInterceptorsIn(string namespaces)
        {
            var solution = CreateSolution(FilesOfDebug, Statement);
            var project = solution.Projects.Single();
            return solution.WithProjectParseOptions(project.Id, project.ParseOptions!.WithFeatures([new("InterceptorsNamespaces", namespaces)]));
        }
    }

    [Fact]
    public async Task TheMarkOfAGeneratedFileIsRefusedInAnyConfiguration()
    {
        const string Program = "#if NEW\nusing System;\n#endif\n// <auto-generated/>\nclass Program { static void Main() { } }\n";
        const string WithoutMark = "#if NEW\n// one\n#endif\nclass Program { static void Main() { } }\n";

        Assert.Equal(RefusalCodes.CommentReadByLanguage, Refusal(await RemoveAsync(CreateSolution(FilesOfDebug, Program), "// <auto-generated/>")).Code);
        Assert.Equal(RefusalCodes.CommentReadByLanguage, Refusal(await ChangeAsync(CreateSolution(FilesOfDebug, WithoutMark, "NEW"), "// one", "// <auto-generated/>")).Code);
    }

    static string ProgramWith(string statement)
        => $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass Program\n{{\n    static void Main()\n    {{\n        {statement}\n    }}\n\n    static void Log(params int[] values) {{ }}\n\n    static void Run(Action action) => action();\n\n    static int[] Numbers() => [1, 2];\n}}\n";

    static async Task AssertAcceptedAsync(Solution solution, string comment)
    {
        var newText = comment.StartsWith("/*", StringComparison.Ordinal) ? "/* two */" : "// two";
        RefactoringResult[] results = [await RemoveAsync(solution, comment), await ChangeAsync(solution, comment, newText)];

        Assert.All(results, result => Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons)));
    }

    static async Task<RefusalReason> AssertRefusedAsync(Solution solution, string comment, string because)
    {
        var newText = comment.StartsWith("/*", StringComparison.Ordinal) ? "/* two */" : "// two";
        RefusalReason[] refusals = [Refusal(await RemoveAsync(solution, comment)), Refusal(await ChangeAsync(solution, comment, newText))];

        Assert.All(refusals, refusal => Assert.Equal(RefusalCodes.ConditionalSourceFile, refusal.Code));
        Assert.All(refusals, refusal => Assert.Contains(because, refusal.Message, StringComparison.Ordinal));
        return refusals[0];
    }

    static RefusalReason Refusal(RefactoringResult result) => Assert.Single(result.Reasons);

    static Task<RefactoringResult> RemoveAsync(Solution solution, string comment)
        => RemoveCommentRefactoring.RemoveAsync(solution, Program(solution).Id, SpanOf(solution, comment), experimental: true, cancellationToken: TestContext.Current.CancellationToken);

    static Task<RefactoringResult> ChangeAsync(Solution solution, string comment, string newText, bool allowCallerInfoChanges = false)
        => ChangeCommentRefactoring.ChangeAsync(solution, Program(solution).Id, SpanOf(solution, comment), newText, experimental: true, allowCallerInfoChanges, TestContext.Current.CancellationToken);

    static Document Program(Solution solution) => solution.Projects.SelectMany(project => project.Documents).Single();

    static TextSpan SpanOf(Solution solution, string comment)
        => new(Program(solution).GetTextAsync(TestContext.Current.CancellationToken).Result.ToString().IndexOf(comment, StringComparison.Ordinal), comment.Length);

    Solution WithReference(string projectContent, AnalyzerReference reference)
    {
        var solution = CreateSolution(projectContent, Statement);
        return solution.AddAnalyzerReference(solution.ProjectIds[0], reference);
    }

    Solution CreateSolution(string projectContent, string code, params string[] symbols)
    {
        var projectPath = Path.Combine(Directory.CreateDirectory(Path.Combine(this._directory, "App")).FullName, "App.csproj");
        File.WriteAllText(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""");
        MarkAsRestored(projectPath);
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = code });
        return solution.WithProjectFilePath(solution.ProjectIds[0], projectPath).WithProjectParseOptions(solution.ProjectIds[0], ProgramRunner.ParseOptions.WithPreprocessorSymbols(symbols));
    }

    static void MarkAsRestored(string projectPath)
        => File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(projectPath)!, "obj")).FullName, "project.assets.json"), "{}");
}
