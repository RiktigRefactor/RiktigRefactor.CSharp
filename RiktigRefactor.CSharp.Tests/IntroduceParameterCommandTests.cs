using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the introduce-parameter command on a small project on disk.</summary>
public class IntroduceParameterCommandTests
{
    const string Program = """
        class Program
        {
            static int Total(int price) => price * 3;

            static int Main() => Total(2) - 6;
        }

        """;

    [Fact]
    public async Task ApplyChangesTheCallsAndTheCommitMessageNamesTheMethod()
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await RunAsync(project, "3:44");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("static int Total(int price, int tax) => price * tax;", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains("Total(2, 3) - 6", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains(". r Introduce Parameter `tax` in `Program.Total`", output, StringComparison.Ordinal);
        Assert.Contains("""{"newName":"tax"}""", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ADefaultValueLeavesTheCalls()
    {
        using var project = new SampleProject(Program);

        var (exitCode, _, error) = await RunAsync(project, "3:44", "--use-default-value");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(Program.Replace("(int price) => price * 3", "(int price, int tax = 3) => price * tax", StringComparison.Ordinal), project.ReadProgram());
    }

    [Fact]
    public async Task ARefusalWritesNothing()
    {
        using var project = new SampleProject(Program);

        var (exitCode, _, error) = await RunAsync(project, "3:43");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("invalid-selection", error, StringComparison.Ordinal);
        Assert.Equal(Program, project.ReadProgram());
    }

    static Task<(int ExitCode, string Output, string Error)> RunAsync(SampleProject project, string from, params string[] options)
        => CommandLineRun.RunAsync("introduce-parameter", ["--workspace", project.Workspace, "--file", project.ProgramFile, "--from", from, "--to", "3:45", "--new-name", "tax", "--apply", "--commit-message", .. options]);
}
