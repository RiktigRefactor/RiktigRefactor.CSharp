using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>`--selection-pattern` and `--range`, through the built tool.</summary>
public class SelectionPatternCommandTests : IDisposable
{
    readonly SampleProject _project = new();

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task APatternAloneFindsTheCursor()
    {
        var (exitCode, _, error) = await RunAsync("rename", "--selection-pattern", @"var (count) =", "--new-name", "total", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("total += Total(2);", this._project.ReadProgram());
    }

    [Theory]
    [InlineData("selection-pattern-mismatch", "--at", "5:13", "--selection-pattern", "Total")]
    [InlineData("selection-pattern-mismatch", "--at", "5:13", "--selection-pattern", "coun")]
    [InlineData("selection-pattern-mismatch", "--selection-pattern", "var (cou)nt")]
    [InlineData("pattern-ambiguous", "--selection-pattern", "(count)")]
    [InlineData("pattern-not-found", "--selection-pattern", "(absent)")]
    [InlineData("invalid-selection-pattern", "--selection-pattern", "(var) (count)")]
    [InlineData("invalid-selection-pattern", "--selection-pattern", "var count")]
    [InlineData("invalid-selection-pattern", "--at", "5:13", "--selection-pattern", "(count")]
    public async Task APatternThatDoesNotFitIsRefusedAndNothingIsWritten(string code, params string[] location)
    {
        var (exitCode, _, error) = await RunAsync(["rename", .. location, "--new-name", "total", "--apply"]);

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains($"Refused ({code})", error);
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
    }

    [Theory]
    [InlineData("--range", "11:36-11:45")]
    [InlineData("--from", "11:36", "--to", "11:45")]
    [InlineData("--selection-pattern", @"Total\(int price\) => (price \* 5);")]
    [InlineData("--range", "11:36-11:45", "--selection-pattern", @"price \* 5")]
    public async Task ARangeIsGivenByPositionsOrByAPattern(params string[] location)
    {
        await this._project.RestoreAsync();

        var (exitCode, output, error) = await RunAsync(["extract-method", .. location, "--new-name", "Scaled"]);

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("static int Total(int price) => Scaled(price);", output);
    }

    [Fact]
    public async Task APatternSeesEveryLineBreakAsANewline()
    {
        File.WriteAllText(this._project.ProgramFile, SampleProject.Program.ReplaceLineEndings("\r\n"));

        var (exitCode, _, error) = await RunAsync("rename", "--selection-pattern", "static int Main\\(\\)\n    \\{\n        var (count)", "--new-name", "total", "--apply");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("total += Sum(3);\r\n", this._project.ReadProgram());
    }

    [Theory]
    [InlineData("--at", "99:1")]
    [InlineData("--at", "1:99")]
    [InlineData]
    public async Task APositionOutsideTheFileOrNoLocationIsAMistake(params string[] location)
    {
        var (exitCode, output, error) = await RunAsync(["rename", .. location, "--new-name", "total"]);

        Assert.Equal((RefactoringCommand.ExitError, string.Empty), (exitCode, output));
        Assert.DoesNotContain("This is a bug", error);
    }

    [Fact]
    public async Task AnUnknownOptionIsAUsageError()
    {
        var (exitCode, _, error) = await RunAsync("rename", "--at", "5:13", "--new-name", "total", "--bogus");

        Assert.Equal(RefactoringCommand.ExitError, exitCode);
        Assert.Contains("--bogus", error);
        Assert.DoesNotContain("This is a bug", error);
    }

    [Fact]
    public async Task FurtherLocationsAreGivenByPatterns()
    {
        var (exitCode, output, error) = await RunAsync("replace-duplicate-method", "--experimental", "--selection-pattern", @"int (Sum)\(", "--keep-selection-pattern", @"int (Total)\(");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("count += Total(3);", output);
    }

    [Fact]
    public async Task FurtherOccurrencesAreGivenByPatterns()
    {
        var (exitCode, output, error) = await RunAsync(
            "extract-constant",
            "--experimental",
            "--selection-pattern",
            @"Total\(int price\) => price \* (5);",
            "--also-selection-pattern",
            @"Sum\(int price\) => price \* (5);",
            "--new-name",
            "Factor");

        Assert.Equal((RefactoringCommand.ExitSuccess, string.Empty), (exitCode, error));
        Assert.Contains("static int Total(int price) => price * Factor;", output);
        Assert.Contains("static int Sum(int price) => price * Factor;", output);
    }

    Task<(int ExitCode, string Output, string Error)> RunAsync(params string[] arguments)
        => ExperimentalRefactoringsTests.RunToolAsync([arguments[0], "--workspace", this._project.Workspace, "--file", this._project.ProgramFile, .. arguments[1..]]);
}
