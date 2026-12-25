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

    static async Task<RefactoringResult> RenameAsync(string newName)
    {
        var (files, selection) = SelectionMarkers.Strip(new Dictionary<string, string> { ["Program.cs"] = Source });
        var solution = TestWorkspace.CreateSolution(files);
        var documentId = TestWorkspace.FindDocument(solution, selection.File);
        return await RenameRefactoring.RenameAsync(solution, documentId, selection.Start, newName, cancellationToken: TestContext.Current.CancellationToken);
    }
}
