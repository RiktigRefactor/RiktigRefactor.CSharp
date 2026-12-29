using System.Diagnostics;
using System.Text.RegularExpressions;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs the change-comment and remove-comment commands on a small project on disk.</summary>
public class ChangeCommentCommandTests
{
    const string Program = """
        // The program.

        enum Size
        {
            // the default
            Small,
        }

        /// <summary>Does it.</summary>
        class Program
        {
            // how many
            [System.Diagnostics.CodeAnalysis.SuppressMessage("A", "B")]
            // still used
            static int count = 0;

            // stands alone

            static int Main()
            {
                int Local() /* a function */ => count;
                return Local(); // done
            }
        }

        """;

    static readonly string WithComment = SampleProject.Program.Replace("Total(int price) => price * 5;", "Total(int price) => price * 5; // five each", StringComparison.Ordinal);

    [Theory]
    [InlineData("// The program.", "Program.cs")]
    [InlineData("// the default", "Size.Small")]
    [InlineData("/// <summary>Does it.</summary>", "Program")]
    [InlineData("// how many", "Program.count")]
    [InlineData("// still used", "Program.count")]
    [InlineData("// stands alone", "Program")]
    [InlineData("/* a function */", "Program.Main")]
    [InlineData("// done", "Program.Main")]
    public async Task TheCommitMessageNamesTheDeclarationBelowOrAroundTheComment(string comment, string named)
    {
        using var project = new SampleProject(Program);

        var (exitCode, output, error) = await RunAsync(project, "remove-comment", comment, "--commit-message");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains($". c Remove Comment in `{named}`\n\nBehavior-preserving Remove Comment in 1 file.\n", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ApplyWritesTheNewCommentAndTheTrailerHasItsText()
    {
        using var project = new SampleProject(WithComment);

        var (exitCode, output, error) = await RunAsync(project, "change-comment", "// five each", "--new-text", "// NOSONAR", "--apply", "--commit-message");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("price * 5; // NOSONAR\n", project.ReadProgram(), StringComparison.Ordinal);
        Assert.Contains("Other tools may be affected: warned tool-may-read-comment.", output, StringComparison.Ordinal);
        Assert.Contains("""{"newText":"// NOSONAR"}""", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheNewTextCanComeFromStandardInput()
    {
        using var project = new SampleProject(WithComment);
        var start = new ProcessStartInfo("dotnet", [typeof(RefactoringCommand).Assembly.Location, "change-comment", "--experimental", "--workspace", project.Workspace, "--file", project.ProgramFile, "--selection-pattern", "(// five each)", "--new-text", "-", "--apply"])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var process = Process.Start(start)!;
        await process.StandardInput.BaseStream.WriteAsync("// fünf\r\n// each\r\n"u8.ToArray(), TestContext.Current.CancellationToken);
        process.StandardInput.Close();
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = await process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);

        const string line = "    static int Total(int price) => price * 5; ";
        Assert.True(process.ExitCode == RefactoringCommand.ExitSuccess, error + await output);
        Assert.Contains($"{line}// fünf\n{new string(' ', line.Length)}// each\n", project.ReadProgram(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnEmptyNewTextIsRefusedAndNamesRemoveComment()
    {
        using var project = new SampleProject(WithComment);

        var (exitCode, _, error) = await RunAsync(project, "change-comment", "// five each", "--new-text", "", "--apply");

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Contains("remove-comment", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABlockCommentCanBeMarked()
    {
        using var project = new SampleProject(Program.Replace("/* a function */", "/*[*//* a function *//*]*/", StringComparison.Ordinal));

        var (exitCode, _, error) = await CommandLineRun.RunAsync("remove-comment", "--workspace", project.Workspace, "--apply");

        Assert.True(exitCode == RefactoringCommand.ExitSuccess, error);
        Assert.Contains("int Local() => count;", project.ReadProgram(), StringComparison.Ordinal);
    }

    static Task<(int ExitCode, string Output, string Error)> RunAsync(SampleProject project, string command, string comment, params string[] options)
        => CommandLineRun.RunAsync(command, ["--workspace", project.Workspace, "--file", project.ProgramFile, "--selection-pattern", $"({Regex.Escape(comment)})", .. options]);
}
