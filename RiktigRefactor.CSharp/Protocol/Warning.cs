using System.Text.Json.Serialization;

namespace RiktigRefactor.CSharp.Protocol;

public record Warning(string Code, string Message, FileRange? Location)
{
    /// <summary>Gets the narrowest <c>allow…</c> option that allows this, as the protocol spells it, when other warnings with the code need another one; otherwise null.</summary>
    [JsonIgnore]
    public string? AllowedBy { get; init; }
}
