using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the split-variable command on a small project on disk.</summary>
public class SplitVariableCommandTests
{
    const string Program = """
        class Program
        {
            static int Main()
            {
                var count = 1;
                var sum = count;
                count = 2;
                return sum + count == 3 ? 0 : 1;
            }
        }

        """;

    [Fact]
    public async Task ApplyWritesTheNewVariableAndTheCommitMessageNamesBoth()
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await RunAsync(project, "7:9");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("var second = 2;\n        return sum + second == 3", project.ReadProgram().ReplaceLineEndings("\n"), StringComparison.Ordinal);
        Assert.Contains(". r Split Variable `second` from `Program.Main.count`", output, StringComparison.Ordinal);
        Assert.Contains("""{"newName":"second"}""", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARefusalWritesNothing()
    {
        using var project = new SampleProject(Program);

        var (exitCode, _, error) = await RunAsync(project, "5:13");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("no-symbol", error, StringComparison.Ordinal);
        Assert.Equal(Program, project.ReadProgram());
    }

    static Task<(int ExitCode, string Output, string Error)> RunAsync(SampleProject project, string at)
        => CommandLineRun.RunAsync("split-variable", "--workspace", project.Workspace, "--file", project.ProgramFile, "--at", at, "--new-name", "second", "--apply", "--commit-message");
}
