namespace RiktigRefactor.CSharp.Attacks;

/// <summary>What happened when a refactoring was tried on a program.</summary>
/// <param name="Attack">The attack's id, or <see cref="WholeProgram"/> when the program can't be used.</param>
/// <param name="Verdict"><c>accepted</c>, <c>refused</c> with its codes, or what went wrong.</param>
/// <param name="Problem">Details if the refactoring, or the program, is wrong; null if the attack held.</param>
/// <param name="FilesAfter">The files that an accepted attack leaves.</param>
public record AttackResult(string Program, string Attack, string Verdict, string? Problem, IReadOnlyDictionary<string, string>? FilesAfter = null)
{
    public const string Accepted = "accepted";
    public const string Changed = "CHANGED";
    public const string Crashed = "CRASHED";
    public const string WholeProgram = "(original)";

    /// <summary>Gets a value indicating whether the program does not compile, or does not do the same every time, so that attacking it proves nothing.</summary>
    public bool IsUnusableProgram => Attack == WholeProgram;

    public override string ToString() => $"{Program} {Attack}: {Verdict}";
}
