using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Speaks the protocol with `riktig-cs mcp` in a process of its own, and checks that it writes nothing else to standard output.</summary>
public class McpClient : IAsyncDisposable
{
    public const string HandshakeVersion = "2025-11-25";

    public const string PerRequestVersion = "2026-07-28";

    readonly Process _process;

    readonly string _protocolVersion;

    int _lastId;

    McpClient(string protocolVersion)
    {
        this._protocolVersion = protocolVersion;
        var start = new ProcessStartInfo("dotnet", [typeof(RefactoringCommand).Assembly.Location, "mcp"]) { RedirectStandardInput = true, RedirectStandardOutput = true };
        this._process = Process.Start(start)!;
    }

    static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public static async Task<McpClient> StartAsync(string protocolVersion = HandshakeVersion)
    {
        var client = new McpClient(protocolVersion);
        if (protocolVersion == HandshakeVersion)
        {
            var initialized = await client.RequestAsync("initialize", new JsonObject
            {
                ["protocolVersion"] = protocolVersion,
                ["capabilities"] = new JsonObject(),
                ["clientInfo"] = new JsonObject { ["name"] = "test", ["version"] = "1" },
            });
            Assert.Equal(protocolVersion, initialized.GetProperty("result").GetProperty("protocolVersion").GetString());
            await client.SendLineAsync("""{"jsonrpc":"2.0","method":"notifications/initialized"}""");
        }

        return client;
    }

    public async Task SendLineAsync(string line)
    {
        await this._process.StandardInput.WriteLineAsync(line.AsMemory(), Cancellation);
        await this._process.StandardInput.FlushAsync(Cancellation);
    }

    /// <summary>Sends a request and gives the response, which has either <c>result</c> or <c>error</c>.</summary>
    public async Task<JsonElement> RequestAsync(string method, JsonObject parameters)
    {
        var id = ++this._lastId;
        if (this._protocolVersion == PerRequestVersion)
        {
            parameters["_meta"] = new JsonObject
            {
                ["io.modelcontextprotocol/protocolVersion"] = this._protocolVersion,
                ["io.modelcontextprotocol/clientInfo"] = new JsonObject { ["name"] = "test", ["version"] = "1" },
                ["io.modelcontextprotocol/clientCapabilities"] = new JsonObject(),
            };
        }

        await this.SendLineAsync(new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id, ["method"] = method, ["params"] = parameters }.ToJsonString());
        while (true)
        {
            var response = Parse(await this._process.StandardOutput.ReadLineAsync(Cancellation));
            if (response.TryGetProperty("id", out var answered) && answered.ValueKind == JsonValueKind.Number && answered.GetInt32() == id)
            {
                return response;
            }
        }
    }

    /// <summary>Calls a tool and gives its result.</summary>
    public async Task<JsonElement> CallAsync(string tool, JsonObject arguments)
    {
        var response = await this.RequestAsync("tools/call", new JsonObject { ["name"] = tool, ["arguments"] = arguments });
        return response.GetProperty("result");
    }

    /// <summary>Ends the input, and gives the server's exit code.</summary>
    public async Task<int> CloseAsync()
    {
        this._process.StandardInput.Close();
        var rest = await this._process.StandardOutput.ReadToEndAsync(Cancellation);
        foreach (var line in rest.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Parse(line);
        }

        await this._process.WaitForExitAsync(Cancellation);
        return this._process.ExitCode;
    }

    public async ValueTask DisposeAsync()
    {
        if (!this._process.HasExited)
        {
            this._process.Kill();
            await this._process.WaitForExitAsync(CancellationToken.None);
        }

        this._process.Dispose();
        GC.SuppressFinalize(this);
    }

    static JsonElement Parse(string? line)
    {
        Assert.NotNull(line);
        using var message = JsonDocument.Parse(line);
        Assert.Equal("2.0", message.RootElement.GetProperty("jsonrpc").GetString());
        return message.RootElement.Clone();
    }
}
