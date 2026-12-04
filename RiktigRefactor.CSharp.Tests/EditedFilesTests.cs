using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Files that no proven refactoring may edit.</summary>
public class EditedFilesTests
{
    const string Code = "class Program { static int Two() => 1 + int.Parse(\"1\"); static void Main() => Two(); } class Target { }";

    // The next build would write the file again, without the change.
    [Fact]
    public async Task EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["/app/obj/Debug/Program.cs"] = Code });
        solution = solution.WithProjectFilePath(solution.ProjectIds[0], "/app/App.csproj");

        var results = await RefactorAsync(solution);

        Assert.All(results, result => Assert.Contains("generated code", Assert.Single(result.Reasons).Message, StringComparison.Ordinal));
    }

    // The interceptor names a call by line and column, which every one of these edits can shift.
    [Fact]
    public async Task EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>
        {
            ["Program.cs"] = Code,
            ["Zero.cs"] = "static class Zero { [System.Runtime.CompilerServices.InterceptsLocation(\"Program.cs\", 1, 82)] public static int Two() => 0; }",
        });

        var results = await RefactorAsync(solution);

        Assert.All(results, result => Assert.Equal("unsupported-construct", Assert.Single(result.Reasons).Code));
    }

    static async Task<RefactoringResult[]> RefactorAsync(Solution solution)
    {
        var document = solution.Projects.Single().DocumentIds[0];
        var method = Code.IndexOf("Two", StringComparison.Ordinal);
        var selection = new TextSpan(Code.IndexOf("int.Parse", StringComparison.Ordinal), "int.Parse(\"1\")".Length);
        return
        [
            await RenameRefactoring.RenameAsync(solution, document, method, "Second", TestContext.Current.CancellationToken),
            await ExtractIifeRefactoring.ExtractAsync(solution, document, selection, cancellationToken: TestContext.Current.CancellationToken),
            await MoveStaticMemberRefactoring.MoveAsync(solution, document, method, "Target", widenAccessibility: true, cancellationToken: TestContext.Current.CancellationToken),
        ];
    }
}
