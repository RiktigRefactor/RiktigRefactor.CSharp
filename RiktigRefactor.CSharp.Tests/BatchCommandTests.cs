using System.Text.Json;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;
using RiktigRefactor.CSharp.Tool.Batches;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>`riktig-cs batch`, which runs the requests in a file together.</summary>
public class BatchCommandTests : IDisposable
{
    const string RenameTotal = """{ "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "int (Total)\\(" }, "options": { "newName": "Price" } }""";
    const string RenameSum = """{ "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "int (Sum)\\(" }, "options": { "newName": "Amount" } }""";
    const string RenameSumToTheSame = """{ "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "int (Sum)\\(" }, "options": { "newName": "Price" } }""";
    const string ExtractFactor = """{ "refactoring": "extract-constant", "location": { "file": "Program.cs", "selectionPattern": "Total\\(int price\\) => price \\* (5);" }, "options": { "newName": "Factor" } }""";

    readonly SampleProject _project = new();

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData("--apply")]
    [InlineData("--json")]
    [InlineData("--help")]
    public async Task TheCommandIsSwitchedOff(string flag)
    {
        var file = this._project.PathOf("actions.jsonl");
        await File.WriteAllTextAsync(file, RenameTotal, TestContext.Current.CancellationToken);

        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("batch", "--workspace", this._project.Workspace, file, flag);

        Assert.Equal((RefactoringCommand.ExitError, string.Empty), (exitCode, output));
        Assert.Equal(BatchSwitch.OffMessage, error.TrimEnd());
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
    }

    [Fact]
    public async Task ApplyWritesAllAndTheMessageHasATrailerForEach()
    {
        var (exitCode, output, error) = await RunAsync([RenameTotal, string.Empty, ExtractFactor], apply: true, json: false, CommitRequest.MessageOnly, isExperimentalAllowed: true);

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("static int Price(int price) => price * Factor;", this._project.ReadProgram());
        Assert.Contains(". r 2 refactorings: Rename, Extract Constant\n\nBehavior-preserving Rename, Extract Constant in 1 file.\n\nRefactor: rename csharp Program.cs:11:16 {\"newName\":\"Price\"}\nRefactor: extract-constant csharp Program.cs:11:44-11:45 {\"newName\":\"Factor\"}\nRefactor-Tool: riktig-cs ", output);
    }

    [Fact]
    public async Task ByDefaultNothingIsAppliedWhenOneIsRefused()
    {
        var (exitCode, output, _) = await RunAsync([RenameTotal, RenameSumToTheSame], apply: true, json: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
        var result = JsonElement.Parse(output);
        Assert.Equal("refused", result.GetProperty("status").GetString());
        Assert.Equal(0, result.GetProperty("edits").GetArrayLength());
        Assert.False(result.TryGetProperty("commit", out _));
        Assert.Equal("success", result.GetProperty("results")[0].GetProperty("status").GetString());
        Assert.Equal(1, result.GetProperty("results")[1].GetProperty("conflictsWith")[0].GetInt32());
    }

    [Fact]
    public async Task BestEffortAppliesTheOthers()
    {
        var (exitCode, output, _) = await RunAsync([RenameTotal, RenameSumToTheSame], apply: true, json: true, isBestEffort: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("static int Price(int price)", this._project.ReadProgram());
        Assert.Equal("partial", JsonElement.Parse(output).GetProperty("status").GetString());
    }

    [Fact]
    public async Task APreviewPrintsTheDiffAndTheRefusals()
    {
        var (exitCode, output, error) = await RunAsync([RenameSum, ExtractFactor], apply: false, json: false, isBestEffort: true);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("+    static int Amount(int price) => price * 5;", output);
        Assert.Contains("Line 2, extract-constant:", error);
        Assert.Contains("Refused (experimental-refactoring)", error);
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
    }

    [Fact]
    public async Task AFileThatOneActionCreatesHasTheChangesOfTheNext()
    {
        const string Move = """{ "refactoring": "move-static-member", "location": { "file": "Program.cs", "selectionPattern": "int (Total)\\(" }, "options": { "target": "Prices", "createTarget": true, "widenAccessibility": true } }""";
        const string RenameParameter = """{ "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "Total\\(int (price)\\)" }, "options": { "newName": "cost" } }""";

        var (exitCode, output, error) = await RunAsync([Move, RenameParameter], apply: true, json: true);

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, output + error);
        Assert.Contains("Total(int cost) => cost * 5;", await File.ReadAllTextAsync(this._project.PathOf("Prices.cs"), TestContext.Current.CancellationToken));
        Assert.Contains("count += Prices.Total(2);", this._project.ReadProgram());
    }

    [Fact]
    public async Task CommitIsRefused()
    {
        var (exitCode, _, error) = await RunAsync([RenameTotal], apply: false, json: false, CommitRequest.Commit);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (commit-unsupported-for-batch)", error);
    }

    [Theory]
    [InlineData("{", "Line 1 is not JSON")]
    [InlineData("""{ "refactoring": "renme", "location": { "file": "Program.cs" } }""", "Line 1: There is no refactoring `renme`.")]
    [InlineData("""{ "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "(Sum)" } }""", "Line 1: The option `newName` is required.")]
    [InlineData("""{ "refactoring": "rename", "workspace": "Other.sln", "location": { "file": "Program.cs" }, "options": { "newName": "a" } }""", "is not that of the batch")]
    [InlineData("", "The batch has no actions.")]
    public async Task AMistakeSaysItsLine(string line, string expected)
    {
        var (exitCode, _, error) = await RunAsync([line], apply: false, json: false);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains(expected, error);
    }

    async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] lines, bool apply, bool json, CommitRequest commit = CommitRequest.None, bool isBestEffort = false, bool isExperimentalAllowed = false)
    {
        var file = this._project.PathOf("actions.jsonl");
        await File.WriteAllTextAsync(file, string.Join('\n', lines), TestContext.Current.CancellationToken);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exitCode = await BatchCommand.RunAsync(new BatchArguments(this._project.Workspace, file, isBestEffort, isExperimentalAllowed, apply, json, commit), output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}
