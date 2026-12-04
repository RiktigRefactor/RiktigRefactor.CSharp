namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Everything a program did that a user could see. Two runs are equal when the programs behaved the same.</summary>
/// <param name="CompileErrors">Null if the program compiled.</param>
/// <param name="Output">What it wrote to standard output and standard error.</param>
/// <param name="ExitCode">What its entry point returned, or 0.</param>
/// <param name="Exception">The type and message of the exception that ended it, or null.</param>
public record ProgramRun(string? CompileErrors, string Output, int ExitCode, string? Exception)
{
    /// <summary>Gets a description of the compile errors or the exception that ended the program, or null if it ran to its end.</summary>
    public string? Failure => CompileErrors ?? (Exception is null ? null : "Program threw:\n" + Exception);
}
