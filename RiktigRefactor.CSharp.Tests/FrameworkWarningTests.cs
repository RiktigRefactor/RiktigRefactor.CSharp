using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What a framework finds by name or attribute is not accounted for: the refactoring is done, with a warning.</summary>
public class FrameworkWarningTests
{
    const string Framework = """
        namespace Framework
        {
            public class TestAttribute : System.Attribute
            {
                public TestAttribute(params string[] data) { }
            }
        }

        namespace Godot
        {
            public class Node { }
        }
        """;

    const string Source = """
        class Order
        {
            [Framework.Test]
            public int Total(int quantity, string name) => quantity + name.Length;

            public static int[] Data => new int[0];

            [Framework.Test(nameof(Data))]
            public void Configure() { }

            static void Main() => System.Console.WriteLine(new Order().Total(3, "a") + Data.Length);
        }

        class Target
        {
        }

        class Player : Godot.Node
        {
            [Framework.Test]
            public static int Lives => 3;

            public int Speed;

            void Update() { }
        }
        """;

    [Fact]
    public Task MakeStaticWarnsAboutAnAttributeOfAFramework()
        => AssertWarnsAsync((solution, document) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, At("Total("), experimental: true), "`[TestAttribute]`");

    [Fact]
    public Task ReorderParametersWarnsAboutAnAttributeOfAFramework()
        => AssertWarnsAsync((solution, document) => ReorderParametersRefactoring.ReorderAsync(solution, document, At("Total("), ["name", "quantity"], allowEvaluationOrderChanges: true, experimental: true), "`[TestAttribute]`");

    [Fact]
    public Task MoveWarnsWhenAnAttributeOfAFrameworkIsGivenTheName()
        => AssertWarnsAsync((solution, document) => MoveStaticMemberRefactoring.MoveAsync(solution, document, At("Data =>"), "Target"), "is given the name of `Data`");

    [Fact]
    public Task MakeStaticWarnsAboutANameThatAFrameworkLooksUp()
        => AssertWarnsAsync((solution, document) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, At("Configure("), experimental: true), "a method named `Configure`");

    [Fact]
    public Task MoveWarnsAboutAnAttributeOfAFramework()
        => AssertWarnsAsync((solution, document) => MoveStaticMemberRefactoring.MoveAsync(solution, document, At("Lives =>"), "Target"), "`[TestAttribute]`");

    [Theory]
    [InlineData("Total(", "Sum", "`[TestAttribute]`")]
    [InlineData("Total(", "Configure", "a method named `Configure`")]
    [InlineData("Configure(", "SetUp", "a method named `Configure`")]
    [InlineData("Update(", "Refresh", "`Player` derives from `Node`")]
    [InlineData("Speed;", "Pace", "`Player` derives from `Node`")]
    public Task RenameWarns(string name, string newName, string expected)
        => AssertWarnsAsync((solution, document) => RenameRefactoring.RenameAsync(solution, document, At(name), newName), expected);

    static int At(string code) => Source.IndexOf(code, StringComparison.Ordinal);

    static async Task AssertWarnsAsync(Func<Solution, DocumentId, Task<RefactoringResult>> refactor, string expected)
    {
        var framework = CSharpCompilation.Create(
            "Framework",
            [CSharpSyntaxTree.ParseText(Framework, ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken)],
            ProgramRunner.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var image = new MemoryStream();
        Assert.True(framework.Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Source });
        var project = solution.Projects.Single();
        solution = solution.AddMetadataReference(project.Id, MetadataReference.CreateFromImage(image.ToArray()));

        var result = await refactor(solution, project.DocumentIds[0]);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Contains(result.Warnings, warning => warning.Code == WarningCodes.FrameworkMayUse && warning.Message.Contains(expected, StringComparison.Ordinal));
    }
}
