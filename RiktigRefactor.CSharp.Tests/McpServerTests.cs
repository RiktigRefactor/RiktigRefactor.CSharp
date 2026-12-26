using System.Text.Json;
using System.Text.Json.Nodes;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class McpServerTests : IDisposable
{
    readonly SampleProject _project = new();

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData(McpClient.HandshakeVersion)]
    [InlineData(McpClient.PerRequestVersion)]
    public async Task ItServesBothProtocolVersionsUntilItsInputEnds(string protocolVersion)
    {
        await using var client = await McpClient.StartAsync(protocolVersion);

        var preview = await client.CallAsync("rename", Rename());
        var exitCode = await client.CloseAsync();

        Assert.Equal("success", preview.GetProperty("structuredContent").GetProperty("status").GetString());
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public async Task ItListsAToolPerRefactoringAndForbidsUnknownProperties()
    {
        await using var client = await McpClient.StartAsync();

        var response = await client.RequestAsync("tools/list", []);

        var tools = response.GetProperty("result").GetProperty("tools").EnumerateArray().ToDictionary(tool => tool.GetProperty("name").GetString()!);
        string[] expected = [.. RefactoringCatalog.All.Select(definition => definition.ToolName), "explain_refusal", "list_refactorings"];
        Assert.Equal(expected, tools.Keys);
        var unroll = tools["unroll_loop"];
        Assert.Contains("may run part of the workspace's MSBuild build", unroll.GetProperty("description").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("Experimental, needs options.experimental: true.", unroll.GetProperty("description").GetString());
        var location = unroll.GetProperty("inputSchema").GetProperty("properties").GetProperty("location");
        Assert.False(location.GetProperty("additionalProperties").GetBoolean());
        Assert.Equal(["file", "selectionPattern"], location.GetProperty("required").EnumerateArray().Select(name => name.GetString()));
        Assert.StartsWith("It is important to specify accurately", location.GetProperty("properties").GetProperty("selectionPattern").GetProperty("description").GetString());
        Assert.Equal(["workspace", "location", "options"], tools["extract_method"].GetProperty("inputSchema").GetProperty("required").EnumerateArray().Select(name => name.GetString()));
    }

    [Fact]
    public async Task APreviewWritesNothingAndApplyWrites()
    {
        await using var client = await McpClient.StartAsync();

        var preview = await client.CallAsync("rename", Rename());
        var afterPreview = this._project.ReadProgram();
        var applied = await client.CallAsync("rename", Rename(apply: true));

        Assert.False(preview.GetProperty("isError").GetBoolean());
        Assert.Equal(SampleProject.Program, afterPreview);
        Assert.Contains("total += Total(2);", this._project.ReadProgram());
        var result = applied.GetProperty("structuredContent");
        Assert.Equal(this._project.PathOf(string.Empty).TrimEnd(Path.DirectorySeparatorChar), result.GetProperty("workspaceRoot").GetString());
        Assert.Equal("Program.cs", result.GetProperty("edits")[0].GetProperty("file").GetString());
        Assert.StartsWith(". r Rename", result.GetProperty("commit").GetProperty("subject").GetString());
        Assert.Contains("\"newName\":", result.GetProperty("commit").GetProperty("trailer").GetString(), StringComparison.Ordinal);
        using var text = JsonDocument.Parse(applied.GetProperty("content")[0].GetProperty("text").GetString()!);
        Assert.True(JsonElement.DeepEquals(result, text.RootElement));
    }

    [Fact]
    public async Task ARefusalIsAnErrorWithItsReasonsAndWritesNothing()
    {
        await using var client = await McpClient.StartAsync();

        var refused = await client.CallAsync("rename", Rename(newName: "class", apply: true));

        Assert.True(refused.GetProperty("isError").GetBoolean());
        Assert.Equal(RefusalCodes.InvalidIdentifier, Code(refused));
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
    }

    [Fact]
    public async Task AnExperimentalRefactoringNeedsTheOption()
    {
        await using var client = await McpClient.StartAsync();
        var arguments = Arguments(@"int (Sum)\(", [], apply: true);

        var refused = await client.CallAsync("make_method_static", arguments);

        Assert.True(refused.GetProperty("isError").GetBoolean());
        Assert.Equal(RefusalCodes.ExperimentalRefactoring, Code(refused));
        Assert.Equal(SampleProject.Program, this._project.ReadProgram());
    }

    [Fact]
    public async Task ABatchAppliesItsActionsTogether()
    {
        static JsonObject Rename(string pattern, string newName) => new()
        {
            ["refactoring"] = "rename",
            ["location"] = new JsonObject { ["file"] = "Program.cs", ["selectionPattern"] = pattern },
            ["options"] = new JsonObject { ["newName"] = newName },
        };
        var arguments = new JsonObject
        {
            ["workspace"] = this._project.Workspace,
            ["actions"] = new JsonArray(Rename(@"int (Sum)\(", "Total"), Rename(@"int (Total)\(", "Sum")),
            ["apply"] = true,
        };

        var applied = await McpTools.RunBatchAsync(JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(arguments)!, TestContext.Current.CancellationToken);

        Assert.False(applied.IsError);
        Assert.Contains("count += Sum(2);\n        count += Total(3);", this._project.ReadProgram().ReplaceLineEndings("\n"));
        Assert.StartsWith(". r 2 refactorings: Rename", JsonSerializer.SerializeToElement(applied.StructuredContent).GetProperty("commit").GetProperty("subject").GetString());
    }

    [Fact]
    public async Task BatchIsSwitchedOff()
    {
        await using var client = await McpClient.StartAsync();

        var refused = await client.CallAsync("batch", new JsonObject { ["workspace"] = this._project.Workspace, ["actions"] = new JsonArray(), ["apply"] = true });

        Assert.True(refused.GetProperty("isError").GetBoolean());
        Assert.Equal(BatchSwitch.OffMessage, refused.GetProperty("content")[0].GetProperty("text").GetString());
    }

    [Fact]
    public async Task FurtherLocationsAreTakenInOptions()
    {
        await using var client = await McpClient.StartAsync();
        var options = new JsonObject { ["experimental"] = true, ["keep"] = new JsonObject { ["selectionPattern"] = @"int (Total)\(" } };

        var applied = await client.CallAsync("replace_duplicate_method", Arguments(@"int (Sum)\(", options, apply: true));

        Assert.False(applied.GetProperty("isError").GetBoolean());
        Assert.Contains("count += Total(3);", this._project.ReadProgram());
    }

    [Theory]
    [InlineData("""{ "location": { "file": "Program.cs", "selectionPattern": "var (count)" }, "options": { "newName": "a", "newname": "b" } }""", "newname")]
    [InlineData("""{ "location": { "file": "Program.cs", "selectionPattern": "var (count)" } }""", "newName")]
    [InlineData("""{ "location": { "file": "Program.cs", "start": { "line": 5, "column": 13 } }, "options": { "newName": "a" } }""", "selectionPattern")]
    [InlineData("""{ "location": { "file": "../Program.cs", "selectionPattern": "var (count)" }, "options": { "newName": "a" } }""", "not part of the workspace")]
    [InlineData("""{ "location": { "file": "/etc/hostname", "selectionPattern": "(a)" }, "options": { "newName": "a" } }""", "not part of the workspace")]
    [InlineData("""{ "location": { "file": "Program.cs", "selectionPattern": "var (count)" }, "options": { "newName": "a" }, "aply": true }""", "aply")]
    [InlineData("""{ "location": "Program.cs" }""", "location")]
    public async Task AMistakeInTheArgumentsSaysWhatToCorrect(string arguments, string expected)
    {
        await using var client = await McpClient.StartAsync();
        var withWorkspace = JsonNode.Parse(arguments)!.AsObject();
        withWorkspace["workspace"] = this._project.Workspace;

        var result = await client.CallAsync("rename", withWorkspace);

        Assert.True(result.GetProperty("isError").GetBoolean());
        Assert.Contains(expected, result.GetProperty("content")[0].GetProperty("text").GetString());
        Assert.False(result.TryGetProperty("structuredContent", out _));
    }

    [Fact]
    public async Task AnUnknownToolIsAProtocolErrorAndAMalformedLineDoesNotStopTheServer()
    {
        await using var client = await McpClient.StartAsync();

        var unknown = await client.RequestAsync("tools/call", new JsonObject { ["name"] = "no_such_tool", ["arguments"] = new JsonObject() });
        await client.SendLineAsync("this is not JSON");
        var after = await client.CallAsync("rename", Rename());

        Assert.Equal(-32602, unknown.GetProperty("error").GetProperty("code").GetInt32());
        Assert.False(after.GetProperty("isError").GetBoolean());
    }

    [Fact]
    public async Task ItExplainsCodesAndListsRefactorings()
    {
        await using var client = await McpClient.StartAsync();

        var explained = await client.CallAsync("explain_refusal", new JsonObject { ["code"] = RefusalCodes.NameCollision });
        var unknown = await client.CallAsync("explain_refusal", new JsonObject { ["code"] = "no-such-code" });
        var listed = await client.CallAsync("list_refactorings", []);

        Assert.Equal(RefusalCodes.NameCollision, explained.GetProperty("structuredContent").GetProperty("code").GetString());
        Assert.NotEmpty(explained.GetProperty("structuredContent").GetProperty("nextSteps").EnumerateArray());
        Assert.True(unknown.GetProperty("isError").GetBoolean());
        Assert.Contains(RefusalCodes.NameCollision, unknown.GetProperty("content")[0].GetProperty("text").GetString());
        var rename = listed.GetProperty("structuredContent").GetProperty("refactorings")[0];
        Assert.Equal(("rename", "cursor", false), (rename.GetProperty("name").GetString(), rename.GetProperty("location").GetString(), rename.GetProperty("experimental").GetBoolean()));
    }

    static string? Code(JsonElement result)
        => result.GetProperty("structuredContent").GetProperty("reasons")[0].GetProperty("code").GetString();

    JsonObject Arguments(string pattern, JsonObject options, bool apply = false)
        => new()
        {
            ["workspace"] = this._project.Workspace,
            ["location"] = new JsonObject { ["file"] = "Program.cs", ["selectionPattern"] = pattern },
            ["options"] = options,
            ["apply"] = apply,
        };

    JsonObject Rename(string newName = "total", bool apply = false)
        => Arguments("var (count)", new JsonObject { ["newName"] = newName }, apply);
}
