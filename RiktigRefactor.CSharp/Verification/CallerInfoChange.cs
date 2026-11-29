using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>A call that would receive different caller information, and how.</summary>
public record CallerInfoChange(FileRange? Location, string Message);
