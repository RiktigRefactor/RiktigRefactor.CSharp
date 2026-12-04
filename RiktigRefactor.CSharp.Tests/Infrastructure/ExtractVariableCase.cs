using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Extract variable test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ExtractVariable</c>.
/// The input marks the selection with <c>/*[*/</c> and <c>/*]*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ExtractVariable</c>, such as <c>expression/basic</c>.</param>
/// <param name="NewName">The name of the new variable.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the extraction should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive extraction must produce a program that fails.</param>
public record ExtractVariableCase(string CaseDirectory, string NewName = "extracted", string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null)
{
    public static ExtractVariableCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ExtractVariableCase Named(string newName) => this with { NewName = newName };

    public ExtractVariableCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ExtractVariableCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ExtractVariableCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ExtractVariableCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public async Task RunAsync()
    {
        var name = "ExtractVariable/" + CaseDirectory;
        var testCase = TestCase.Load(name);
        var (inputFiles, selection) = SelectionMarkers.Strip(testCase.InputFiles);
        var span = TextSpan.FromBounds(selection.Start, selection.End);

        var runBefore = ProgramRunner.Run(inputFiles);
        Assert.Null(runBefore.Failure);

        var solution = TestWorkspace.CreateSolution(inputFiles);
        var documentId = TestWorkspace.FindDocument(solution, selection.File);
        var result = await ExtractVariableRefactoring.ExtractAsync(solution, documentId, span, NewName, AllowCallerInfoChanges, TestContext.Current.CancellationToken);

        if (RefusalCode is { } expectedCode)
        {
            Assert.True(result.Status == RefactoringStatus.Refused, "Expected a refusal, but the extraction succeeded.");
            Assert.Equal(expectedCode, Assert.Single(result.Reasons).Code);
            CaseRunner.AssertCallerInfoRefusalSuggestsTheOption(result);
            await AssertNaiveFailsIfRequiredAsync(runBefore, solution, documentId, span);
            return;
        }

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Equal(CallerInfoWarnings ?? [], CaseRunner.CallerInfoWarnings(result));
        var outputFiles = await TestWorkspace.ReadFilesAsync(result.NewSolution!);
        CaseFiles.WriteExpectedIfRequested(name, outputFiles);

        var expectedFiles = testCase.ExpectedFiles ?? throw new InvalidOperationException($"{name}: expected directory is missing.");
        Assert.Equal(expectedFiles.Keys.Order(StringComparer.Ordinal), outputFiles.Keys.Order(StringComparer.Ordinal));
        foreach (var (file, expectedText) in expectedFiles)
        {
            Assert.Equal(expectedText, outputFiles[file]);
        }

        Assert.Equal(runBefore, ProgramRunner.Run(outputFiles));
        foreach (var (file, text) in outputFiles)
        {
            Assert.Equal(text, CaseFiles.ApplyEdits(inputFiles[file], result.Edits.Where(edit => edit.File == file)));
        }

        await AssertNaiveFailsIfRequiredAsync(runBefore, solution, documentId, span);
    }

    async Task AssertNaiveFailsIfRequiredAsync(ProgramRun runBefore, Solution solution, DocumentId documentId, TextSpan span)
    {
        if (!NaiveMustFail)
        {
            return;
        }

        var naiveSolution = await NaiveExtractVariable.ExtractAsync(solution, documentId, span, NewName);
        var naiveRun = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(naiveSolution));
        Assert.True(naiveRun != runBefore, "The naive extraction passed this test, so the test can't detect the edge case it targets.");
    }
}
