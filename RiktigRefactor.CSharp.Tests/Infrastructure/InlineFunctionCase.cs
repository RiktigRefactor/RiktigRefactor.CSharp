using RiktigRefactor.CSharp.InlineFunction;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Inline Function test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/InlineFunction</c>.
/// The input marks the call with the cursor <c>/*|*/</c> on the name of the call.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/InlineFunction</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record InlineFunctionCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, IReadOnlyDictionary<string, IReadOnlyList<string>>? Projects = null, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null, bool InlineAll = false)
{
    IReadOnlyDictionary<string, string> NewNames { get; init; } = new Dictionary<string, string>();

    string? Suggestion { get; init; }

    public static InlineFunctionCase InDirectory(string caseDirectory) => new(caseDirectory);

    public InlineFunctionCase InProjects(IReadOnlyDictionary<string, IReadOnlyList<string>> projects) => this with { Projects = projects };

    public InlineFunctionCase InliningAll() => this with { InlineAll = true };

    public InlineFunctionCase WithNewName(string oldName, string newName) => this with { NewNames = new Dictionary<string, string>(NewNames) { [oldName] = newName } };

    public InlineFunctionCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public InlineFunctionCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public InlineFunctionCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public InlineFunctionCase ExpectSuggestion(string part) => this with { Suggestion = part };

    public InlineFunctionCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public async Task RunAsync()
    {
        RefactoringResult? result = null;
        await CaseRunner.RunAsync(
            "InlineFunction/" + CaseDirectory,
            Projects,
            RefusalCode,
            NaiveMustFail,
            async (solution, documentId, selection) => result = await InlineFunctionRefactoring.InlineAsync(solution, documentId, selection.Start, InlineAll, NewNames, experimental: true, AllowCallerInfoChanges, TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveInlineFunction.InlineAsync(solution, documentId, selection.Start),
            CallerInfoWarnings ?? []);

        if (Suggestion is not null)
        {
            Assert.All(result!.Reasons, reason => Assert.Contains(Suggestion, reason.Suggestion ?? string.Empty));
        }
    }
}
