using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.Protocol;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract IIFE in workspaces the case format can't express: source generators.</summary>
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
}
