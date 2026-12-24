using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Move Static Member in workspaces the case format can't express: linked files and source generators.</summary>
public class MoveStaticMemberWorkspaceTests
{
    const string Shared = """
        public static class Order
        {
            public static int Tax(int amount) => amount / 4;

            public static int Total(int amount) => amount + Tax(amount);
        }

        public static class Pricing
        {
        }
        """;

    const string Pricing = """
        public static class Order
        {
            public static int Tax(int amount) => amount / 4;
        }

        public static class Pricing
        {
        }
        """;

    // Each project would need the new file, and only the one it was created in would be checked with it.
    [Fact]
    public async Task RefusesToCreateTheTargetFromAFileLinkedIntoTwoProjects()
    {
        var solution = LinkedIntoTwoProjects(Shared);

        var result = await MoveAsync(solution, "Shared.cs", "Tax", "Billing", createTarget: true);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task MovesWithinAFileLinkedIntoTwoProjectsInBoth()
    {
        var solution = LinkedIntoTwoProjects(Shared);

        var result = await MoveAsync(solution, "Shared.cs", "Tax", "Pricing", createTarget: false);

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.Single(result.NewSolution!.Projects.SelectMany(project => project.Documents).Select(document => document.GetTextAsync(TestContext.Current.CancellationToken).Result.ToString()).Distinct());
    }

    // The generator lists every class, so a new class changes the generated `TypeNames.All`.
    [Fact]
    public async Task RefusesToCreateATargetThatChangesGeneratedCode()
    {
        var solution = ProjectWithGenerator("TypeNames.marker", string.Empty);
        solution = AddDocument(solution, "Order.cs", "public static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (TypeNames.All != \"Order,Program\" || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await MoveAsync(solution, "Order.cs", "Tax", "Pricing", createTarget: true);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesToCreateATargetForAMemberDeclaredInGeneratedCode()
    {
        var solution = ProjectWithGenerator("Generated.txt", "public static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await MoveAsync(solution, "Program.cs", "Tax", "Pricing", createTarget: true);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
    }

    // Generated code can't be edited, so its reference would be left naming the old type.
    [Theory]
    [InlineData("Pricing", false)]
    [InlineData("Billing", true)]
    public async Task RefusesWhenGeneratedCodeRefersToTheMember(string target, bool createTarget)
    {
        var solution = PricingCalledFromGeneratedCode();

        var result = await MoveAsync(solution, "Order.cs", "Tax", target, createTarget);

        Assert.Equal(RefusalCodes.NotMovable, Assert.Single(result.Reasons).Code);
    }

    [Theory]
    [InlineData("Pricing", false)]
    [InlineData("Billing", true)]
    public async Task NaiveMoveSkipsTheReferenceInGeneratedCode(string target, bool createTarget)
    {
        var solution = PricingCalledFromGeneratedCode();
        var order = solution.Projects.Single().Documents.Single(document => document.Name == "Order.cs");
        var position = (await order.GetTextAsync(TestContext.Current.CancellationToken)).ToString().IndexOf("Tax(", StringComparison.Ordinal);

        var moved = await NaiveMoveStaticMember.MoveAsync(solution, order.Id, position, target, widenAccessibility: false, createTarget);

        var program = moved.Projects.Single().Documents.Single(document => document.Name == "Program.cs");
        Assert.Contains($"{target}.Tax(8)", (await program.GetTextAsync(TestContext.Current.CancellationToken)).ToString(), StringComparison.Ordinal);
    }

    // An extension method call doesn't name the type, so it needs no edit.
    [Fact]
    public async Task MovesAnExtensionMethodThatGeneratedCodeCallsOnAValue()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => 3.Twice(); }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Twice(this int value) => 2 * value; } static class Pricing { }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 6) throw new System.Exception(); } }");
        var order = solution.Projects.Single().Documents.Single(document => document.Name == "Order.cs");
        var position = (await order.GetTextAsync(TestContext.Current.CancellationToken)).ToString().IndexOf("Twice(", StringComparison.Ordinal);

        var result = await MoveStaticMemberRefactoring.MoveAsync(solution, order.Id, position, "Pricing", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    static Solution PricingCalledFromGeneratedCode()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Tax(8); }");
        solution = AddDocument(solution, "Order.cs", Pricing);
        return AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 2 || Order.Tax(8) != 2) throw new System.Exception(); } }");
    }

    static async Task<RefactoringResult> MoveAsync(Solution solution, string documentName, string name, string target, bool createTarget)
    {
        var document = solution.Projects.SelectMany(project => project.Documents).First(document => document.Name == documentName);
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var position = text.IndexOf(" " + name + "(", StringComparison.Ordinal) + 1;
        return await MoveStaticMemberRefactoring.MoveAsync(solution, document.Id, position, target, createTarget: createTarget, cancellationToken: TestContext.Current.CancellationToken);
    }
}
