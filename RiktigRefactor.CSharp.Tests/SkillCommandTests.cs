namespace RiktigRefactor.CSharp.Tests;

public class SkillCommandTests
{
    [Fact]
    public async Task PrintsTheInstructionsForAiAgents()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("skill");

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.StartsWith("---\nname: riktig-cs\n", output.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }
}
