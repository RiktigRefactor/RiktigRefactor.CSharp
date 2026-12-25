namespace RiktigRefactor.CSharp.Tool;

/// <summary>Recognizes that loading a workspace failed because .NET has no SDK for it, such as the one that its `global.json` asks for.</summary>
public static class MissingSdk
{
    /// <summary>The function of the .NET host that looks for the SDK, which the message names.</summary>
    const string LooksForSdk = "hostfxr_resolve_sdk";

    const string StartOfExplanation = "Detailed error: ";

    const string EndOfExplanation = "Learn about SDK resolution:";

    /// <returns>What the .NET host says is missing and what to install, or null if <paramref name="message"/> is about something else.</returns>
    public static string? FindExplanation(string message)
    {
        var start = message.IndexOf(StartOfExplanation, StringComparison.Ordinal);
        if (start < 0 || !message.Contains(LooksForSdk, StringComparison.Ordinal))
        {
            return null;
        }

        var explanation = message[(start + StartOfExplanation.Length)..];
        var end = explanation.IndexOf(EndOfExplanation, StringComparison.Ordinal);
        return (end < 0 ? explanation : explanation[..end]).Trim();
    }
}
