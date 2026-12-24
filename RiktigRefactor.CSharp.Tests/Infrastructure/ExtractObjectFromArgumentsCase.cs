using RiktigRefactor.CSharp.ExtractObjectFromArguments;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Extract Object from Arguments test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ExtractObjectFromArguments</c>.
/// The input marks the method with the cursor <c>/*|*/</c>, on its declaration or on a call.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ExtractObjectFromArguments</c>.</param>
/// <param name="ParameterNames">The parameters to group.</param>
/// <param name="TypeName">The name of the new record.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record ExtractObjectFromArgumentsCase(string CaseDirectory, IReadOnlyList<string> ParameterNames, string TypeName, string? NewParameterName = null, string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static ExtractObjectFromArgumentsCase InDirectory(string caseDirectory, string typeName, params string[] parameterNames) => new(caseDirectory, parameterNames, typeName);

    public ExtractObjectFromArgumentsCase NamingTheParameter(string parameterName) => this with { NewParameterName = parameterName };

    public ExtractObjectFromArgumentsCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ExtractObjectFromArgumentsCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ExtractObjectFromArgumentsCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ExtractObjectFromArgumentsCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "ExtractObjectFromArguments/" + CaseDirectory,
            null,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(solution, documentId, selection.Start, ParameterNames, TypeName, NewParameterName, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveExtractObjectFromArguments.ExtractAsync(solution, documentId, selection.Start, ParameterNames, TypeName, NewParameterName),
            CallerInfoWarnings ?? []);
}
