using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>`riktig-cs request`, which takes a request of the protocol as JSON.</summary>
public class RequestCommandTests : IDisposable
{
    readonly SampleProject _project = new();

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ItRunsTheRequestWithFilesRelativeToTheWorkspace()
    {
        var (exitCode, output, error) = await RunAsync(
            """
            "refactoring": "extract-constant",
            "location": { "file": "Program.cs", "selectionPattern": "Total\\(int price\\) => price \\* (5);" },
            "options": { "newName": "Factor", "experimental": true, "additionalOccurrences": [ { "start": { "line": 13, "column": 42 }, "end": { "line": 13, "column": 43 } } ] }
            """,
            "--apply",
            "--json");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        using var result = JsonDocument.Parse(output);
        Assert.Equal("success", result.RootElement.GetProperty("status").GetString());
        Assert.Contains("static int Sum(int price) => price * Factor;", this._project.ReadProgram());
    }

    [Fact]
    public async Task AnExperimentalRefactoringIsRefusedWithoutTheOption()
    {
        var (exitCode, _, error) = await RunAsync(
            """
            "refactoring": "make-method-static",
            "location": { "file": "Program.cs", "selectionPattern": "(absent)" }
            """);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("Refused (experimental-refactoring)", error);
        Assert.Contains("options.experimental: true", error);
    }

    [Theory]
    [InlineData("""   "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "(absent)" }   """, "newName")]
    [InlineData("""   "refactoring": "rename", "location": { "file": "Program.cs" }, "options": { "newname": "a" }   """, "newname")]
    [InlineData("""   "refactoring": "rename", "location": { "file": "Program.cs", "at": "1:1" }, "options": { "newName": "a" }   """, "`at`")]
    [InlineData("""   "refactoring": "rename", "location": { "file": "Program.cs", "selectionPattern": "(absent)" }, "options": { "newName": 5 }   """, "newName")]
    [InlineData("""   "refactoring": "rename", "location": { "file": "Other.cs", "selectionPattern": "(absent)" }, "options": { "newName": "a" }   """, "not part of the workspace")]
    [InlineData("""   "refactoring": "renme", "location": { "file": "Program.cs" }   """, "renme")]
    [InlineData("""   "refactoring": "rename" """, "location")]
    [InlineData("""   "refactoring": """, "not JSON")]
    public async Task AMistakeInTheRequestSaysWhatToCorrect(string members, string expected)
    {
        var (exitCode, output, error) = await RunAsync(members);

        Assert.Equal((RefactoringCommand.ExitError, string.Empty), (exitCode, output));
        Assert.Contains(expected, error);
        Assert.DoesNotContain("This is a bug", error);
    }

    Task<(int ExitCode, string Output, string Error)> RunAsync(string members, params string[] flags)
    {
        var workspace = JsonSerializer.Serialize(this._project.Workspace);
        var request = this._project.PathOf("request.json");
        File.WriteAllText(request, $"{{ \"workspace\": {workspace}, {members} }}");
        return ExperimentalRefactoringsTests.RunToolAsync(["request", request, .. flags]);
    }
}
