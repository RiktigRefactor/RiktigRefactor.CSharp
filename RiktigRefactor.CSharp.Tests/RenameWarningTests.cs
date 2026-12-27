using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RenameWarningTests
{
    const string Source = """
        class Program
        {
            static void Main()
            {
                var /*|*/count = 1;
                var label = "count";
                System.Console.WriteLine(label + count);
            }
        }
        """;

    [Fact]
    public async Task WarnsWhenAStringEqualsTheOldName()
    {
        var result = await RenameAsync("total");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal(WarningCodes.StringMatchesOldName, warning.Code);
        Assert.Equal(new Position(6, 21), warning.Location!.Start);
    }

    [Fact]
    public async Task RenamingToTheSameNameChangesNothing()
    {
        var result = await RenameAsync("count");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.Empty(result.Edits);
    }

    [Fact]
    public async Task WarnsAtAFullNameWhenReflectionIsAllowed()
    {
        const string source = "namespace App;\nclass Order { }\nclass Program\n{\n    static void Main()\n    {\n        string[] names = { \"App.Order\" };\n    }\n}\n";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source });
        var document = TestWorkspace.FindDocument(solution, "Program.cs");

        var allowed = await RenameRefactoring.RenameAsync(solution, document, source.IndexOf("Order", StringComparison.Ordinal), "Purchase", allowReflectionAccess: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, allowed.Status);
        Assert.Equal(new Position(7, 28), Assert.Single(allowed.Warnings, warning => warning.Code == WarningCodes.DynamicAccess).Location!.Start);
    }

    [Theory]
    [InlineData("dynamic program = new Program(); program.Twice();", 6)]
    [InlineData("typeof(Program).GetMethod(\"Twice\");", 6)]
    [InlineData("typeof(Program).GetMethod(\"Double\");", 6)]
    public async Task WarnsAtEachLookupWhenDynamicAccessIsAllowed(string statement, int line)
    {
        var source = "class Program\n{\n    public void Twice() { }\n    static void Main()\n    {\n        " + statement + "\n    }\n}\n";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source });
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        var position = source.IndexOf("Twice", StringComparison.Ordinal);

        var refused = await RenameRefactoring.RenameAsync(solution, document, position, "Double", cancellationToken: TestContext.Current.CancellationToken);
        var allowed = await RenameRefactoring.RenameAsync(solution, document, position, "Double", allowDynamicAccess: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.DynamicAccessPossible, Assert.Single(refused.Reasons).Code);
        Assert.Contains("--allow-dynamic-access", refused.Reasons[0].Suggestion, StringComparison.Ordinal);
        Assert.Equal(RefactoringStatus.Success, allowed.Status);
        Assert.Equal(line, allowed.Warnings.First(warning => warning.Code == WarningCodes.DynamicAccess).Location!.Start.Line);
    }

    [Theory]
    [InlineData("dynamic program = new Program(); program.Twice();", true, false)]
    [InlineData("typeof(Program).GetMethod(\"Twice\");", false, true)]
    [InlineData("dynamic program = typeof(Program).GetMethod(\"Twice\")!; program.Double();", true, true)]
    public async Task EachKindOfDynamicAccessHasAnOption(string statement, bool needsDynamicBinding, bool needsReflection)
    {
        var source = "class Program\n{\n    public void Twice() { }\n    static void Main()\n    {\n        " + statement + "\n    }\n}\n";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source });
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        var position = source.IndexOf("Twice", StringComparison.Ordinal);

        foreach (var (allowsDynamicBinding, allowsReflection) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var result = await RenameRefactoring.RenameAsync(solution, document, position, "Double", allowDynamicBindingAccess: allowsDynamicBinding, allowReflectionAccess: allowsReflection, cancellationToken: TestContext.Current.CancellationToken);

            var isAllowed = (allowsDynamicBinding || !needsDynamicBinding) && (allowsReflection || !needsReflection);
            Assert.Equal(isAllowed ? RefactoringStatus.Success : RefactoringStatus.Refused, result.Status);
            var missing = allowsReflection || !needsReflection ? "--allow-dynamic-binding-access" : "--allow-reflection-access";
            Assert.All(result.Reasons, reason => Assert.Contains(needsDynamicBinding && !allowsDynamicBinding ? "--allow-dynamic-binding-access" : missing, reason.Suggestion, StringComparison.Ordinal));
        }
    }

    static async Task<RefactoringResult> RenameAsync(string newName)
    {
        var (files, selection) = SelectionMarkers.Strip(new Dictionary<string, string> { ["Program.cs"] = Source });
        var solution = TestWorkspace.CreateSolution(files);
        var documentId = TestWorkspace.FindDocument(solution, selection.File);
        return await RenameRefactoring.RenameAsync(solution, documentId, selection.Start, newName, cancellationToken: TestContext.Current.CancellationToken);
    }
}
