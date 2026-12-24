using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Changes as a refactoring of <c>if</c> statements with a bug could plan them: the verification refuses each, and only one of its rules sees what is wrong.</summary>
public class RestructuringVerifierTests
{
    const string Code = "class Program { static int number; static void Main() { if (number > 0) { number = 1 - number; } } }";

    [Fact]
    public async Task RefusesATreeThatIsNotTheExpectedOne()
        => AssertRefused(RefusalCodes.InternalVerificationFailed, "does not parse as intended", await ApplyAsync("1 - number", "1 + number", expected: Code));

    [Fact]
    public async Task RefusesAnotherOperatorInTheMember()
        => AssertRefused(RefusalCodes.BindingWouldChange, "would choose a different constructor, operator", await ApplyAsync("1 - number", "1 + number", Code.Replace("1 - number", "1 + number", StringComparison.Ordinal)));

    [Fact]
    public async Task RefusesAnotherOperatorInACopy()
        => AssertRefused(
            RefusalCodes.BindingWouldChange,
            "would choose a different constructor, operator",
            await ApplyAsync("1 - number", "1 + number", Code.Replace("1 - number", "1 + number", StringComparison.Ordinal), isCopy: true));

    static void AssertRefused(string code, string message, RefactoringResult result)
    {
        Assert.Equal(RefactoringStatus.Refused, result.Status);
        var reason = Assert.Single(result.Reasons);
        Assert.Contains(message, reason.Message, StringComparison.Ordinal);
        Assert.Equal(code, reason.Code);
    }

    /// <param name="isCopy">True to plan the statement in the <c>if</c> as one that the change writes again, which is compared apart from the rest of the member.</param>
    static async Task<RefactoringResult> ApplyAsync(string written, string instead, string expected, bool isCopy = false)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Code });
        var document = solution.Projects.Single().DocumentIds[0];
        var position = Code.IndexOf("if (", StringComparison.Ordinal);
        var context = await CursorContext.ReadAsync(solution, document, position, TestContext.Current.CancellationToken);
        var start = Code.IndexOf(written, StringComparison.Ordinal);
        var difference = written.Zip(instead).TakeWhile(pair => pair.First == pair.Second).Count();
        var restructuring = new Restructuring(
            [SourceEdit.Replace(document, new TextSpan(start + difference, 1), new LiteralPiece(instead.Substring(difference, 1)))],
            await CSharpSyntaxTree.ParseText(expected, cancellationToken: TestContext.Current.CancellationToken).GetRootAsync(TestContext.Current.CancellationToken),
            position)
        {
            CopiedStatement = isCopy ? StatementIn(context.FindIf()!) : null,
            FindNewCopies = changed => [StatementIn(changed)],
        };
        return await restructuring.ApplyAsync(context, allowCallerInfoChanges: false, TestContext.Current.CancellationToken);
    }

    static StatementSyntax StatementIn(IfStatementSyntax statement) => ((BlockSyntax)statement.Statement).Statements[0];
}
