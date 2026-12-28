using System.Text.Json;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using RiktigRefactor.CSharp.Tool.Batches;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Several refactorings together, whose locations all refer to the files as they are before.</summary>
public class BatchTests
{
    const string Source = """
        class Program
        {
            static int Total(int price, int count)
            {
                var sum = price * count;
                var tax = sum / 5;
                return sum + tax;
            }

            static int Twice(int number) => number * 2;

            static void Main()
            {
                if (Total(2, 5) != 12 || Twice(3) != 6)
                {
                    throw new System.Exception("Wrong.");
                }
            }
        }

        """;

    [Fact]
    public async Task AnExtractionUsesTheNamesThatRenamesGive()
    {
        var after = await ApplyAsync(
            Source,
            ExtractVariable(@"return (sum \+ tax);", "total"),
            Rename("var (sum) =", "net"),
            Rename("int (price),", "unitPrice"));

        Assert.Contains("static int Total(int unitPrice, int count)", after);
        Assert.Contains("var total = net + tax;", after);
        Assert.Contains("return total;", after);
    }

    [Fact]
    public async Task NamesCanBeSwapped()
    {
        var after = await ApplyAsync(Source, Rename("var (sum) =", "tax"), Rename("var (tax) =", "sum"));

        Assert.Contains("var tax = price * count;", after);
        Assert.Contains("var sum = tax / 5;", after);
    }

    [Fact]
    public async Task ASwapThatIsRefusedSaysWhyTemporaryNamesDoNotHelp()
    {
        const string TemporaryNameIsTaken = """
            class Program
            {
                static void Main()
                {
                    var sum = 1;
                    var tax = 2;
                    var riktigTemporary0 = 3;
                    System.Console.Write(sum + tax + riktigTemporary0);
                }
            }

            """;

        var results = await RunAsync(TemporaryNameIsTaken, Rename("var (sum) =", "tax"), Rename("var (tax) =", "sum"));

        Assert.All(results, result => Assert.Contains(
            "By way of temporary names, renaming line 1 to `riktigTemporary0` fails: Renaming `sum` to `riktigTemporary0` would introduce compile errors (CS0128)",
            Assert.Single(result.Result.Reasons).Message,
            StringComparison.Ordinal));
    }

    [Fact]
    public async Task NamesCanGoRound()
    {
        var after = await ApplyAsync(Source, Rename("var (sum) =", "tax"), Rename("var (tax) =", "price"), Rename("int (price),", "sum"));

        Assert.Contains("static int Total(int sum, int count)", after);
        Assert.Contains("var tax = sum * count;", after);
        Assert.Contains("var price = tax / 5;", after);
    }

    [Fact]
    public async Task ARenameCanTakeANameThatAnotherFrees()
    {
        var after = await ApplyAsync(Source, Rename("var (sum) =", "tax"), Rename("var (tax) =", "fee"));

        Assert.Contains("var tax = price * count;", after);
        Assert.Contains("var fee = tax / 5;", after);
    }

