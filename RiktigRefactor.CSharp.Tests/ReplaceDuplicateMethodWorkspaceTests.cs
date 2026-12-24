using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Replace Duplicate Method with Call in workspaces the case format can't express: source generators.</summary>
public class ReplaceDuplicateMethodWorkspaceTests
{
    const string Order = """
        static class Order
        {
            public static int Total(int qty) => 2 * qty;

            public static int Sum(int count) => 2 * count;
        }
        """;

    // Generated code can't be edited, so its reference to the duplicate would be left pointing at a deleted method.
    [Fact]
    public async Task RefusesWhenGeneratedCodeCallsTheDuplicate()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Sum(3); }");
        solution = AddDocument(solution, "Order.cs", Order);
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 6) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Order.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefusalCodes.NotReplaceable, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesWhenGeneratedCodeCallsTheDuplicateAndWideningIsOn()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Sum(3); }");
        solution = AddDocument(solution, "Order.cs", Order.Replace("public static int Total", "static int Total", StringComparison.Ordinal));
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 6) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Order.cs", "Sum", widenAccessibility: true);

        Assert.Equal(RefusalCodes.NotReplaceable, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task ReplacesWhenOnlyTheKeptMethodIsCalledFromGeneratedCode()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Total(3); }");
        solution = AddDocument(solution, "Order.cs", Order);
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != Order.Sum(3)) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Order.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.NotNull(result.NewSolution);
        var program = await TextAsync(result.NewSolution, "Program.cs");
        Assert.Contains("Report.Run() != Order.Total(3)", program, StringComparison.Ordinal);
        Assert.DoesNotContain("Sum", await TextAsync(result.NewSolution, "Order.cs"), StringComparison.Ordinal);
    }

    // After the change both delegates would be made from the same method, so comparing them would give a different answer.
    [Fact]
    public async Task RefusesWhenGeneratedCodeUsesTheKeptMethodAsADelegate()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static System.Func<int, int> Pick() => Order.Total; }");
        solution = AddDocument(solution, "Order.cs", Order);
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { System.Func<int, int> sum = Order.Sum; if (Report.Pick() == sum) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Order.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefusalCodes.MethodIdentityObservable, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesToKeepAGeneratedMethod()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static partial class Order { public static int Total(int qty) => 2 * qty; }");
        solution = AddDocument(solution, "Order.cs", "static partial class Order { public static int Sum(int count) => 2 * count; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Total(3) != Order.Sum(3)) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Program.cs", "Total", "Order.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefusalCodes.NotReplaceable, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesToRemoveAGeneratedMethod()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static partial class Order { public static int Sum(int count) => 2 * count; }");
        solution = AddDocument(solution, "Order.cs", "static partial class Order { public static int Total(int qty) => 2 * qty; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Total(3) != Order.Sum(3)) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Program.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefusalCodes.NotReplaceable, Assert.Single(result.Reasons).Code);
    }

    // The generator lists every method, so deleting the duplicate changes the generated `MemberNames.All`.
    [Fact]
    public async Task RefusesWhenDeletingTheDuplicateChangesGeneratedCode()
    {
        var solution = ProjectWithGenerator("MemberNames.marker", string.Empty);
        solution = AddDocument(solution, "Order.cs", Order);
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (MemberNames.All != \"Main,Sum,Total\" || Order.Sum(3) != 6) throw new System.Exception(); } }");

        var result = await ReplaceAsync(solution, "Order.cs", "Total", "Order.cs", "Sum", widenAccessibility: false);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    static async Task<RefactoringResult> ReplaceAsync(Solution solution, string keepDocumentName, string keepName, string duplicateDocumentName, string duplicateName, bool widenAccessibility)
    {
        var (keepDocument, keepPosition) = await FindNameAsync(solution, keepDocumentName, keepName);
        var (duplicateDocument, duplicatePosition) = await FindNameAsync(solution, duplicateDocumentName, duplicateName);
        return await ReplaceDuplicateMethodRefactoring.ReplaceAsync(solution, keepDocument, keepPosition, duplicateDocument, duplicatePosition, widenAccessibility, experimental: true, cancellationToken: TestContext.Current.CancellationToken);
    }

    static async Task<(DocumentId Document, int Position)> FindNameAsync(Solution solution, string documentName, string name)
    {
        var document = solution.Projects.SelectMany(project => project.Documents).First(document => document.Name == documentName);
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        return (document.Id, text.IndexOf(name + "(", StringComparison.Ordinal));
    }

    static async Task<string> TextAsync(Solution solution, string documentName)
    {
        var document = solution.Projects.SelectMany(project => project.Documents).First(document => document.Name == documentName);
        return (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
    }
}
