using System.Runtime.InteropServices;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class ReportIssueCommandTests
{
    [Fact]
    public async Task TheDraftAsksForWhatAReportNeeds()
    {
        var draft = ReportIssueCommand.Draft("0.1.1", "Windows 10.0.26300", ".NET 11.0.1");

        await Verify(draft);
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
    public async Task ACrashEndsItsErrorOutputWithHowToReportIt()
    {
        var error = new StringWriter();

        await RefactoringCommand.WriteInternalErrorAsync(new InvalidOperationException("boom"), error);

        var lines = error.ToString().TrimEnd().ReplaceLineEndings("\n").Split('\n');
        Assert.StartsWith("Internal error: System.InvalidOperationException: boom", lines[0], StringComparison.Ordinal);
        Assert.Equal("This is a bug in riktig-cs " + ReportIssueCommand.ToolVersion() + ". To report it, run: riktig-cs report-issue", lines[^1]);
    }
}
