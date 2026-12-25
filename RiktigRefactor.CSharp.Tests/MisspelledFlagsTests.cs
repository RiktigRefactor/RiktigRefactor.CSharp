namespace RiktigRefactor.CSharp.Tests;

public class MisspelledFlagsTests
{
    [Fact]
    public async Task AShortenedNameGivesTheWholeOne()
    {
        var (exitCode, _, error) = await ExperimentalRefactoringsTests.RunToolAsync("rename", "--workspace", "App.csproj", "--file", "Program.cs", "--at", "1:1", "--name", "Total");

        Assert.Equal(2, exitCode);
        Assert.Contains("There is no option `--name`. Did you mean `--new-name`?", error, StringComparison.Ordinal);
        Assert.DoesNotContain("one of the following", error, StringComparison.Ordinal);
    }
}
