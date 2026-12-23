namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>Nothing that the compiler knows, such as <c>nameof</c> itself, or a member of a <c>dynamic</c> value.</summary>
public record BindsToNothing : NameExpectation;
