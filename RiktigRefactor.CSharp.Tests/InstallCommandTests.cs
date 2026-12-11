namespace RiktigRefactor.CSharp.Tests;

public class InstallCommandTests
{
    [Fact]
    public async Task PrintsInstructionsToInstallAStubSkillThatRunsTheSkillCommand()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("install");

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Equal(
            """
            # Install the riktig-cs skill

            1. Ask the user: install it for this directory only, or globally?
            1. Install a skill named `riktig-cs`, the way you (the AI agent) do it.
               Use everything below the line as its contents.

            ---

            ---
            name: riktig-cs
            description: Use when renaming, extracting, inlining, or moving C# code. riktig-cs makes behavior-preserving refactorings, or refuses.
            ---

            Run `riktig-cs skill` and follow what it prints.

            """,
            output.ReplaceLineEndings("\n"));
    }
}
