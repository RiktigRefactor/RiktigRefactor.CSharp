using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Changes as Remove Unused Returned Value with a bug could make them: the verification refuses each, and only one of its rules sees what is wrong.</summary>
public class RemoveUnusedReturnedValueVerifierTests
{
    const string Program = """
        class Program
        {
            static (int, int) Both() { return (1, 2); }
            /* another method */
            static void Main() { var (first, second) = Both(); long sum = 3; System.Console.WriteLine(first + sum); }
        }
        """;

    /// <summary>The compiler needs a constructor of this attribute for a nullable type in a signature, and looks for it only when it writes the assembly.</summary>
    const string UnusableNullableAttribute = "namespace System.Runtime.CompilerServices { class NullableAttribute : Attribute { } class NullableContextAttribute : Attribute { } }";

    static readonly (string Old, string New)[] SecondValueRemoved = [("(int, int)", "int"), ("(1, 2)", "1"), ("var (", "var "), (", second)", "")];

    [Fact]
    public async Task AcceptsTheRightChange()
        => Assert.Null(await FindProblemAsync(SecondValueRemoved));

    [Fact]
    public async Task RefusesAnotherConversionOfTheValueThatIsLeft()
        => AssertRefused(
            RefusalCodes.BindingWouldChange,
            "converted in another way",
            await FindProblemAsync([("(int, int)", "int"), ("(1, 2)", "1"), ("var (", "long "), (", second)", "")]));

    [Fact]
    public async Task RefusesAnotherConversionElsewhere()
        => AssertRefused(RefusalCodes.BindingWouldChange, "would choose a different constructor, operator, conversion", await FindProblemAsync([.. SecondValueRemoved, ("sum = 3", "sum = 3L")]));

    [Fact]
    public async Task RefusesAnErrorThatTheCompilerFindsWhenItWritesTheAssembly()
        => AssertRefused(RefusalCodes.WouldIntroduceErrors, "CS0656", await FindProblemAsync([.. SecondValueRemoved, ("/* another method */", "\n#nullable enable\nstatic void Print(string? text) { }\n#nullable restore\n")]));

    static void AssertRefused(string code, string message, RefusalReason? reason)
    {
        Assert.Contains(message, reason?.Message, StringComparison.Ordinal);
        Assert.Equal(code, reason!.Code);
    }

    /// <summary>What the verification finds after <paramref name="replacements"/>, which should take away the second value.</summary>
    static async Task<RefusalReason?> FindProblemAsync((string Old, string New)[] replacements)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Program, ["Attributes.cs"] = UnusableNullableAttribute });
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        var model = (await solution.GetDocument(document)!.GetSemanticModelAsync(TestContext.Current.CancellationToken))!;
        var value = ReturnedValue.Find(model, Program.IndexOf("2)", StringComparison.Ordinal), TestContext.Current.CancellationToken)!;
        var function = ReturningFunction.Read(solution, value.Function, model, TestContext.Current.CancellationToken).Function!;
        var references = (await FunctionReferences.FindAsync(ReorderedFunction.Create(solution, value.Function), TestContext.Current.CancellationToken)).References!;
        var edits = replacements.Select(replacement => SourceEdit.Replace(document, new TextSpan(Program.IndexOf(replacement.Old, StringComparison.Ordinal), replacement.Old.Length), new LiteralPiece(replacement.New)));
        var rewrite = await RewrittenSolution.ApplyAsync(solution, edits, TestContext.Current.CancellationToken);
        return await new RemovedValueCheck(function, [.. references.Calls.Select(call => ReceivedValues.Of(call)!)], value.Index).FindProblemAsync(rewrite, TestContext.Current.CancellationToken);
    }
}
