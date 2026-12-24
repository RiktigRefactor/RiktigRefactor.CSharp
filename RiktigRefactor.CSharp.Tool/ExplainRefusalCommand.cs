using System.Text.Json;
using System.Text.Json.Serialization;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Says what a refusal or warning code means, for the command line and the MCP server.</summary>
public static class ExplainRefusalCommand
{
    public const string Name = "explain-refusal";

    static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string ToJson(CodeExplanation explanation) => JsonSerializer.Serialize(explanation, JsonOptions);

    public static string UnknownCodeMessage(string code)
        => $"There is no code `{code}`. The codes are: {string.Join(", ", CodeExplanations.Codes)}.";

    public static async Task<int> RunAsync(string code, bool json, TextWriter standardOutput, TextWriter standardError)
    {
        if (CodeExplanations.Find(code) is not { } explanation)
        {
            await standardError.WriteLineAsync(UnknownCodeMessage(code)).ConfigureAwait(false);
            return RefactoringCommand.ExitError;
        }

        await standardOutput.WriteAsync(json ? ToJson(explanation) + "\n" : Format(explanation)).ConfigureAwait(false);
        return RefactoringCommand.ExitSuccess;
    }

    static string Format(CodeExplanation explanation)
    {
        var steps = string.Concat(explanation.NextSteps.Select(step => $"- {step}\n"));
        var example = explanation.Example is null ? string.Empty : $"\nExample:\n{explanation.Example}\n";
        return $"{explanation.Code}\n\n{explanation.Meaning}\n\nNext steps:\n{steps}{example}";
    }
}
