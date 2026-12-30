using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract Method in workspaces the case format can't express: source generators, and files that several projects compile.</summary>
public class ExtractMethodWorkspaceTests
{
    // Only the selection and the end of its member are rewritten, so generated code that calls the method around it needs no edit.
    [Fact]
    public async Task ExtractsFromAMethodThatGeneratedCodeCalls()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Tax(8); }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The generated part of the type is not in any file the user sees, and it uses the name.
    [Fact]
    public async Task RefusesANameThatAGeneratedPartOfTheTypeUses()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static partial class Order { static int Quarter(long amount) => 0; public static int Run() => Quarter(8); }");
        solution = AddDocument(solution, "Order.cs", "static partial class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Run() != 0) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.NameCollision, Assert.Single(result.Reasons).Code);
    }

    // Generated code that looks a private method up by the name is not in any file the user sees.
    [Fact]
    public async Task RefusesANameThatAStringInGeneratedCodeEquals()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Lookup { public static bool HasQuarter() => typeof(Order).GetMethod(\"Quarter\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static) is not null; }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Lookup.HasQuarter() || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.StringNamesSymbol, Assert.Single(result.Reasons).Code);
    }

    // The generator lists every method, so a new one changes the generated `MemberNames.All`.
    [Fact]
    public async Task RefusesWhenTheNewMethodChangesGeneratedCode()
    {
        var solution = ProjectWithGenerator("MemberNames.marker", string.Empty);
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (MemberNames.All != \"Main,Tax\" || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    // The variable is an int in one project and a long in the other, so each would need another method.
    [Fact]
    public async Task RefusesWhenProjectsSharingTheFileNeedDifferentMethods()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = long;");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    // The name is free in the project the file was given in, but taken in the other one that compiles it.
    [Fact]
    public async Task RefusesANameThatIsTakenInAnotherProjectSharingTheFile()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = int; static class Quarter { }");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.NameCollision, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task ChangesEveryCopyOfASharedFile()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = int;");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        var texts = await Task.WhenAll(result.NewSolution!.Projects.Select(async project => (await project.Documents.Single(document => document.Name == "Shared.cs").GetTextAsync(TestContext.Current.CancellationToken)).ToString()));
        Assert.Equal(2, texts.Length);
        Assert.Contains("private static int Quarter(int amount) => amount / 4;", texts[0]);
        Assert.Equal(texts[0], texts[1]);
    }

    // Errors elsewhere would hide those the change adds, since the check after extracting compares the errors before and after.
    [Theory]
    [InlineData("static void Other() { if (true { } }")]
    [InlineData("static void Other() { int b = ; }")]
    [InlineData("static void Other() { Undeclared(); }")]
    public async Task RefusesWhenTheProjectDoesNotCompile(string otherMethod)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Program.cs"] = "class Program { static void Main() { int a = 1; System.Console.WriteLine(a + 2); } " + otherMethod + " }",
        });

        var result = await ExtractAsync(solution, "Program.cs", "a + 2", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.InputHasErrors, Assert.Single(result.Reasons).Code);
    }

    // A warning changes nothing the program does, so one that the change adds is no reason to refuse, even where the project makes warnings errors.
    [Fact]
    public async Task ExtractsWhenTheChangeAddsAWarningThatTheProjectMakesAnError()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { int? count = null; count = 5; System.Console.WriteLine(count.Value); } }");

        var result = await ExtractAsync(solution, "Program.cs", "count = 5;", "Five");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // A warning that the project makes an error before the change is not a compile error of the input.
    [Fact]
    public async Task ExtractsWhenTheProjectHasAWarningThatItMakesAnError()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { string? text = null; System.Console.WriteLine(text.Length + 1); int a = 1; System.Console.WriteLine(a + 2); } }");

        var result = await ExtractAsync(solution, "Program.cs", "a + 2", "Sum");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The `var` local is not null where it is returned, so the method returns the type that is not nullable, and the code after the call gets no warning.
    [Fact]
    public async Task ReturnsTheTypeThatIsNotNullableWhereTheProjectMakesWarningsErrors()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { var builder = new System.Text.StringBuilder(); builder.Append(1); System.Console.WriteLine(builder.Length); } }");

        var result = await ExtractAsync(solution, "Program.cs", "var builder = new System.Text.StringBuilder();", "NewBuilder");

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        var text = (await result.NewSolution!.Projects.Single().Documents.Single().GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        Assert.Contains("private static System.Text.StringBuilder NewBuilder()", text);
    }

    // A project that the project uses compiles other code with DEBUG, which could change the selection's types there.
    [Fact]
    public async Task RefusesWhenAReferencedProjectHasCodeThatAnotherConfigurationCompiles()
    {
        var solution = TestWorkspace.CreateSolution(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Lib/Numbers.cs"] = "public static class Numbers {\n#if DEBUG\n public static long Big() => 4000000000;\n#else\n public static int Big() => 2000000000;\n#endif\n}",
                ["App/Program.cs"] = "class Program { static void Main() { var sum = Numbers.Big() + 1; System.Console.WriteLine(sum); } }",
            },
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["Lib"] = [], ["App"] = ["Lib"] });
        var document = solution.Projects.Single(project => project.Name == "App").Documents.Single();
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selected = "Numbers.Big() + 1";

        var result = await ExtractMethodRefactoring.ExtractAsync(solution, document.Id, new TextSpan(text.IndexOf(selected, StringComparison.Ordinal), selected.Length), "Sum", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.PreprocessorRegion, Assert.Single(result.Reasons).Code);
    }

    // Roslyn is trusted not to keep a pointer to a struct that one of its members is called on.
    [Fact]
    public async Task ExtractsAReadOfAStructOfTheCompiler()
    {
        const string Program = "using Microsoft.CodeAnalysis.Text; class Program { static int End(TextSpan span) { return span.Start + span.Length; } static void Main() { if (End(new TextSpan(1, 2)) != 3) throw new System.Exception(); } }";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = Program });
        solution = solution.AddMetadataReference(solution.ProjectIds.Single(), MetadataReference.CreateFromFile(typeof(TextSpan).Assembly.Location));

        var result = await ExtractAsync(solution, "Program.cs", "span.Start + span.Length", "Sum");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The code of a compiled library can't be read, so its members may keep a pointer to the struct that they are called on.
    [Fact]
    public async Task RefusesAReadOfAStructOfAnUnknownLibrary()
    {
        const string Program = "class Program { static int End(Range range) { return range.Start + range.Length; } static void Main() { if (End(new Range(1, 2)) != 3) throw new System.Exception(); } }";
        var library = CSharpCompilation.Create(
            "Library",
            [CSharpSyntaxTree.ParseText("public readonly struct Range(int start, int length) { public int Start => start; public int Length => length; }", ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken)],
            ProgramRunner.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var image = new MemoryStream();
        Assert.True(library.Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = Program });
        solution = solution.AddMetadataReference(solution.ProjectIds.Single(), MetadataReference.CreateFromImage(image.ToArray()));

        var result = await ExtractAsync(solution, "Program.cs", "range.Start + range.Length", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    static Solution WarningsAsErrors(string program)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = program });
        var project = solution.Projects.Single();
        return solution.WithProjectCompilationOptions(project.Id, project.CompilationOptions!.WithGeneralDiagnosticOption(ReportDiagnostic.Error));
    }

    static async Task<RefactoringResult> ExtractFromSharedFileAsync(params string[] usingsOfProjects)
    {
        const string Shared = "static class Order { public static Number Tax(Number amount) { var tax = amount / 4; return tax; } }";
        var solution = new AdhocWorkspace().CurrentSolution;
        foreach (var usings in usingsOfProjects)
        {
            var project = ProjectId.CreateNewId();
            solution = solution
                .AddProject(ProjectInfo.Create(project, VersionStamp.Create(), "Lib" + solution.ProjectIds.Count, "Lib" + solution.ProjectIds.Count, LanguageNames.CSharp, compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary), parseOptions: ProgramRunner.ParseOptions, metadataReferences: ProgramRunner.References))
                .AddDocument(DocumentId.CreateNewId(project), "Usings.cs", usings)
                .AddDocument(DocumentId.CreateNewId(project), "Shared.cs", SourceText.From(Shared), filePath: "/src/Shared.cs");
        }

        return await ExtractAsync(solution, "Shared.cs", "amount / 4", "Quarter");
    }

    static async Task<RefactoringResult> ExtractAsync(Solution solution, string file, string selected, string newName)
    {
        var document = solution.Projects.First().Documents.Single(document => document.Name == file);
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selection = new TextSpan(text.IndexOf(selected, StringComparison.Ordinal), selected.Length);
        return await ExtractMethodRefactoring.ExtractAsync(solution, document.Id, selection, newName, cancellationToken: TestContext.Current.CancellationToken);
    }
}
