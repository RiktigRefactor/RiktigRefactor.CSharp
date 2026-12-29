using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChangeComment;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What the cases of Change Comment and Remove Comment can't express: projects that share a file, their options, encodings, line breaks and source generators.</summary>
public partial class ChangeCommentTests
{
    const string Shared = """
        class Program
        {
            static int Main()
            {
        #if NEW
                // adds one
                return 1;
        #else
                return 0; // nothing
        #endif
            }
        }

        """;

    static readonly CSharpParseOptions Options = ProgramRunner.ParseOptions;

    [Theory]
    [InlineData("// adds one", "        // one\n")]
    [InlineData("// nothing", " // one\n")]
    public async Task ACommentThatOneTargetFrameworkIncludesIsChangedInBoth(string comment, string expected)
    {
        var solution = Projects(Shared, Options, Options.WithPreprocessorSymbols("NEW"));

        var result = await ChangeAsync(solution, comment, "// one");

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.All(await TextsAsync(result), text => Assert.Contains(expected, text, StringComparison.Ordinal));
        Assert.Single(result.Edits);
    }

    [Fact]
    public async Task ACommentThatOneTargetFrameworkIncludesIsRemovedInBoth()
    {
        var result = await RemoveAsync(Projects(Shared, Options, Options.WithPreprocessorSymbols("NEW")), "// adds one");

        Assert.All(await TextsAsync(result), text => Assert.Equal(Shared.Replace("        // adds one\n", string.Empty, StringComparison.Ordinal), text));
    }

    [Fact]
    public async Task ACommentThatNoTargetFrameworkIncludesIsRefused()
        => Assert.Equal(RefusalCodes.PreprocessorRegion, Refusal(await RemoveAsync(Projects(Shared, Options, Options.WithPreprocessorSymbols("OTHER")), "// adds one")).Code);

    [Fact]
    public async Task ARunThatOneTargetFrameworkIncludesInPartIsRefused()
    {
        const string Program = "class Program\n{\n    static void Main()\n    {\n#if NEW // one\n        // two\n#endif\n    }\n}\n";
        var solution = Projects(Program, Options, Options.WithPreprocessorSymbols("NEW"));

        Assert.Equal(RefusalCodes.NotOneWholeComment, Refusal(await RemoveAsync(solution, "// one")).Code);
        Assert.Equal(RefusalCodes.CodeWouldChange, Refusal(await RemoveAsync(solution, "// one\n        // two")).Code);
    }

    /// <summary>With the feature the two programs are the same, and without it the comment would have become a statement.</summary>
    [Fact]
    public async Task ADirectiveInANewCommentThatOnlyAnotherConfigurationWouldReadIsRefused()
    {
        const string Program = "class Program\n{\n    static int Main()\n    {\n        var total = 0;\n#if FEATURE\n        /* note */\n#endif\n        return total;\n    }\n}\n";
        const string NewText = "/*\n#else\n        total = 1;\n#endif\n#if FEATURE\n*/";
        var withFeature = Options.WithPreprocessorSymbols("FEATURE");
        var naive = Program.Replace("/* note */", NewText, StringComparison.Ordinal);

        Assert.True(IsSameCode(Program, naive, withFeature));
        Assert.Equal((0, 1), (ProgramRunner.Run(Files(Program)).ExitCode, ProgramRunner.Run(Files(naive)).ExitCode));
        Assert.Equal(RefusalCodes.PreprocessorRegion, Refusal(await ChangeAsync(Projects(Program, withFeature), "/* note */", NewText)).Code);
    }

