using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public partial class CodeExplanationsTests
{
    [Fact]
    public void EveryCodeThatAResultCanHaveHasAnExplanation()
    {
        var codes = Constants(typeof(RefusalCodes)).Concat(Constants(typeof(WarningCodes))).Except(BatchSwitch.CodesOfBatch).Order(StringComparer.Ordinal);

        Assert.Equal(codes, CodeExplanations.Codes);
        Assert.All(CodeExplanations.Codes, code => Assert.NotEmpty(CodeExplanations.Find(code)!.NextSteps));
    }

    [Fact]
    public void TheListOfRefusalCodesHasTheSameCodesAsTheLibrary()
    {
        var documented = RowOfCode().Matches(File.ReadAllText(Path.Combine(RepositoryDirectory(), "refusal-codes.md")))
            .Select(row => row.Groups[1].Value)
            .Order(StringComparer.Ordinal);

        Assert.Equal(Constants(typeof(RefusalCodes)).Except(BatchSwitch.CodesOfBatch).Order(StringComparer.Ordinal), documented);
    }

    [Fact]
    public async Task TheCommandLineExplainsACode()
    {
        var (exitCode, output, _) = await ExperimentalRefactoringsTests.RunToolAsync("explain-refusal", "name-collision");

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Contains("Next steps:", output);
    }

    [Fact]
    public async Task TheCommandLineExplainsACodeAsJson()
    {
        var (_, output, _) = await ExperimentalRefactoringsTests.RunToolAsync("explain-refusal", "name-collision", "--json");

        using var explanation = JsonDocument.Parse(output);
        Assert.Equal("name-collision", explanation.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task AnUnknownCodeIsAMistakeThatListsTheCodes()
    {
        var (exitCode, output, error) = await ExperimentalRefactoringsTests.RunToolAsync("explain-refusal", "no-such-code");

        Assert.Equal((RefactoringCommand.ExitError, string.Empty), (exitCode, output));
        Assert.Contains("name-collision", error);
    }

    static IEnumerable<string> Constants(Type type)
        => type.GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);

    static string RepositoryDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory.FullName, "refusal-codes.md")))
        {
            directory = directory.Parent!;
        }

        return directory.FullName;
    }

    [GeneratedRegex(@"^\| `([a-z-]+)` \|", RegexOptions.Multiline)]
    private static partial Regex RowOfCode();
}
