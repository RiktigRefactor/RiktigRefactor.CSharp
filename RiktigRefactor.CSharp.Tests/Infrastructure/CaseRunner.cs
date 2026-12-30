using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Runs a case directory through a refactoring and its naive implementation, as the test format describes.</summary>
public static class CaseRunner
{
    /// <param name="name">The case directory relative to <c>Cases</c>, starting with the refactoring's directory.</param>
    /// <param name="refactor">Runs the refactoring on the marker-free input, given the document and selection the markers named.</param>
    /// <param name="naive">Runs the naive implementation in the same way.</param>
    /// <param name="callerInfoWarnings">The calls, as <c>file:line</c>, that a successful refactoring must warn would receive different caller information.</param>
    /// <param name="refusedPlaces">For a refactoring that refuses for each place that prevents it: all the places, as <c>file:line</c>. Without it, a refusal must have one reason.</param>
    public static Task RunAsync(
        string name,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? projects,
        string? refusalCode,
        bool naiveMustFail,
        Func<Solution, DocumentId, Selection, Task<RefactoringResult>> refactor,
        Func<Solution, DocumentId, Selection, Task<Solution>> naive,
        IReadOnlyList<string> callerInfoWarnings,
        IReadOnlyList<string>? refusedPlaces = null)
        => RunAsync(
            name,
            projects,
            refusalCode,
            naiveMustFail,
            SelectionMarkers.Strip,
            (solution, selection) => refactor(solution, TestWorkspace.FindDocument(solution, selection.File), selection),
            (solution, selection) => naive(solution, TestWorkspace.FindDocument(solution, selection.File), selection),
            callerInfoWarnings,
            refusedPlaces);

    /// <param name="stripMarkers">Removes the markers from the input files, and returns where they were.</param>
    /// <param name="callerInfoWarnings">The calls, as <c>file:line</c>, that a successful refactoring must warn would receive different caller information.</param>
    /// <param name="refusedPlaces">For a refactoring that refuses for each place that prevents it: all the places, as <c>file:line</c>. Without it, a refusal must have one reason.</param>
    /// <param name="checkComments">Checks the comments of a refactoring that changes them on purpose, instead of <see cref="LostCommentCheck"/>.</param>
    public static async Task RunAsync<TMarkers>(
        string name,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? projects,
        string? refusalCode,
        bool naiveMustFail,
        Func<IReadOnlyDictionary<string, string>, (IReadOnlyDictionary<string, string> Files, TMarkers Markers)> stripMarkers,
        Func<Solution, TMarkers, Task<RefactoringResult>> refactor,
        Func<Solution, TMarkers, Task<Solution>> naive,
        IReadOnlyList<string> callerInfoWarnings,
        IReadOnlyList<string>? refusedPlaces = null,
        Action<IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, string>, RefactoringResult>? checkComments = null)
    {
        var testCase = TestCase.Load(name);
        var (inputFiles, markers) = stripMarkers(testCase.InputFiles);

        var runBefore = ProgramRunner.Run(inputFiles, projects);
        Assert.Null(runBefore.Failure);

        var solution = TestWorkspace.CreateSolution(inputFiles, projects);
        var result = await refactor(solution, markers);

        if (refusalCode is { } expectedCode)
        {
            Assert.True(result.Status == RefactoringStatus.Refused, "Expected a refusal, but the refactoring succeeded.");
            if (refusedPlaces is null)
            {
                Assert.Equal(expectedCode, Assert.Single(result.Reasons).Code);
            }
            else
            {
                Assert.Equal(refusedPlaces.Select(place => $"{expectedCode} {place}"), result.Reasons.Select(reason => $"{reason.Code} {reason.Location!.File}:{reason.Location.Start.Line}"));
            }

            AssertCallerInfoRefusalSuggestsTheOption(result);
        }
        else
        {
            Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
            Assert.Equal(callerInfoWarnings, CallerInfoWarnings(result));
            var outputFiles = await TestWorkspace.ReadFilesAsync(result.NewSolution!);
            CaseFiles.WriteExpectedIfRequested(name, outputFiles);

            var expectedFiles = testCase.ExpectedFiles ?? throw new InvalidOperationException($"{name}: expected directory is missing.");
            Assert.Equal(expectedFiles.Keys.Order(StringComparer.Ordinal), outputFiles.Keys.Order(StringComparer.Ordinal));
            foreach (var (file, expectedText) in expectedFiles)
            {
                Assert.Equal(expectedText, outputFiles[file]);
            }

            Assert.Null(ProgramRunner.Run(outputFiles, projects).Failure);
            (checkComments ?? LostCommentCheck.AssertWarnedAbout)(inputFiles, outputFiles, result);
            foreach (var (file, text) in outputFiles)
            {
                // A file the refactoring creates is written by an edit at its start.
                Assert.Equal(text, CaseFiles.ApplyEdits(inputFiles.GetValueOrDefault(file, string.Empty), result.Edits.Where(edit => edit.File == file)));
            }
        }

        if (naiveMustFail)
        {
            var naiveSolution = await naive(solution, markers);
            var naiveRun = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(naiveSolution), projects);
            Assert.True(naiveRun.Failure is not null, "The naive implementation passed this test, so the test can't detect the edge case it targets.");
        }
    }

    /// <summary>The calls a successful result warns would receive different caller information, as <c>file:line</c>.</summary>
    public static IReadOnlyList<string> CallerInfoWarnings(RefactoringResult result)
        => [.. result.Warnings.Where(warning => warning.Code == WarningCodes.CallerInfoChanged).Select(warning => $"{warning.Location!.File}:{warning.Location.Start.Line}")];

    /// <summary>A caller-info refusal must tell the user how to make the change anyway.</summary>
    public static void AssertCallerInfoRefusalSuggestsTheOption(RefactoringResult result)
    {
        if (result.Reasons is [{ Code: RefusalCodes.CallerInfo } reason])
        {
            Assert.Equal(CallerInfoChanges.Suggestion, reason.Suggestion);
        }
    }

    internal static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;

    internal static void AssertExpectedOutput(string name, Dictionary<string, string> outputFiles, TestCase testCase, IReadOnlyDictionary<string, string> inputFiles, RefactoringResult result)
    {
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
    }
}
