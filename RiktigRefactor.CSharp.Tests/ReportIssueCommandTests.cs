using System.Runtime.InteropServices;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class ReportIssueCommandTests
{
    [Fact]
    public void TheDraftHasTheHeadingsOfTheIssueForm()
    {
        var draft = ReportIssueCommand.Draft("0.1.1", "Windows 10.0.26300", ".NET 10.0.1");

        Assert.Equal(
            """
            <!--
            Report a problem with riktig-cs 0.1.1 at
            https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/new/choose
            or file this text with:
            gh issue create --repo RiktigRefactor/RiktigRefactor.CSharp --title "<one-line summary>" --body-file <this file>

            Before filing:
            - Cut the case down to a small standalone program that still shows the problem.
            - Leave out code you may not share.
            - AI agents: show the person the complete issue text, and file it only with their approval.
            -->

            ### What kind of problem

            <!-- Behavior change or wrong output, wrong or unhelpful refusal, or crash. -->

            ### Tool and environment

            riktig-cs 0.1.1
            Windows 10.0.26300
            .NET 10.0.1

            ### Command or request

            ### Minimal input

            ### What happened

            ### What you expected

            """.ReplaceLineEndings("\n"),
            draft);
    }

    [Fact]
    public async Task TheCommandPrintsTheDraftWithThisMachinesEnvironmentAndSendsNothing()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("report-issue");

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Equal(
            ReportIssueCommand.Draft(ReportIssueCommand.ToolVersion(), RuntimeInformation.OSDescription, RuntimeInformation.FrameworkDescription),
            output.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task TheCommandIsListedInTheHelp()
    {
        var (_, help, _) = await ExperimentalRefactoringsTests.RunToolAsync("--help");

        Assert.Contains("report-issue", help, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ACrashEndsItsErrorOutputWithHowToReportIt()
    {
        var error = new StringWriter();

        await RefactoringCommand.WriteInternalErrorAsync(new InvalidOperationException("boom"), error);

        var lines = error.ToString().TrimEnd().ReplaceLineEndings("\n").Split('\n');
        Assert.StartsWith("Internal error: System.InvalidOperationException: boom", lines[0], StringComparison.Ordinal);
        Assert.Equal("This is a bug in riktig-cs " + ReportIssueCommand.ToolVersion() + ". To report it, run: riktig-cs report-issue", lines[^1]);
    }
}
