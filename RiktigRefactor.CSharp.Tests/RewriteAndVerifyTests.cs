using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Edits as a refactoring with a bug could make them: the shared verification refuses each, and only one of its rules sees what is wrong.</summary>
public class RewriteAndVerifyTests
{
    const string Code = "class Program { static int Two(int number) => number + 2; static void Main() => Two(1); }";

    [Fact]
    public async Task AcceptsAnEditThatChangesNothing()
    {
        var result = await RunAsync(solution => [Replace(solution, "+ 2", new LiteralPiece("+  2"))]);

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    [Fact]
    public Task RefusesToDeleteANameByMistake()
        => ExpectRefusalAsync(RefusalCodes.InternalVerificationFailed, "`number` was rewritten unexpectedly", solution => [Replace(solution, "number + 2", new LiteralPiece("2"))]);

    [Fact]
    public Task RefusesToChangeTheTextOfANameThatShouldStay()
        => ExpectRefusalAsync(RefusalCodes.InternalVerificationFailed, "`number` could not be found after the change", solution => [SourceEdit.Insert(DocumentOf(solution), Code.IndexOf("number + 2", StringComparison.Ordinal), new LiteralPiece("@"))]);

    [Fact]
    public Task RefusesANameWrittenAsPlainText()
        => ExpectRefusalAsync(RefusalCodes.InternalVerificationFailed, "The edit wrote `Two`, which nothing checks", solution => [Replace(solution, "2;", new LiteralPiece("Two(2);"))]);

    [Fact]
    public Task RefusesAWrittenNameThatIsNotAtItsPlace()
        => ExpectRefusalAsync(
            RefusalCodes.InternalVerificationFailed,
            "The written name `Program` could not be found",
            solution => [Replace(solution, "2;", new LiteralPiece("@"), new NamePiece("Program", new BindsToNothing()), new LiteralPiece(".Two(2);"))]);

    [Fact]
    public async Task RefusesATypeThatIsNotTheIntendedOne()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Code });
        var compilation = await solution.Projects.Single().GetCompilationAsync(TestContext.Current.CancellationToken);
        var @long = compilation!.GetSpecialType(SpecialType.System_Int64);

        await ExpectRefusalAsync(RefusalCodes.BindingWouldChange, "The type `int` would not denote `long`", changed => [Replace(changed, "2;", new LiteralPiece("("), new TypePiece("int", @long), new LiteralPiece(")2;"))]);
    }

    // Every name still means the same.
    [Fact]
    public Task RefusesAnotherOperator()
        => ExpectRefusalAsync(
            RefusalCodes.BindingWouldChange,
            "The compiler would choose a different constructor, operator",
            solution => [Replace(solution, "+", new LiteralPiece("-"))]);

    static async Task ExpectRefusalAsync(string code, string message, Func<Solution, IReadOnlyList<SourceEdit>> edits)
    {
        var result = await RunAsync(edits);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        var reason = Assert.Single(result.Reasons);
        Assert.Contains(message, reason.Message, StringComparison.Ordinal);
        Assert.Equal(code, reason.Code);
    }

    static Task<RefactoringResult> RunAsync(Func<Solution, IReadOnlyList<SourceEdit>> edits)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Code });
        return RewriteAndVerify.RunStrictlyAsync(solution, edits(solution), [], (_, _) => false, new Dictionary<string, string>(), allowCallerInfoChanges: false, TestContext.Current.CancellationToken);
    }

    static SourceEdit Replace(Solution solution, string text, params SourcePiece[] pieces)
        => SourceEdit.Replace(DocumentOf(solution), new TextSpan(Code.IndexOf(text, StringComparison.Ordinal), text.Length), pieces);

    static DocumentId DocumentOf(Solution solution) => solution.Projects.Single().DocumentIds[0];
}
