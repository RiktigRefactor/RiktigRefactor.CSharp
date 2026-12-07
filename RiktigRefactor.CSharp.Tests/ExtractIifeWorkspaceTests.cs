using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract Non-capturing Lambda / IIFE in workspaces the case format can't express: source generators, and files that several projects compile.</summary>
public class ExtractIifeWorkspaceTests
{
    // Only the selection is rewritten, so generated code that calls the method around it needs no edit.
    [Fact]
    public async Task ExtractsFromAMethodThatGeneratedCodeCalls()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Tax(8); }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 2) throw new System.Exception(); } }");
        var document = solution.Projects.Single().Documents.Single(document => document.Name == "Order.cs");
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selection = new TextSpan(text.IndexOf("amount / 4", StringComparison.Ordinal), "amount / 4".Length);

        var result = await ExtractIifeRefactoring.ExtractAsync(solution, document.Id, selection, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The variable is an int in one project and a long in the other, so each would need another lambda.
    [Fact]
    public async Task RefusesWhenProjectsSharingTheFileNeedDifferentLambdas()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = long;");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task ChangesEveryCopyOfASharedFile()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = int;");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        var texts = await Task.WhenAll(result.NewSolution!.Projects.Select(async project => (await project.Documents.Single(document => document.Name == "Shared.cs").GetTextAsync(TestContext.Current.CancellationToken)).ToString()));
        Assert.Equal(2, texts.Length);
        Assert.Contains("static (amount) => amount / 4", texts[0]);
        Assert.Equal(texts[0], texts[1]);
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

        var document = solution.Projects.First().Documents.Single(document => document.Name == "Shared.cs");
        var selection = new TextSpan(Shared.IndexOf("amount / 4", StringComparison.Ordinal), "amount / 4".Length);
        return await ExtractIifeRefactoring.ExtractAsync(solution, document.Id, selection, cancellationToken: TestContext.Current.CancellationToken);
    }
}
