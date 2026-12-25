namespace RiktigRefactor.CSharp.Tool;

/// <summary>What a warning says about the change that it comes with.</summary>
/// <param name="MeansThatSomethingMayBreak">Whether code that the tool could not check may stop working, so that the commit message names the warning.</param>
/// <param name="AllowedBy">The <c>allow…</c> option, as the protocol spells it, without which the change would have been refused, or null. The commit message names the option.</param>
public record WarningKind(string Code, bool MeansThatSomethingMayBreak, string? AllowedBy = null);