    /// <summary>The two comments that <c>refuse/unfinished-comment-in-another-configuration</c> and <c>refuse/directive-in-a-string-of-another-configuration</c> would change are inside another one with the feature.</summary>
    [Theory]
    [InlineData("unfinished-comment-in-another-configuration")]
    [InlineData("directive-in-a-string-of-another-configuration")]
    public void ThatACommentEndsOnlyInAnotherConfigurationCanBeSeenThere(string refusal)
    {
        var before = Assert.Single(TestCase.Load($"ChangeComment/refuse/{refusal}").InputFiles).Value;
        var after = before.Replace("// adds one", "// adds */ one", StringComparison.Ordinal);

        Assert.True(IsSameCode(before, after, Options));
        Assert.False(IsSameCode(before, after, Options.WithPreprocessorSymbols("FEATURE")));
    }

    [Fact]
    public async Task ACommentWithADirectiveThatOnlyAnotherConfigurationReadsIsNotRemoved()
    {
        const string Comment = "/*\n#else\n        total = 1;\n#endif\n#if FEATURE\n*/";
        const string Program = $"class Program\n{{\n    static int Main()\n    {{\n        var total = 0;\n#if FEATURE\n        {Comment}\n#endif\n        return total;\n    }}\n}}\n";
        var withFeature = Options.WithPreprocessorSymbols("FEATURE");
        var naive = Program.Replace(Comment, string.Empty, StringComparison.Ordinal);

        Assert.True(IsSameCode(Program, naive, withFeature));
        Assert.Equal((1, 0), (ProgramRunner.Run(Files(Program)).ExitCode, ProgramRunner.Run(Files(naive)).ExitCode));
        Assert.Equal(RefusalCodes.PreprocessorRegion, Refusal(await RemoveAsync(Projects(Program, withFeature), Comment)).Code);
    }

    [Theory]
    [InlineData(DocumentationMode.None)]
    [InlineData(DocumentationMode.Parse)]
    [InlineData(DocumentationMode.Diagnose)]
    public async Task ADocumentationCommentIsOneCommentWhateverTheProjectDoesWithIt(DocumentationMode mode)
    {
        const string Program = "/// <summary>One.</summary>\n/// <remarks>Two.</remarks>\n// three\npublic class Program\n{\n    static void Main()\n    {\n    }\n}\n";

        var result = await RemoveAsync(Projects(Program, Options.WithDocumentationMode(mode)), "/// <summary>One.</summary>\n/// <remarks>Two.</remarks>");

        Assert.StartsWith("// three\npublic", Assert.Single(await TextsAsync(result)), StringComparison.Ordinal);
    }

    /// <summary>The compiler reports CS1591 when the documentation is missing, which is a warning even where the project makes it an error.</summary>
    [Fact]
    public async Task AWarningThatTheProjectTreatsAsAnErrorIsNoReasonToRefuse()
    {
        var solution = Projects("/// <summary>One.</summary>\npublic class Program\n{\n    static void Main()\n    {\n    }\n}\n", Options.WithDocumentationMode(DocumentationMode.Diagnose));
        var project = solution.Projects.Single();
        solution = solution.WithProjectCompilationOptions(project.Id, project.CompilationOptions!.WithGeneralDiagnosticOption(ReportDiagnostic.Error));

        var result = await RemoveAsync(solution, "/// <summary>One.</summary>");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.Contains((await result.NewSolution!.Projects.Single().GetCompilationAsync(TestContext.Current.CancellationToken))!.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic => diagnostic is { Id: "CS1591", Severity: DiagnosticSeverity.Error });
    }

    [Fact]
    public async Task ALineBreakInAnInterpolationIsAnErrorBeforeCSharp11()
    {
        const string Program = "class Program\n{\n    static void Main() => System.Console.WriteLine($\"{1 /* one */}\");\n}\n";
        const string NewText = "/* one\nor two */";

        Assert.Equal(RefusalCodes.WouldIntroduceErrors, Refusal(await ChangeAsync(Projects(Program, Options.WithLanguageVersion(LanguageVersion.CSharp10)), "/* one */", NewText)).Code);
        Assert.Equal(RefactoringStatus.Success, (await ChangeAsync(Projects(Program, Options), "/* one */", NewText)).Status);
    }

