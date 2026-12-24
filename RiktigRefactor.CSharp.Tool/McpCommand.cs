using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>`riktig-cs mcp`: an MCP server on standard input and output, until its input ends.</summary>
public static class McpCommand
{
    public const string Name = "mcp";

    const string Instructions =
        """
        riktig-cs makes behavior-preserving refactorings of C#, or refuses.
        Prefer it to editing by hand for the refactorings it has; list_refactorings lists them.
        Refactor to make the next change easy, to make code testable or to understand it, and keep refactoring commits separate from behavior changes.
        An experimental refactoring may change behavior of the program: tell the user before setting options.experimental to true, then review the diff and run the tests.

        Locations: `workspace` is the absolute path of a .sln, .slnx or .csproj, and `file` is relative to its directory.
        Give `selectionPattern` with one capturing group around the target, such as `var (total) =`, and leave out `start` and `end`.
        Line and column numbers are easy to get wrong, and a wrong location can still succeed while changing the wrong code.

        Without `apply: true` nothing is written. Read the warnings and tell the user about them.

        A refusal means something in the code may depend on what you want to change. Do what its suggestion says; explain_refusal says more.
        Never loosen the pattern to make it match, set an `allow…` option only when the user agrees,
        and do not make the same change by hand without telling the user that nothing has checked it.

        Commit a refactoring by itself, with the message in the result's `commit`.
        """;

    public static async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        // Nothing but protocol messages may reach standard output, which the transport opens by itself.
        Console.SetOut(Console.Error);
        using var oneCallAtATime = new SemaphoreSlim(1);
        var options = new McpServerOptions
        {
            ServerInfo = new Implementation { Name = ReportIssueCommand.ToolName, Version = ReportIssueCommand.ToolVersion() },
            ServerInstructions = Instructions,
            Capabilities = new ServerCapabilities { Tools = new ToolsCapability() },
        };
        options.Handlers.ListToolsHandler = (_, _) => ValueTask.FromResult(new ListToolsResult { Tools = McpTools.All() });
        options.Handlers.CallToolHandler = async (context, token) =>
        {
            await oneCallAtATime.WaitAsync(token).ConfigureAwait(false);
            try
            {
                var call = context.Params!;
                return await McpTools.CallAsync(call.Name, call.Arguments ?? new Dictionary<string, System.Text.Json.JsonElement>(), token).ConfigureAwait(false);
            }
            finally
            {
                oneCallAtATime.Release();
            }
        };

        await using var transport = new StdioServerTransport(ReportIssueCommand.ToolName);
        await using var server = McpServer.Create(transport, options);
        await server.RunAsync(cancellationToken).ConfigureAwait(false);
        return RefactoringCommand.ExitSuccess;
    }
}
