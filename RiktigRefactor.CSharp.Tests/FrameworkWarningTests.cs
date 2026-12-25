using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Tests.Infrastructure;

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

    [Theory]
    [InlineData("[Framework.Test] static int M(int a) => /*[*/a * 2/*]*/;", "TestAttribute")]
    [InlineData("[Own] static int M(int a) => /*[*/a * 2/*]*/;", "OwnAttribute")]
    [InlineData("[OwnValidation] static int M(int a) => /*[*/a * 2/*]*/;", "OwnValidationAttribute")]
    [InlineData("[Framework.Test] static int P { get { return /*[*/3 + Zero/*]*/; } }", "TestAttribute")]
    [InlineData("static int P { [Framework.Test] get { return /*[*/3 + Zero/*]*/; } }", "TestAttribute")]
    [InlineData("static int M(int a) { [Own] int L(int b) => /*[*/b * 2/*]*/; return L(a); }", "OwnAttribute")]
    [InlineData("static Func<int, int> M() => [Own] (int b) => /*[*/b * 2/*]*/;", "OwnAttribute")]
    [InlineData("[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)] static int M(int a) => /*[*/a * 2/*]*/;", null)]
    [InlineData("static int M(int a) { /*[*/[Own] int L(int b) => b * 2; return L(a);/*]*/ }", null)]
    public async Task ExtractMethodWarnsAboutAnAttributeThatIsNotOfDotNet(string member, string? attribute)
    {
        var result = await ExtractAsync(member);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Equal(attribute is null ? [] : [$"`[{attribute}]`"], result.Warnings.Where(warning => warning.Code == WarningCodes.FrameworkMayUse).Select(warning => AttributeIn(warning.Message)));
    }

    [Theory]
    [InlineData("[System.Runtime.Versioning.SupportedOSPlatform(\"linux\")] static int M(int a) => /*[*/a * 2/*]*/;")]
    [InlineData("[System.Diagnostics.CodeAnalysis.Experimental(\"X\")] static int M(int a) => /*[*/a * 2/*]*/;")]
    [InlineData("[System.Runtime.CompilerServices.Unknown] static int M(int a) => /*[*/a * 2/*]*/;")]
    [InlineData("[DerivedFromUnknown] static int M(int a) => /*[*/a * 2/*]*/;")]
    public async Task ExtractMethodRefusesAnUnknownAttributeOfDotNet(string member)
        => Assert.Equal(RefusalCodes.UnsupportedAttributeOrModifier, Assert.Single((await ExtractAsync(member)).Reasons).Code);

    static string AttributeIn(string message) => message[message.IndexOf("`[", StringComparison.Ordinal)..(message.IndexOf("]`", StringComparison.Ordinal) + 2)];

    static async Task<RefactoringResult> ExtractAsync(string member)
    {
        const string Attributes = """
             class OwnAttribute : Attribute { }
             class OwnValidationAttribute : System.ComponentModel.DataAnnotations.ValidationAttribute { }
             class DerivedFromUnknownAttribute : System.Runtime.CompilerServices.UnknownAttribute { }
             namespace System.Runtime.CompilerServices { class UnknownAttribute : Attribute { } }
             """;
        var source = "using System; class Program { static int Zero = 0; " + member + " static void Main() { } }\n" + Attributes;
        var (files, selection) = SelectionMarkers.Strip(new Dictionary<string, string> { ["Program.cs"] = source });
        var solution = CreateSolutionWithFramework(files["Program.cs"]);
        return await ExtractMethodRefactoring.ExtractAsync(solution, TestWorkspace.FindDocument(solution, "Program.cs"), Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(selection.Start, selection.End), "Extracted", cancellationToken: TestContext.Current.CancellationToken);
    }

    static int At(string code) => Source.IndexOf(code, StringComparison.Ordinal);

    static async Task AssertWarnsAsync(Func<Solution, DocumentId, Task<RefactoringResult>> refactor, string expected)
    {
        var solution = CreateSolutionWithFramework(Source);

        var result = await refactor(solution, TestWorkspace.FindDocument(solution, "Program.cs"));

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Contains(result.Warnings, warning => warning.Code == WarningCodes.FrameworkMayUse && warning.Message.Contains(expected, StringComparison.Ordinal));
    }

    static Solution CreateSolutionWithFramework(string source)
    {
        var framework = CSharpCompilation.Create(
            "Framework",
            [CSharpSyntaxTree.ParseText(Framework, ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken)],
            ProgramRunner.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var image = new MemoryStream();
        Assert.True(framework.Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = source });
        return solution.AddMetadataReference(solution.ProjectIds.Single(), MetadataReference.CreateFromImage(image.ToArray()));
    }
}
