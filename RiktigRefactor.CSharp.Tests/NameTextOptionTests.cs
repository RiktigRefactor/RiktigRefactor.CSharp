using System.Text.Json;
using System.Text.Json.Nodes;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What each interface says and does when a rename changes a string that may be data.</summary>
public class NameTextOptionTests : IDisposable
{
    const string Flag = "--allow-name-text-changes";
    const string Option = "allowNameTextChanges";

    readonly SampleProject _project = new("""
        class Program
        {
            static void Main()
            {
                var total = 5;
                System.Console.WriteLine(nameof(total));
                System.Console.Error.WriteLine(nameof(total) + total);
            }
        }

        """);

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task TheCommandLineRefusesAtEachUseAndNamesItsFlagOnce()
    {
        var (exitCode, _, error) = await RenameAsync();

        Assert.Equal(RefactoringCommand.ExitRefused, exitCode);
        Assert.Equal(2, CountOf("Refused (name-may-be-data)", error));
        Assert.Equal(1, CountOf($"`{Flag}`", error));
    }

    [Fact]
    public async Task WithTheFlagTheCommitMessageSaysThatTheResultReliesOnIt()
    {
        var (exitCode, output, error) = await RenameAsync(Flag, "--commit-message");

        Assert.Equal(RefactoringCommand.ExitSuccess, exitCode);
        Assert.Equal(2, CountOf("Warning (name-text-changed)", error));
        Assert.Contains("! r Rename `total` -> `sum`\n\nRename in 1 file.\nBehavior may change: relied on allowNameTextChanges.\n", output, StringComparison.Ordinal);
        Assert.Contains("{\"allowNameTextChanges\":true,\"newName\":\"sum\"}", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheMcpServerNamesItsOption()
    {
        await using var client = await McpClient.StartAsync();
        JsonObject Rename(JsonObject options) => new() { ["workspace"] = this._project.Workspace, ["location"] = Location(), ["options"] = options };

        var refused = await client.CallAsync("rename", Rename(new() { ["newName"] = "sum" }));
        var allowed = await client.CallAsync("rename", Rename(new() { ["newName"] = "sum", [Option] = true }));

        AssertNamesOptionOfRequest(refused.GetProperty("structuredContent"));
        Assert.False(allowed.GetProperty("isError").GetBoolean());
    }

    [Fact]
    public async Task ARequestInJsonNamesItsOption()
    {
        var request = new JsonObject { ["refactoring"] = "rename", ["workspace"] = this._project.Workspace, ["location"] = Location(), ["options"] = new JsonObject { ["newName"] = "sum" } };
        await File.WriteAllTextAsync(this._project.PathOf("request.json"), request.ToJsonString(), TestContext.Current.CancellationToken);

        var (_, output, _) = await ExperimentalRefactoringsTests.RunToolAsync("request", this._project.PathOf("request.json"), "--json");

        using var result = JsonDocument.Parse(output);
        AssertNamesOptionOfRequest(result.RootElement);
    }

    static JsonObject Location() => new() { ["file"] = "Program.cs", ["selectionPattern"] = "var (total)" };

    static void AssertNamesOptionOfRequest(JsonElement result)
    {
        var suggestion = result.GetProperty("reasons")[0].GetProperty("suggestion").GetString();
        Assert.Contains($"`{Option}`", suggestion, StringComparison.Ordinal);
        Assert.DoesNotContain("--", suggestion, StringComparison.Ordinal);
    }

    static int CountOf(string text, string output) => output.Split(text).Length - 1;

    Task<(int ExitCode, string Output, string Error)> RenameAsync(params string[] flags)
        => ExperimentalRefactoringsTests.RunToolAsync(["rename", "--workspace", this._project.Workspace, "--file", this._project.ProgramFile, "--at", "5:13", "--new-name", "sum", .. flags]);
}
