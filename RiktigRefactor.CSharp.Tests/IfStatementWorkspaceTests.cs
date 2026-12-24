using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.SplitAndCondition;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What the refactorings that restructure `if` statements refuse because of something elsewhere in the workspace, tried with one of them.</summary>
public class IfStatementWorkspaceTests
{
    const string Program = "class Program { static void Main(string[] args) { if (args != null && args.Length == 0) { } } }";

    [Fact]
    public async Task AProgramThatIsFineIsChanged()
        => Assert.Equal(RefactoringStatus.Success, (await SplitAsync("Program.cs")).Status);

    [Fact]
    public async Task AnErrorInAnotherFileIsRefused()
        => await AssertRefusedAsync("input-has-errors", "Program.cs", ("Broken.cs", "class Broken { int number = missing; }"));

    [Fact]
    public async Task GeneratedCodeIsRefused()
        => await AssertRefusedAsync("generated-code", "Program.g.cs");

    [Fact]
    public async Task AnInterceptorIsRefusedBecauseItNamesItsCallByPosition()
        => await AssertRefusedAsync(
            "unsupported-construct",
            "Program.cs",
            ("Interceptor.cs", "namespace System.Runtime.CompilerServices; class InterceptsLocationAttribute(int version, string data) : Attribute { public int Version => version; public string Data => data; }"));

    static async Task AssertRefusedAsync(string code, string programFile, params (string Name, string Text)[] otherFiles)
        => Assert.Equal(code, Assert.Single((await SplitAsync(programFile, otherFiles)).Reasons).Code);

    static Task<RefactoringResult> SplitAsync(string programFile, params (string Name, string Text)[] otherFiles)
    {
        var files = otherFiles.Append((Name: programFile, Text: Program)).ToDictionary(file => file.Name, file => file.Text, StringComparer.Ordinal);
        var solution = TestWorkspace.CreateSolution(files);
        var position = Program.IndexOf("if (", StringComparison.Ordinal);
        return SplitAndConditionRefactoring.SplitAsync(solution, TestWorkspace.FindDocument(solution, programFile), position, experimental: true, cancellationToken: TestContext.Current.CancellationToken);
    }
}
