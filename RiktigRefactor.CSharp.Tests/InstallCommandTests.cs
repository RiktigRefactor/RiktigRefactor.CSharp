namespace RiktigRefactor.CSharp.Tests;

public class InstallCommandTests
{
    [Fact]
    public async Task PrintsInstructionsToInstallAStubSkillThatRunsTheSkillCommand()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("install");

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        await Verify(output.ReplaceLineEndings("\n"));
    }
}
