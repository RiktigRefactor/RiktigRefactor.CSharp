using System.Diagnostics;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Commands whose locations selection markers in the files give.</summary>
public class SelectionMarkerCommandTests : IDisposable
{
    readonly SampleProject _project = new();

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ACursorNeedsNoFileAndApplyRemovesTheMarker()
    {
        Mark("var count", "var /*|*/count");

        var (exitCode, _, error) = await RunAsync("rename", "--new-name", "total", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Equal(SampleProject.Program.Replace("count", "total", StringComparison.Ordinal), this._project.ReadProgram());
    }

    [Fact]
    public async Task APreviewShowsThatTheMarkersGoAndWritesNothing()
    {
        Mark("Total(int price) => price * 5", "Total(int price) => /*[*/price * 5/*]*/");
        var marked = this._project.ReadProgram();

        var (exitCode, output, error) = await RunAsync("extract-method", "--file", this._project.ProgramFile, "--new-name", "Scaled");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("-    static int Total(int price) => /*[*/price * 5/*]*/;", output);
        Assert.Contains("+    static int Total(int price) => Scaled(price);", output);
        Assert.Equal(marked, this._project.ReadProgram());
    }

    [Fact]
    public async Task ALabelGivesTheMethodToKeepInAnotherFile()
    {
        Mark("static int Sum(", "static int /*|*/Sum(");
        File.WriteAllText(this._project.PathOf("Pricing.cs"), "static class Pricing\n{\n    internal static int /*keep:|*/Price(int price) => price * 5;\n}\n");

        var (exitCode, _, error) = await RunAsync("replace-duplicate-method", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("count += Pricing.Price(3);", this._project.ReadProgram());
        Assert.DoesNotContain("/*", File.ReadAllText(this._project.PathOf("Pricing.cs")) + this._project.ReadProgram());
    }

    [Fact]
    public async Task LabelsAddOccurrences()
    {
        Mark("Total(int price) => price * 5", "Total(int price) => price * /*[*/5/*]*/");
        Mark("Sum(int price) => price * 5", "Sum(int price) => price * /*additionalOccurrences:[*/5/*additionalOccurrences:]*/");

        var (exitCode, _, error) = await RunAsync("extract-constant", "--new-name", "Rate", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("Total(int price) => price * Rate;", this._project.ReadProgram());
        Assert.Contains("Sum(int price) => price * Rate;", this._project.ReadProgram());
    }

    // Whoever applies the edits of the JSON has the file with the markers.
    [Fact]
    public async Task TheEditsAreThoseOfTheFileWithTheMarkers()
    {
        Mark("var count", "var /*|*/count");
        var marked = this._project.ReadProgram();

        var (_, output, _) = await RunAsync("rename", "--new-name", "total", "--json");

        Assert.Equal(SampleProject.Program.Replace("count", "total", StringComparison.Ordinal), Apply(marked, output));
    }

    [Fact]
    public async Task ARefusalNamesThePlaceInTheFileWithTheMarkers()
    {
        Mark("static int Total(int price) => price * 5", "static int /*|*/Total(int price) => (int)((dynamic)new Program()).Total(price) * 5");
        var line = this._project.ReadProgram().Split('\n')[10];

        var (exitCode, _, error) = await RunAsync("rename", "--new-name", "Twice");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains($"Program.cs:11:{line.IndexOf("((dynamic)", StringComparison.Ordinal) + 1})", error);
    }

    [Fact]
    public async Task APatternChecksWhatIsMarked()
    {
        Mark("var count", "var /*|*/count");

        var (exitCode, _, error) = await RunAsync("rename", "--selection-pattern", "Total", "--new-name", "total");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("selection-pattern-mismatch", error);
        Assert.Contains("does not match at 5:18, where there is `count`. It matches at 6:18, 11:16.", error);
    }

    // The parent commit has the file with the markers.
    [Fact]
    public async Task TheTrailerOfACommitGivesThePlaceInTheCommittedFile()
    {
        Mark("var count", "var /*|*/count");
        await GitAsync("init", "--quiet");
        await GitAsync("config", "user.name", "Test");
        await GitAsync("config", "user.email", "test@example.com");
        await GitAsync("config", "commit.gpgsign", "false");
        File.WriteAllText(this._project.PathOf(".gitignore"), "obj\n");
        await GitAsync("add", ".");
        await GitAsync("commit", "--quiet", "--message", "Start");

        var (exitCode, _, error) = await RunAsync("rename", "--new-name", "total", "--commit");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("Refactor: rename csharp Program.cs:5:18 ", await GitAsync("log", "-1", "--format=%B"));
    }

    [Fact]
    public async Task APositionLeavesMarkersAlone()
    {
        Mark("static int Sum(", "static int /*|*/Sum(");

        var (exitCode, _, error) = await RunAsync("rename", "--file", this._project.ProgramFile, "--at", "5:13", "--new-name", "total", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("static int /*|*/Sum(", this._project.ReadProgram());
        Assert.Contains("var total = 0;", this._project.ReadProgram());
    }

    [Theory]
    [InlineData("var count", "var count", "needs a `file`")]
    [InlineData("var count = 0", "var /*|*/count = /*|*/0", "Mark one selection")]
    [InlineData("var count", "var /*[*/count/*]*/", "takes a cursor")]
    [InlineData("var count", "var /*|*/count /*keep:|*/", "has no further location `keep`")]
    public async Task AMistakeWithMarkersWritesNothing(string code, string markedCode, string message)
    {
        Mark(code, markedCode);
        var marked = this._project.ReadProgram();

        var (exitCode, _, error) = await RunAsync("rename", "--new-name", "total", "--apply");

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains(message, error);
        Assert.Equal(marked, this._project.ReadProgram());
    }

    [Theory]
    [InlineData("The option `keep` is required.")]
    [InlineData("so mark the other locations in it too", "--keep-at", "11:16")]
    public async Task TheMethodToKeepIsMarkedToo(string message, params string[] keep)
    {
        Mark("static int Sum(", "static int /*|*/Sum(");

        var (exitCode, _, error) = await RunAsync(["replace-duplicate-method", .. keep]);

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains(message, error);
    }

    [Fact]
    public async Task ARequestDoesNotReadMarkers()
    {
        Mark("var count", "var /*|*/count");
        var request = JsonSerializer.Serialize(new { refactoring = "rename", workspace = this._project.Workspace, location = new { file = "Program.cs" }, options = new { newName = "total" } });
        File.WriteAllText(this._project.PathOf("request.json"), request);

        var (exitCode, _, error) = await ExperimentalRefactoringsTests.RunToolAsync("request", this._project.PathOf("request.json"));

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("The location needs a position", error);
    }

    void Mark(string code, string markedCode)
        => File.WriteAllText(this._project.ProgramFile, this._project.ReadProgram().Replace(code, markedCode, StringComparison.Ordinal));

    Task<(int ExitCode, string Output, string Error)> RunAsync(string refactoring, params string[] arguments)
        => RunAsync([refactoring, .. arguments]);

    Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
        => CommandLineRun.RunAsync(arguments[0], ["--workspace", this._project.Workspace, .. arguments[1..]]);

    async Task<string> GitAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("git", arguments) { WorkingDirectory = Path.GetDirectoryName(this._project.Workspace), RedirectStandardOutput = true };
        using var process = Process.Start(start)!;
        var output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, process.ExitCode);
        return output;
    }

    static string Apply(string text, string json)
    {
        using var document = JsonDocument.Parse(json);
        int Offset(JsonElement position) => text.Split('\n').Take(position.GetProperty("line").GetInt32() - 1).Sum(line => line.Length + 1) + position.GetProperty("column").GetInt32() - 1;
        var edits = document.RootElement.GetProperty("edits").EnumerateArray()
            .Select(edit => (Start: Offset(edit.GetProperty("start")), End: Offset(edit.GetProperty("end")), NewText: edit.GetProperty("newText").GetString()!))
            .OrderByDescending(edit => edit.Start);
        return edits.Aggregate(text, (current, edit) => current[..edit.Start] + edit.NewText + current[edit.End..]);
    }
}
