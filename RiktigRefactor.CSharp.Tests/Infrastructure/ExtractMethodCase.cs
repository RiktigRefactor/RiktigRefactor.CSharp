using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// An Extract Method test whose input (and, unless a refusal is expected, expected output) live as files in a directory under <c>Cases/ExtractMethod</c>.
/// The input marks the selection with <c>/*[*/</c> and <c>/*]*/</c>.
/// </summary>
/// <param name="CaseDirectory">The case directory relative to <c>Cases/ExtractMethod</c>, such as <c>expression/arithmetic</c>.</param>
/// <param name="NewName">The name of the new method.</param>
/// <param name="RefusalCode">The expected refusal code, or null if the extraction should succeed.</param>
/// <param name="NaiveMustFail">True for edge cases: the naive extraction must produce a program that fails.</param>
public record ExtractMethodCase(string CaseDirectory, string NewName = "Extracted", string? RefusalCode = null, bool NaiveMustFail = false, bool AllowCallerInfoChanges = false, IReadOnlyList<string>? CallerInfoWarnings = null, bool AllowDelegateIdentityChanges = false, IReadOnlyList<string>? DelegateIdentityWarnings = null)
{
    public static ExtractMethodCase InDirectory(string caseDirectory) => new(caseDirectory);

    public ExtractMethodCase Named(string newName) => this with { NewName = newName };

    public ExtractMethodCase AllowingCallerInfoChanges() => this with { AllowCallerInfoChanges = true };

    /// <param name="calls">The calls, as <c>file:line</c> in the input, whose caller information changes.</param>
    public ExtractMethodCase ExpectCallerInfoWarningsAt(params string[] calls) => this with { CallerInfoWarnings = calls };

    public ExtractMethodCase AllowingDelegateIdentityChanges() => this with { AllowDelegateIdentityChanges = true };

    /// <param name="selection">The selection, as <c>file:line</c> where it starts in the input, where the reference identity of a delegate may change.</param>
    public ExtractMethodCase ExpectDelegateIdentityWarningAt(string selection) => this with { DelegateIdentityWarnings = [selection] };

    public ExtractMethodCase ExpectRefusal(string code) => this with { RefusalCode = code };

    public ExtractMethodCase NaiveShouldFail() => this with { NaiveMustFail = true };

    public async Task RunAsync()
    {
        var name = "ExtractMethod/" + CaseDirectory;
        var testCase = TestCase.Load(name);
        var (inputFiles, selection) = SelectionMarkers.Strip(testCase.InputFiles);
        var span = TextSpan.FromBounds(selection.Start, selection.End);

        var runBefore = ProgramRunner.Run(inputFiles);
        Assert.Null(runBefore.Failure);

        var solution = TestWorkspace.CreateSolution(inputFiles);
        var documentId = TestWorkspace.FindDocument(solution, selection.File);
        var result = await ExtractMethodRefactoring.ExtractAsync(solution, documentId, span, NewName, AllowCallerInfoChanges, AllowDelegateIdentityChanges, TestContext.Current.CancellationToken);

        if (RefusalCode is { } expectedCode)
        {
            Assert.True(result.Status == RefactoringStatus.Refused, "Expected a refusal, but the extraction succeeded.");
            Assert.Equal(expectedCode, Assert.Single(result.Reasons).Code);
            CaseRunner.AssertCallerInfoRefusalSuggestsTheOption(result);
            CaseRunner.AssertOnlyDelegateIdentityRefusalSuggestsTheOption(result);
            await AssertNaiveFailsIfRequiredAsync(solution, documentId, span);
            return;
        }

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Equal(CallerInfoWarnings ?? [], CaseRunner.CallerInfoWarnings(result));
        Assert.Equal(DelegateIdentityWarnings ?? [], CaseRunner.DelegateIdentityWarnings(result));
        var outputFiles = await TestWorkspace.ReadFilesAsync(result.NewSolution!);
        CaseFiles.WriteExpectedIfRequested(name, outputFiles);

        var expectedFiles = testCase.ExpectedFiles ?? throw new InvalidOperationException($"{name}: expected directory is missing.");
        Assert.Equal(expectedFiles.Keys.Order(StringComparer.Ordinal), outputFiles.Keys.Order(StringComparer.Ordinal));
        foreach (var (file, expectedText) in expectedFiles)
        {
            Assert.Equal(expectedText, outputFiles[file]);
        }

        Assert.Null(ProgramRunner.Run(outputFiles).Failure);
        foreach (var (file, text) in outputFiles)
        {
            Assert.Equal(text, CaseFiles.ApplyEdits(inputFiles[file], result.Edits.Where(edit => edit.File == file)));
        }

        await AssertNaiveFailsIfRequiredAsync(solution, documentId, span);
    }

    async Task AssertNaiveFailsIfRequiredAsync(Solution solution, DocumentId documentId, TextSpan span)
    {
        if (!NaiveMustFail)
        {
            return;
        }

        var naiveSolution = await NaiveExtractMethod.ExtractAsync(solution, documentId, span, NewName);
        var naiveRun = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(naiveSolution));
        Assert.True(naiveRun.Failure is not null, "The naive extraction passed this test, so the test can't detect the edge case it targets.");
    }
}
