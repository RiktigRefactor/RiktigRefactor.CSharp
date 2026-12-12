using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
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
