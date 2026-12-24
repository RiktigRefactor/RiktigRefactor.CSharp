using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Functions as Extract Lambda / IIFE and Extract Method could write them if they had a bug: the verification refuses each, and only one of its rules sees what is wrong.</summary>
/// <remarks>The text that replaces another has the same length, because the verification is told where each part of the text is.</remarks>
public class ExtractionVerifierTests
{
    const string Code = "class Program { static long Sum(int left, int right) => left - right; static void Main() => Sum(1, 2); }";
    const string Lambda = "((Func<int, int, int>)(static (left, right) => left - right))(left, right)";
    const string Method = "static int Subtract(int left, int right)";

    [Fact]
    public async Task AcceptsWhatTheToolWrites()
    {
        Assert.Equal(RefactoringStatus.Success, (await ExtractLambdaAsync(Lambda, Lambda)).Status);
        Assert.Equal(RefactoringStatus.Success, (await ExtractMethodAsync(Method, Method)).Status);
    }

    [Theory]
    [InlineData("=> left - right", "=> left + right", "The compiler would give `left - right` another meaning")]
    [InlineData("(left, right)", "(right, left)", "The lambda would not receive the same variables", true)]
    [InlineData("static (left, right) => left", "(other, right)       => left", "`left` at 56 would bind to a different declaration")]
    [InlineData("Func<int, int, int>", "Func<int,int, long>", "`left - right` would have a different type, conversion, or symbol")]
    public async Task RefusesAnotherLambda(string written, string instead, string message, bool last = false)
        => AssertRefused(message, await ExtractLambdaAsync(written, instead, last));

    [Theory]
    [InlineData("private static", "public  static", "The new method would not be the private method that was planned")]
    [InlineData("int left, int right", "int right, int left", "The new method would not take the variables that the selection uses")]
    public async Task RefusesAnotherMethod(string written, string instead, string message)
        => AssertRefused(message, await ExtractMethodAsync(written, instead));

    static void AssertRefused(string message, RefactoringResult result)
    {
        Assert.Equal(RefactoringStatus.Refused, result.Status);
        var reason = Assert.Single(result.Reasons);
        Assert.Contains(message, reason.Message, StringComparison.Ordinal);
        Assert.Equal(RefusalCodes.InternalVerificationFailed, reason.Code);
    }

    static async Task<RefactoringResult> ExtractLambdaAsync(string written, string instead, bool last = false)
    {
        var (document, model, text, plan) = await PlanAsync(ExtractionForm.StaticLambda);
        var extracted = IifeWriter.Write(model, text, plan)!;
        var changed = extracted with { NewText = Replace(extracted.NewText, written, instead, last) };
        return await ExtractionSteps.ApplyAndVerifyAsync(document, plan, ExtractionForm.StaticLambda, changed, allowCallerInfoChanges: false, findFurtherProblem: null, TestContext.Current.CancellationToken);
    }

    static async Task<RefactoringResult> ExtractMethodAsync(string written, string instead)
    {
        var (document, model, text, plan) = await PlanAsync(ExtractionForm.Method);
        var home = MethodHome.Find(model, plan, TestContext.Current.CancellationToken)!;
        var extracted = MethodWriter.Write(model, text, plan, home, "Subtract");
        var (position, method) = extracted.InsertedFunction!.Value;
        var changed = extracted with { InsertedFunction = (position, Replace(method, written, instead, last: false)) };
        return await ExtractionSteps.ApplyAndVerifyAsync(
            document,
            plan,
            ExtractionForm.Method,
            changed,
            allowCallerInfoChanges: false,
            (newDocument, token) => MethodVerifier.FindProblemAsync(document, newDocument, plan, home, changed, token),
            TestContext.Current.CancellationToken);
    }

    static async Task<(Document Document, SemanticModel Model, SourceText Text, ExtractionPlan Plan)> PlanAsync(ExtractionForm form)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Usings.cs"] = "global using System;", ["Program.cs"] = Code });
        var document = solution.Projects.Single().Documents.Single(document => document.Name.EndsWith("Program.cs", StringComparison.Ordinal));
        const string Selected = "left - right";
        var (plan, problem) = await ExtractionSteps.AnalyzeAsync(document, new TextSpan(Code.IndexOf(Selected, StringComparison.Ordinal), Selected.Length), form, findPlaceProblem: null, TestContext.Current.CancellationToken);
        Assert.Null(problem);
        return (document, (await document.GetSemanticModelAsync(TestContext.Current.CancellationToken))!, await document.GetTextAsync(TestContext.Current.CancellationToken), plan!);
    }

    static string Replace(string text, string written, string instead, bool last)
    {
        Assert.Equal(written.Length, instead.Length);
        var start = last ? text.LastIndexOf(written, StringComparison.Ordinal) : text.IndexOf(written, StringComparison.Ordinal);
        Assert.True(start >= 0, $"`{written}` is not in the text that the tool writes: {text}");
        return text.Remove(start, written.Length).Insert(start, instead);
    }
}
