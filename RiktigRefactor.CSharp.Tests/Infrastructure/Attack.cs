namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>One use of a refactoring on an <see cref="AttackProgram"/>.</summary>
/// <param name="Argument">The new name or the destination type; ignored by a refactoring that takes neither.</param>
/// <param name="Options">Command-line options, such as <c>--widen-accessibility</c>.</param>
public record Attack(string Id, Selection Place, string Argument, IReadOnlyList<string> Options)
{
    public bool Has(string option) => Options.Contains(option, StringComparer.Ordinal);
}
