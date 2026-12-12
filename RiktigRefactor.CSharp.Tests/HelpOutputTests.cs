namespace RiktigRefactor.CSharp.Tests;

public class HelpOutputTests
{
    [Fact]
    public async Task CanStart()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("--help");

        await Verify($"""
            exit code: {exitCode}

            stdout:
            {output.ReplaceLineEndings("\n")}
            stderr:
            {error.ReplaceLineEndings("\n")}
            """);
    }
}
