using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the introduce-empty-conditional command on a small project on disk.</summary>
public class IntroduceEmptyConditionalCommandTests
{
    const string Program = """
        class Program
        {
            static int Main(string[] args)
            {
                var count = args.Length;
                return count;
            }
        }

        """;

    [Fact]
    public async Task ApplyWritesTheIfAndTheCommitMessageNamesTheMethod()
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await RunAsync(project, "count == 0");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("        if (count == 0)\n        {\n        }\n        else\n        {\n        }\n        return count;", project.ReadProgram().ReplaceLineEndings("\n"), StringComparison.Ordinal);
        Assert.Contains(". r Introduce Empty Conditional in `Program.Main`", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARefusalWritesNothing()
    {
        using var project = new SampleProject(Program);

        var (exitCode, _, error) = await RunAsync(project, "count > 0");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("unsupported-condition", error, StringComparison.Ordinal);
        Assert.Equal(Program, project.ReadProgram());
    }

    static Task<(int ExitCode, string Output, string Error)> RunAsync(SampleProject project, string condition)
        => CommandLineRun.RunAsync("introduce-empty-conditional", "--workspace", project.Workspace, "--file", project.ProgramFile, "--at", "6:9", "--condition", condition, "--apply", "--commit-message");
}
