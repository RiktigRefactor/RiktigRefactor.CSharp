using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the remove-unused-returned-value command on a small project on disk.</summary>
public class RemoveUnusedReturnedValueCommandTests
{
    const string Program = """
        class Program
        {
            static (int, int) Both(int number)
            {
                return (number, number * 2);
            }

            static int Main()
            {
                var (once, twice) = Both(2);
                return twice - 4;
            }
        }

        """;

    [Theory]
    [InlineData("5:17", "number")]
    [InlineData("10:14", "once")]
    public async Task ApplyChangesTheCallerAndTheCommitMessageNamesTheValue(string at, string value)
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await CommandLineRun.RunAsync("remove-unused-returned-value", "--workspace", project.Workspace, "--file", project.ProgramFile, "--at", at, "--apply", "--commit-message");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("static int Both(int number)", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains("return number * 2;", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains("var twice = Both(2);", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains($". r Remove Unused Returned Value `{value}` of `Program.Both`", output, StringComparison.Ordinal);
    }
}
