using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Convert Static Method to Instance Method in workspaces the case format can't express: source generators.</summary>
public class ConvertToInstanceMethodWorkspaceTests
{
    // Generated code can't be edited, so its call would be left written for the old signature.
    [Fact]
    public async Task RefusesWhenGeneratedCodeCallsTheMethod()
    {
        var (solution, document, position) = await CalledFromAsync("Pricing.Tax(new Order(), 8)");

        var result = await ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, position, "order", experimental: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.ImplicitReference, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task NaiveRewriteSkipsTheCallInGeneratedCode()
    {
        var (solution, document, position) = await CalledFromAsync("Pricing.Tax(new Order(), 8)");

        var changed = await NaiveConvertToInstanceMethod.MoveAsync(solution, document, position, "order");

        var program = changed.Projects.Single().Documents.Single(document => document.Name == "Program.cs");
        Assert.Contains("new Order().Tax(8)", (await program.GetTextAsync(TestContext.Current.CancellationToken)).ToString(), StringComparison.Ordinal);
    }

    // `nameof` would have to name the method through its new type.
    [Fact]
    public async Task RefusesWhenGeneratedCodeNamesTheMethod()
    {
        var (solution, document, position) = await CalledFromAsync("nameof(Pricing.Tax)");

        var result = await ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, position, "order", experimental: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.ImplicitReference, Assert.Single(result.Reasons).Code);
    }

    static async Task<(Solution Solution, DocumentId Document, int Position)> CalledFromAsync(string generatedExpression)
    {
        var solution = ProjectWithGenerator("Generated.txt", $"static class Report {{ public static object Run() => {generatedExpression}; }}");
        solution = AddDocument(solution, "Order.cs", "class Order { } static class Pricing { public static int Tax(Order order, int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { Report.Run(); if (Pricing.Tax(new Order(), 8) != 2) throw new System.Exception(); } }");
        var document = solution.Projects.Single().Documents.Single(document => document.Name == "Order.cs");
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        return (solution, document.Id, text.IndexOf("Tax(", StringComparison.Ordinal));
    }
}
