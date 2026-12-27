using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.ExtractObjectFromArguments;
using RiktigRefactor.CSharp.IntroduceParameter;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Code outside the workspace can use what is public, and the tool can't update it, so every refactoring that changes such a declaration warns.</summary>
public class VisibleOutsideWorkspaceTests
{
    const string Source = """
        internal class Order
        {
            public int Price = 2;

            public int Total(int quantity) { return Price * quantity; }

            public static int TotalOf(Order order, int quantity) => order.Price * quantity;

            public static int Twice(int number) => number * 2;

            public static int Double(int number) => number * 2;

            static void Main() => System.Console.WriteLine(new Order().Total(3) + Order.TotalOf(new Order(), 3) + Order.Twice(4) + Order.Double(5));
        }

        public class Pricing
        {
        }
        """;

    static readonly Dictionary<string, (string At, Func<Solution, DocumentId, int, Task<RefactoringResult>> Refactor)> Refactorings = new(StringComparer.Ordinal)
    {
        ["Rename"] = ("Twice(", (solution, document, at) => RenameRefactoring.RenameAsync(solution, document, at, "Second")),
        ["Rename a parameter"] = ("quantity)", (solution, document, at) => RenameRefactoring.RenameAsync(solution, document, at, "count")),
        ["Move Static Member"] = ("Twice(", (solution, document, at) => MoveStaticMemberRefactoring.MoveAsync(solution, document, at, "Pricing")),
        ["Make Method Static"] = ("Total(", (solution, document, at) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, at, experimental: true)),
        ["Convert Static Method to Instance Method"] = ("TotalOf(", (solution, document, at) => ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, at, "order", experimental: true)),
        ["Replace Duplicate Method with Call"] = ("Twice(", (solution, document, at) => ReplaceDuplicateMethodRefactoring.ReplaceAsync(solution, document, At("Double("), document, at, experimental: true)),
        ["Introduce Parameter"] = ("Twice(", (solution, document, at) => IntroduceParameterRefactoring.IntroduceAsync(solution, document, new TextSpan(at + "Twice(int number) => number * ".Length, 1), "factor", experimental: true)),
        ["Replace Parameter with Value"] = ("quantity)", (solution, document, at) => ReplaceParameterWithValueRefactoring.ReplaceAsync(solution, document, at, experimental: true)),
        ["Extract Object from Arguments"] = ("Twice(", (solution, document, at) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(solution, document, at, ["number"], "Input", experimental: true)),
        ["Reorder Parameters"] = ("TotalOf(", (solution, document, at) => ReorderParametersRefactoring.ReorderAsync(solution, document, at, ["quantity", "order"], experimental: true)),
    };

    public static TheoryData<string> Names => [.. Refactorings.Keys];

    [Theory]
    [MemberData(nameof(Names))]
    public async Task ChangingWhatIsPublicWarnsAtItsDeclaration(string name)
    {
        var (at, _) = Refactorings[name];

        var result = await RefactorAsync(name, Source.Replace("internal class", "public   class", StringComparison.Ordinal));

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        var warning = Assert.Single(result.Warnings);
        Assert.Equal(WarningCodes.VisibleOutsideWorkspace, warning.Code);
        Assert.Equal(LineOf(at), warning.Location!.Start.Line);
    }

    [Theory]
    [MemberData(nameof(Names))]
    public async Task ChangingWhatOnlyTheAssemblySeesDoesNotWarn(string name)
    {
        var result = await RefactorAsync(name, Source);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Empty(result.Warnings);
    }

    static int At(string code) => Source.IndexOf(code, StringComparison.Ordinal);

    static int LineOf(string code) => Source[..At(code)].Count(character => character == '\n') + 1;

    static Task<RefactoringResult> RefactorAsync(string name, string source)
    {
        var (at, refactor) = Refactorings[name];
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source });
        return refactor(solution, solution.Projects.Single().DocumentIds[0], At(at));
    }
}