    [Fact]
    public async Task TheLineBreaksAreThoseOfTheFile()
    {
        const string Program = "class Program\r\n{\r\n    // one\r\n    static void Main()\r\n    {\r\n        // two\r\n    }\r\n}\r\n";

        var changed = await ChangeAsync(Projects(Program, Options), "// one", "// a\n// b\r// c");
        var removed = await RemoveAsync(changed.NewSolution!, "// two");

        Assert.Equal("class Program\r\n{\r\n    // a\r\n    // b\r\n    // c\r\n    static void Main()\r\n    {\r\n    }\r\n}\r\n", Assert.Single(await TextsAsync(removed)));
    }

    [Fact]
    public async Task AFurtherLineIsIndentedWithTheTabsOfTheFile()
    {
        var result = await ChangeAsync(Projects("class Program\n{\n\tstatic void Main() { }\t// 😀\n}\n", Options), "// 😀", "// one\n// two");

        Assert.Contains("\tstatic void Main() { }\t// one\n\t                      \t// two\n", Assert.Single(await TextsAsync(result)), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TextThatTheEncodingOfTheFileCannotHoldIsRefused()
    {
        const string Program = "class Program\n{\n    // one\n    static void Main() { }\n}\n";

        Assert.Equal(RefusalCodes.CodeWouldChange, Refusal(await ChangeAsync(Projects(Program, Options), "// one", "// \ud83d")).Code);
        Assert.Equal(RefusalCodes.CodeWouldChange, Refusal(await ChangeAsync(Projects(Program, Encoding.Latin1, Options), "// one", "// 😀")).Code);
        Assert.Equal(RefactoringStatus.Success, (await ChangeAsync(Projects(Program, Encoding.Unicode, Options), "// one", "// 😀")).Status);
    }

    /// <summary>Without the comment, the bytes of the string are valid UTF-8, which the compiler tries first.</summary>
    [Fact]
    public async Task ACommentThatShowsTheEncodingOfTheFileIsNotRemoved()
        => Assert.Equal(RefusalCodes.CodeWouldChange, Refusal(await RemoveAsync(Projects("class Program\n{\n    // caf\u00e9\n    static string Name = \"\u00c3\u00a9\";\n    static void Main() { }\n}\n", Encoding.Latin1, Options), "// caf\u00e9")).Code);

    [Fact]
    public async Task ASourceGeneratorThatReadsTheFileIsAReasonToRefuse()
    {
        const string Program = "class Program\n{\n    // one\n    static void Main() { }\n}\n";
        var reading = GeneratorWorkspace.AddDocument(GeneratorWorkspace.ProjectWithGenerator("TextLength.marker", string.Empty), "Program.cs", Program);
        var other = GeneratorWorkspace.AddDocument(GeneratorWorkspace.ProjectWithGenerator("MemberNames.marker", string.Empty), "Program.cs", Program);

        var refusal = Refusal(await RemoveAsync(reading, "// one"));

        Assert.Equal(RefusalCodes.CodeWouldChange, refusal.Code);
        Assert.Contains("A source generator reads the file", refusal.Message, StringComparison.Ordinal);
        Assert.Equal(RefactoringStatus.Success, (await RemoveAsync(other, "// one")).Status);
    }

    [Fact]
    public async Task TheRefusalShowsTheWholeCommentAndWhereItIs()
    {
        var refusal = Refusal(await RemoveAsync(Projects("class Program\n{\n    // one\n    // two\n    static void Main() { }\n}\n", Options), "// two"));

        Assert.Contains("// one\n    // two", refusal.Message, StringComparison.Ordinal);
        Assert.Equal(new FileRange("/src/Program.cs", new Position(3, 5), new Position(4, 11)), refusal.Location);
    }

    [Fact]
    public async Task TheRefusalOfAnEmptyNewTextSuggestsRemoveComment()
        => Assert.Contains("remove-comment", Refusal(await ChangeAsync(Projects("class Program\n{\n    // one\n    static void Main() { }\n}\n", Options), "// one", string.Empty)).Suggestion, StringComparison.Ordinal);

    [Fact]
    public async Task WhitespaceAroundTheSelectionDoesNotMatter()
        => Assert.Equal(RefactoringStatus.Success, (await RemoveAsync(Projects("class Program\n{\n    // one\n    static void Main() { }\n}\n", Options), "\n    // one\n    ")).Status);

    [Fact]
    public void TheDocumentationListsTheCommentsOfToolsAsTheyAreRecognized()
    {
        var listed = RowOfTool().Matches(File.ReadAllText(Path.Combine(TestsDirectory(), "..", "docs", "change-comment.md")));

        Assert.All(listed, row => Assert.Equal(row.Groups["tool"].Value, CommentsOfTools.ToolThatReads(row.Groups["comment"].Value)));
        Assert.Equal(CommentsOfTools.Tools, listed.Select(row => row.Groups["tool"].Value).Distinct());
    }

    [Theory]
    [InlineData("// a new language = more words")]
    [InlineData("// restore the count, then disable once")]
    [InlineData("/// <code language=\"json\">")]
    [InlineData("// TODO: check the region")]
    [InlineData("// lint-free, see https://example.com//list")]
    public void AnOrdinaryCommentIsForNoTool(string comment)
        => Assert.Null(CommentsOfTools.ToolThatReads(comment));

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;

    [GeneratedRegex(@"^\| `(?<comment>//[^`]+)` \| (?<tool>[^|]+) \|", RegexOptions.Multiline)]
    private static partial Regex RowOfTool();

    static Dictionary<string, string> Files(string program) => new() { ["Program.cs"] = program };

    static bool IsSameCode(string before, string after, CSharpParseOptions options)
        => SyntaxFactory.AreEquivalent(CSharpSyntaxTree.ParseText(before, options), CSharpSyntaxTree.ParseText(after, options), topLevel: false);

    static Solution Projects(string program, params CSharpParseOptions[] options) => Projects(program, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), options);

    /// <summary>A project for each of the options, as a project with several target frameworks is loaded, which all compile the program.</summary>
    static Solution Projects(string program, Encoding encoding, params CSharpParseOptions[] options)
    {
        var solution = new AdhocWorkspace().CurrentSolution;
        foreach (var (index, option) in options.Index())
        {
            var project = ProjectId.CreateNewId();
            solution = solution
                .AddProject(ProjectInfo.Create(project, VersionStamp.Create(), $"App{index}", "App", LanguageNames.CSharp, compilationOptions: new CSharpCompilationOptions(OutputKind.ConsoleApplication), parseOptions: option, metadataReferences: ProgramRunner.References))
                .AddDocument(DocumentId.CreateNewId(project), "Program.cs", SourceText.From(program, encoding), filePath: "/src/Program.cs");
        }

        return solution;
    }

    static Task<RefactoringResult> ChangeAsync(Solution solution, string selected, string newText)
        => ChangeCommentRefactoring.ChangeAsync(solution, Program(solution).Id, SpanOf(solution, selected), newText, experimental: true, cancellationToken: TestContext.Current.CancellationToken);

    static Task<RefactoringResult> RemoveAsync(Solution solution, string selected)
        => RemoveCommentRefactoring.RemoveAsync(solution, Program(solution).Id, SpanOf(solution, selected), experimental: true, cancellationToken: TestContext.Current.CancellationToken);

    static Document Program(Solution solution) => solution.Projects.First().Documents.Single();

    static TextSpan SpanOf(Solution solution, string selected)
        => new(Program(solution).GetTextAsync(TestContext.Current.CancellationToken).Result.ToString().IndexOf(selected, StringComparison.Ordinal), selected.Length);

    static RefusalReason Refusal(RefactoringResult result) => Assert.Single(result.Reasons);

    static async Task<string[]> TextsAsync(RefactoringResult result)
    {
        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        return await Task.WhenAll(result.NewSolution!.Projects.SelectMany(project => project.Documents).Select(async document => (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString()));
    }
}
