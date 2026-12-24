using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Reorder Parameters in workspaces the case format can't express: code that does not compile, interceptors, generated code and linked files; and what it warns about.</summary>
public class ReorderParametersWorkspaceTests
{
    const string Calculator = "class Calculator { public static int Minus(int left, int right) => left - right; }";

    const string Program = "class Program { static void Main() { if (Calculator.Minus(5, 3) != 2) throw new System.Exception(); } }";

    // A call in code that does not compile might not be found.
    [Fact]
    public async Task AnErrorInAnotherFileIsRefused()
        => await AssertRefusedAsync("input-has-errors", "class Broken { int number = Calculator.Minus(missing); }");

    [Fact]
    public async Task AnInterceptorIsRefusedBecauseItNamesItsCallByPosition()
        => await AssertRefusedAsync("unsupported-construct", "namespace System.Runtime.CompilerServices; class InterceptsLocationAttribute(int version, string data) : Attribute { public int Version => version; public string Data => data; }");

    // Generated code can't be edited, and its call would still compile, with its arguments for the wrong parameters.
    [Fact]
    public async Task ACallInGeneratedCodeIsRefused()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Calculator.Minus(8, 1); }");
        solution = AddDocument(solution, "Program.cs", Calculator + Program);

        Assert.Equal(RefusalCodes.GeneratedCode, Assert.Single((await SwapAsync(solution)).Reasons).Code);
    }

    [Fact]
    public async Task ANameInGeneratedCodeIsAccepted()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static string Run() => nameof(Calculator.Minus); }");
        solution = AddDocument(solution, "Program.cs", Calculator + Program);

        Assert.Equal(RefactoringStatus.Success, (await SwapAsync(solution)).Status);
    }

    // Each project has its own copy of the function, and only one is found.
    [Fact]
    public async Task AFileLinkedIntoTwoProjectsIsRefused()
        => Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single((await SwapAsync(LinkedIntoTwoProjects(Calculator))).Reasons).Code);

    [Fact]
    public async Task APublicFunctionIsWarnedAboutBecauseOtherCallersStillCompile()
    {
        var result = await SwapAsync(TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = "public " + Calculator + Program }));

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.Equal(WarningCodes.VisibleOutsideWorkspace, Assert.Single(result.Warnings).Code);
    }

    [Fact]
    public async Task AnInternalFunctionIsNotWarnedAbout()
    {
        var result = await SwapAsync(TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = Calculator + Program }));

        Assert.Equal(RefactoringStatus.Success, result.Status);
        Assert.Empty(result.Warnings);
    }

    static async Task AssertRefusedAsync(string code, string otherFile)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = Calculator + Program, ["Other.cs"] = otherFile });

        Assert.Equal(code, Assert.Single((await SwapAsync(solution)).Reasons).Code);
    }

    static async Task<RefactoringResult> SwapAsync(Solution solution)
    {
        var document = solution.Projects.First().Documents.First(document => document.Name is "Program.cs" or "Shared.cs");
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        return await ReorderParametersRefactoring.ReorderAsync(solution, document.Id, text.IndexOf("Minus(", StringComparison.Ordinal), ["right", "left"], experimental: true, cancellationToken: TestContext.Current.CancellationToken);
    }
}