    [Fact]
    public async Task TwoRenamesToOneNameConflict()
    {
        var results = await RunAsync(Source, Rename("var (sum) =", "amount"), Rename("var (tax) =", "amount"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
    }

    [Fact]
    public async Task TwoRenamesOfOneSymbolConflict()
    {
        var results = await RunAsync(Source, Rename("var (sum) =", "net"), Rename("return (sum)", "gross"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchEditsOverlap, 1);
    }

    [Fact]
    public async Task OfTwoThatConflictTheLaterOneIsRefusedThoughRenamesComeFirst()
    {
        var results = await RunAsync(Source, ExtractVariable(@"return (sum \+ tax);", "total"), Rename("var (sum) =", "total"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
    }

    [Fact]
    public async Task ExtractionsInOneFunctionAreAllMade()
    {
        var after = await ApplyAsync(Source, ExtractMethod(@"return (sum \+ tax);", "Combine"), ExtractVariable(@"var sum = (price \* count);", "product"));

        Assert.Contains("return Combine(sum, tax);", after);
        Assert.Contains("var product = price * count;", after);
    }

    [Fact]
    public async Task AnExtractionInsideAnotherConflicts()
    {
        var results = await RunAsync(Source, ExtractMethod(@"(var tax.*?return sum \+ tax;)", "Rest"), ExtractVariable("(sum / 5)", "fifth"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
    }

    [Fact]
    public async Task AnActionThatMakesAnotherOccurrenceConflictsWithOneThatReplacesAll()
    {
        const string Repeated = """
            class Program
            {
                static void Main()
                {
                    var size = 3;
                    var two = 2;
                    var first = size * 2;
                    var second = size * two;
                    System.Console.Write(first + second);
                }
            }

            """;

        var results = await RunAsync(
            Repeated,
            Action("inline-variable", "var (two) =", "\"experimental\": true"),
            Action("extract-variable", @"= (size \* 2);", "\"newName\": \"area\", \"allOccurrences\": true, \"experimental\": true"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
    }

    [Fact]
    public async Task AnActionThatIsRefusedAloneKeepsItsOwnReason()
    {
        var results = await RunAsync(Source, Rename("var (sum) =", "class"), Rename("var (tax) =", "fee"));

        Assert.Equal(RefusalCodes.InvalidIdentifier, Assert.Single(results[0].Result.Reasons).Code);
        Assert.Empty(results[0].ConflictsWith);
        Assert.Equal(RefactoringStatus.Success, results[1].Result.Status);
    }

    /// <summary>With the names swapped, the reordering would mean the other parameter.</summary>
    [Fact]
    public async Task ARenameConflictsWithAnOptionThatNamesTheParameter()
    {
        var results = await RunAsync(
            Source,
            Rename("int (price),", "count"),
            Rename("int (count)\\)", "price"),
            Action("reorder-parameters", @"int (Total)\(", "\"parameters\": [\"count\", \"price\"], \"experimental\": true"));

        AssertConflict(results, refused: 2, RefusalCodes.BatchSemanticConflict, 1, 2);
        Assert.Contains("its options name `price`", results[2].Result.Reasons[0].Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARefusedRenameSaysThatTheOtherActionFailsAfterIt()
    {
        var results = await RunAsync(
            Source,
            Action("reorder-parameters", @"int (Total)\(", "\"parameters\": [\"count\", \"price\"], \"experimental\": true"),
            Rename("int (price),", "unitPrice"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
        Assert.StartsWith("After the action, line 1 is refused:", results[1].Result.Reasons[0].Message, StringComparison.Ordinal);
    }

    /// <summary>Otherwise a new class would get the old name.</summary>
    [Theory]
    [InlineData("static class (Rates)", "Tools", "Shop.Rates")]
    [InlineData("static class (Rates)", "Fees", "Shop.Fees")]
    public async Task ARenameConflictsWithAnOptionThatNamesTheClass(string pattern, string newName, string target)
    {
        const string Classes = """
            namespace Shop;

            static class Rates
            {
                public static int Tax => 5;
            }

            class Program
            {
                static int Twice(int number) => number * 2;

                static void Main() => System.Console.Write(Twice(Rates.Tax));
            }

            """;

        var results = await RunAsync(
            Classes,
            Rename(pattern, newName),
            Action("move-static-member", @"int (Twice)\(", $"\"target\": \"{target}\", \"createTarget\": true, \"widenAccessibility\": true, \"experimental\": true"));

        AssertConflict(results, refused: 1, RefusalCodes.BatchSemanticConflict, 1);
    }

    [Fact]
    public async Task ARenameConflictsWithAnOptionThatNamesALocal()
    {
        var results = await RunAsync(
            Source,
            Rename("int (number)\\)", "value"),
            Action("inline-function", @"int (Twice)\(", "\"inlineAll\": true, \"newLocalNames\": { \"number\": \"three\" }, \"experimental\": true"));

        Assert.Equal(RefactoringStatus.Refused, results[1].Result.Status);
    }

    [Fact]
    public async Task ARenameOfSomethingElseDoesNotConflictWithNamesInOptions()
    {
        var after = await ApplyAsync(
            Source,
            Rename("var (sum) =", "net"),
            Action("reorder-parameters", @"int (Total)\(", "\"parameters\": [\"count\", \"price\"], \"experimental\": true"));

        Assert.Contains("static int Total(int count, int price)", after);
        Assert.Contains("var net = price * count;", after);
    }

    [Fact]
    public async Task TheEditsOfTheActionsMakeTheResultFromTheOriginalFile()
    {
        var actions = Actions(ExtractMethod(@"return (sum \+ tax);", "Combine"), Rename("var (sum) =", "tax"), Rename("var (tax) =", "sum"), ExtractVariable(@"var sum = (price \* count);", "product"));
        var run = new BatchRun(TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Source }), actions, TestContext.Current.CancellationToken);

        var results = await run.RunAsync();

        var after = (await TestWorkspace.ReadFilesAsync(run.Solution!))["Program.cs"];
        Assert.Equal(after, CaseFiles.ApplyEdits(Source, run.Edits));
        Assert.Equal(after, CaseFiles.ApplyEdits(Source, results.SelectMany(result => result.Result.Edits)));
        Assert.All(results.Where(result => result.Result.Status == RefactoringStatus.Success), result => Assert.NotEmpty(result.Result.Edits));
    }

    static void AssertConflict(IReadOnlyList<ActionResult> results, int refused, string code, params int[] lines)
    {
        Assert.Equal(code, Assert.Single(results[refused].Result.Reasons).Code);
        Assert.Equal(lines, results[refused].ConflictsWith);
        Assert.All(results.Where((_, index) => index != refused), result => Assert.Equal(RefactoringStatus.Success, result.Result.Status));
    }

    static string Rename(string pattern, string newName) => Action("rename", pattern, $"\"newName\": \"{newName}\"");

    static string ExtractVariable(string pattern, string newName)
        => Action("extract-variable", pattern, $"\"newName\": \"{newName}\", \"experimental\": true");

    static string ExtractMethod(string pattern, string newName) => Action("extract-method", pattern, $"\"newName\": \"{newName}\"");

    static string Action(string refactoring, string pattern, string options)
        => $$"""{ "refactoring": "{{refactoring}}", "location": { "file": "Program.cs", "selectionPattern": {{JsonSerializer.Serialize(pattern)}} }, "options": { {{options}} } }""";

    static IReadOnlyList<BatchAction> Actions(params string[] actions) => BatchParser.ParseLines(string.Join('\n', actions), "Sample.csproj", isExperimentalAllowed: false);

    static async Task<IReadOnlyList<ActionResult>> RunAsync(string source, params string[] actions)
        => await new BatchRun(TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source }), Actions(actions), TestContext.Current.CancellationToken).RunAsync();

    static async Task<string> ApplyAsync(string source, params string[] actions)
    {
        var run = new BatchRun(TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source }), Actions(actions), TestContext.Current.CancellationToken);
        var results = await run.RunAsync();
        Assert.All(results, result => Assert.True(result.Result.Status == RefactoringStatus.Success, string.Join("\n", result.Result.Reasons)));
        var after = await TestWorkspace.ReadFilesAsync(run.Solution!);
        Assert.Null(ProgramRunner.Run(after).Failure);
        return after["Program.cs"];
    }
}
