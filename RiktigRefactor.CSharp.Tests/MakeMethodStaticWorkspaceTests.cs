using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Make Method Static in workspaces the case format can't express: source generators.</summary>
public class MakeMethodStaticWorkspaceTests
{
    // Generated code can't be edited, so its call would be left written for the old signature.
    [Fact]
    public async Task RefusesWhenGeneratedCodeCallsTheMethod()
    {
        var (solution, document, position) = await CalledFromAsync("new Order().Tax(8)");

        var result = await MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, position, experimental: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.ImplicitReference, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task NaiveRewriteSkipsTheCallInGeneratedCode()
    {
        var (solution, document, position) = await CalledFromAsync("new Order().Tax(8)");

        var changed = await NaiveMakeMethodStatic.MakeStaticAsync(solution, document, position, receiverName: null);

        var program = changed.Projects.Single().Documents.Single(document => document.Name == "Program.cs");
        Assert.Contains("Order.Tax(new Order(), 8)", (await program.GetTextAsync(TestContext.Current.CancellationToken)).ToString(), StringComparison.Ordinal);
    }

    // `nameof` is left as it is, so it needs no edit.
    [Fact]
    public async Task MakesStaticWhenGeneratedCodeOnlyNamesTheMethod()
    {
        var (solution, document, position) = await CalledFromAsync("nameof(Order.Tax)");

        var result = await MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, position, experimental: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    static async Task<(Solution Solution, DocumentId Document, int Position)> CalledFromAsync(string generatedExpression)
    {
        var solution = ProjectWithGenerator("Generated.txt", $"static class Report {{ public static object Run() => {generatedExpression}; }}");
        solution = AddDocument(solution, "Order.cs", "class Order { public int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { Report.Run(); if (new Order().Tax(8) != 2) throw new System.Exception(); } }");
        var document = solution.Projects.Single().Documents.Single(document => document.Name == "Order.cs");
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        return (solution, document.Id, text.IndexOf("Tax(", StringComparison.Ordinal));
    }
}
