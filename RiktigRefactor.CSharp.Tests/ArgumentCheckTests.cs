using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What Reorder Parameters checks after its change, for a change that a bug could make.</summary>
public class ArgumentCheckTests
{
    // The parameters have the same type, so a call that keeps its order still compiles, and every name in it means what it did.
    [Fact]
    public async Task RefusesACallThatKeepsItsOrder()
    {
        const string Code = "class Program { static int Minus(int left, int right) => left - right; static void Main() => Minus(5, 3); }";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Code });
        var document = solution.Projects.Single().Documents.Single();
        var root = (await document.GetSyntaxRootAsync(TestContext.Current.CancellationToken))!;
        var model = (await document.GetSemanticModelAsync(TestContext.Current.CancellationToken))!;
        var declaration = root.DescendantNodes().OfType<MethodDeclarationSyntax>().First();
        var function = (IMethodSymbol)model.GetDeclaredSymbol(declaration, TestContext.Current.CancellationToken)!;
        var (references, _) = await FunctionReferences.FindAsync(ReorderedFunction.Create(solution, function), TestContext.Current.CancellationToken);
        var (order, _) = ParameterOrder.Create(function, ["right", "left"]);
        var parameters = declaration.ParameterList.Parameters;
        var onlyTheDeclaration = SourceEdit.Replace(document.Id, TextSpan.FromBounds(parameters[0].SpanStart, parameters[1].Span.End), new CopyPiece(document.Id, parameters[1].Span), new LiteralPiece(", "), new CopyPiece(document.Id, parameters[0].Span));
        var rewrite = await RewrittenSolution.ApplyAsync(solution, [onlyTheDeclaration], [], TestContext.Current.CancellationToken);

        var problem = await ArgumentCheck.FindProblemAsync(rewrite, function, order!, references!.Calls, TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.InternalVerificationFailed, problem?.Code);
        Assert.Contains("would reach another parameter", problem!.Message, StringComparison.Ordinal);
    }
}
