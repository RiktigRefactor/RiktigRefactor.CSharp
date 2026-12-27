using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the replace-condition-with-known-value command on a small project on disk.</summary>
public class ReplaceConditionWithKnownValueCommandTests
{
    const string Program = """
        class Program
        {
            static int Main(string[] args)
            {
                var count = args.Length;
                if (count == 0)
                {
                    return count != 0 ? 1 : 0;
                }

                return count;
            }
        }

        """;

    [Fact]
    public async Task ApplyWritesTheConstantAndTheCommitMessageNamesTheMethod()
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await RunAsync(project, "8:20", "8:30");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Equal(Program.Replace("count != 0", "false", StringComparison.Ordinal), project.ReadProgram());
        Assert.Contains(". r Replace Condition with Known Value in `Program.Main`", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARefusalWritesNothing()
    {
        using var project = new SampleProject(Program);

        var (exitCode, _, error) = await RunAsync(project, "6:13", "6:23");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("condition-not-known", error, StringComparison.Ordinal);
        Assert.Equal(Program, project.ReadProgram());
    }

    static Task<(int ExitCode, string Output, string Error)> RunAsync(SampleProject project, string from, string to)
        => CommandLineRun.RunAsync("replace-condition-with-known-value", "--workspace", project.Workspace, "--file", project.ProgramFile, "--from", from, "--to", to, "--apply", "--commit-message");
}
