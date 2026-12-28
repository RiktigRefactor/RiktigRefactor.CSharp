using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.IntroduceParameter;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Introduce Parameter test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/IntroduceParameter</c>.
/// The input marks the selection with <c>/*[*/</c> and <c>/*]*/</c>, and the new parameter is called <c>tax</c> unless <see cref="Named"/> gives it another name.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/IntroduceParameter</c>.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the refactoring should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive implementation must produce a program that fails.</param>
public record IntroduceParameterCase(string CaseDirectory, string? RefusalCode = null, bool NaiveMustFail = false, IReadOnlyDictionary<string, IReadOnlyList<string>>? Projects = null, bool UseDefaultValue = false)
{
    string NewName { get; init; } = "tax";

    public static IntroduceParameterCase InDirectory(string caseDirectory) => new(caseDirectory);

    public IntroduceParameterCase Named(string newName) => this with { NewName = newName };

    public IntroduceParameterCase InProjects(IReadOnlyDictionary<string, IReadOnlyList<string>> projects) => this with { Projects = projects };

    public IntroduceParameterCase UsingADefaultValue() => this with { UseDefaultValue = true };

    public IntroduceParameterCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public IntroduceParameterCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public Task RunAsync()
        => CaseRunner.RunAsync(
            "IntroduceParameter/" + CaseDirectory,
            Projects,
            RefusalCode,
            NaiveMustFail,
            (solution, documentId, selection) => IntroduceParameterRefactoring.IntroduceAsync(solution, documentId, TextSpan.FromBounds(selection.Start, selection.End), NewName, UseDefaultValue, experimental: true, cancellationToken: TestContext.Current.CancellationToken),
            (solution, documentId, selection) => NaiveIntroduceParameter.IntroduceAsync(solution, documentId, TextSpan.FromBounds(selection.Start, selection.End), NewName),
            []);
}
