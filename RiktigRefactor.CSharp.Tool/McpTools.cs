using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using RiktigRefactor.CSharp.Protocol;
using McpTool = ModelContextProtocol.Protocol.Tool;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The tools of the MCP server, and what a call of one does.</summary>
public static class McpTools
{
    const string ExplainRefusal = "explain_refusal";

    const string ListRefactorings = "list_refactorings";

    public static IList<McpTool> All()
    {
        List<McpTool> tools =
        [
            .. RefactoringCatalog.All.Select(definition => new McpTool
            {
                Name = definition.ToolName,
                Description = DescriptionOf(definition),
                InputSchema = McpSchemas.ForRefactoring(definition),
            }),
            new McpTool { Name = ExplainRefusal, Description = "Says what a refusal or warning code of this tool means, and what to do about it.", InputSchema = McpSchemas.ForExplainRefusal() },
            new McpTool { Name = ListRefactorings, Description = "Lists the refactorings of this tool, with what each does and what its location is.", InputSchema = McpSchemas.ForNothing() },
        ];
        return tools;
    }

    /// <summary>Runs one call. A tool that the server does not have is a protocol error; everything else gives a result.</summary>
    public static async Task<CallToolResult> CallAsync(string name, IDictionary<string, JsonElement> arguments, CancellationToken cancellationToken)
    {
        var definition = RefactoringCatalog.All.FirstOrDefault(candidate => candidate.ToolName == name);
        if (definition is null && name is not (ExplainRefusal or ListRefactorings))
        {
            throw new McpProtocolException($"Unknown tool: `{name}`.", McpErrorCode.InvalidParams);
        }

        try
        {
            if (definition is not null)
            {
                return await RefactorAsync(definition, arguments, cancellationToken).ConfigureAwait(false);
            }

            return name == ExplainRefusal ? Explain(arguments) : List(arguments);
        }
        catch (Exception exception) when (RefactoringCommand.IsMistakeInRequest(exception))
        {
            return Failure(exception.Message);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The server keeps running after a crash.
            return Failure($"Internal error: {exception}\n{ReportIssueCommand.CrashNotice(ReportIssueCommand.ToolVersion())}");
        }
    }

    static string DescriptionOf(RefactoringDefinition definition)
    {
        var experimental = definition.IsProven ? string.Empty : "Experimental, needs options.experimental: true. ";
        return $"""
            {experimental}{definition.Summary}
            Use it when {definition.UseWhen}
            Location: {definition.LocationMustCover}
            Preconditions: {definition.Preconditions}
            Common refusals: {string.Join(", ", definition.CommonRefusals)}.
            Every call, also a preview, may run part of the workspace's MSBuild build, which runs code that the workspace and its packages choose: call it only for a workspace you would build.
            """;
    }

    static async Task<CallToolResult> RefactorAsync(RefactoringDefinition definition, IDictionary<string, JsonElement> arguments, CancellationToken cancellationToken)
    {
        var members = Members(arguments, "workspace", "location", "options", "apply");
        var apply = members.TryGetValue("apply", out var given) && RequestParser.Boolean(given, "apply");
        var request = RequestParser.Parse(definition, members);
        RequestParser.RequireSelectionPatterns(request);
        var outcome = await RequestRunner.RunAsync(request, apply, CommitRequest.MessageOnly, cancellationToken).ConfigureAwait(false);
        var result = OptionSpelling.AsInRequests(outcome.Result, definition).WithWorkspaceRelativePaths(outcome.WorkspaceRoot);
        return Structured(RefactoringCommand.ToJson(result), isError: result.Status == RefactoringStatus.Refused);
    }

    static CallToolResult Explain(IDictionary<string, JsonElement> arguments)
    {
        var members = Members(arguments, "code");
        if (!members.TryGetValue("code", out var given) || given.ValueKind != JsonValueKind.String)
        {
            throw new ArgumentException("`code` must be a string.");
        }

        var code = given.GetString()!;
        return CodeExplanations.Find(code) is { } explanation
            ? Structured(ExplainRefusalCommand.ToJson(explanation))
            : Failure(ExplainRefusalCommand.UnknownCodeMessage(code));
    }

    static CallToolResult List(IDictionary<string, JsonElement> arguments)
    {
        Members(arguments);
        var refactorings = RefactoringCatalog.All.Select(definition => (JsonNode)new JsonObject
        {
            ["name"] = definition.ToolName,
            ["summary"] = definition.Summary,
            ["location"] = definition.Location == LocationKind.Cursor ? "cursor" : "range",
            ["experimental"] = !definition.IsProven,
        });
        return Structured(new JsonObject { ["refactorings"] = new JsonArray([.. refactorings]) }.ToJsonString());
    }

    static IReadOnlyDictionary<string, JsonElement> Members(IDictionary<string, JsonElement> arguments, params string[] allowed)
    {
        if (arguments.Keys.FirstOrDefault(name => !allowed.Contains(name)) is { } unknown)
        {
            throw new ArgumentException($"There is no argument `{unknown}`.");
        }

        return new Dictionary<string, JsonElement>(arguments, StringComparer.Ordinal);
    }

    static CallToolResult Structured(string json, bool isError = false)
    {
        using var document = JsonDocument.Parse(json);
        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = json }],
            StructuredContent = document.RootElement.Clone(),
            IsError = isError,
        };
    }

    static CallToolResult Failure(string message)
        => new() { Content = [new TextContentBlock { Text = message }], IsError = true };
}
