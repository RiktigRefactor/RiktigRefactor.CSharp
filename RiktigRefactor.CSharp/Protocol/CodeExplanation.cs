namespace RiktigRefactor.CSharp.Protocol;

/// <summary>What <c>explain_refusal</c> says about one refusal or warning code.</summary>
/// <param name="Meaning">What the tool found, and why going on could change behavior.</param>
/// <param name="NextSteps">What the caller can do, most useful first.</param>
/// <param name="Example">Code that gives the refusal, and a change that avoids it.</param>
public record CodeExplanation(string Code, string Meaning, IReadOnlyList<string> NextSteps, string? Example = null);
