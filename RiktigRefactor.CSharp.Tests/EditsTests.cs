using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Rename;

namespace RiktigRefactor.CSharp.Tests;

public class EditsTests
{
    const string Before = """
        class Program
        {
            static int Total(int price, int count)
            {
                var sum = price * count;
                var tax = sum / 5;
                return sum + tax;
            }

            static void Main() => System.Console.Write(Total(2, 5));
        }

        """;

    /// <summary>Two trees usually share the nodes that are the same in both, but not after the parser has read much else in between.</summary>
    [Fact]
    public async Task EachUseOfANameIsAnEditOfItsOwnThoughTheTreesShareNoNodes()
    {
        var before = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Before });
        var after = before.WithDocumentSyntaxRoot(TestWorkspace.FindDocument(before, "Program.cs"), ParseWithoutSharedNodes(Before.Replace("sum", "net", StringComparison.Ordinal)));

        var edits = await Edits.ComputeAsync(before, after, TestContext.Current.CancellationToken);

        Assert.Equal(["5:13 net", "6:19 net", "7:16 net"], edits.Select(edit => $"{edit.Start.Line}:{edit.Start.Column} {edit.NewText}"));
    }

    static SyntaxNode ParseWithoutSharedNodes(string text)
    {
        var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.Current.CancellationToken).GetRoot(TestContext.Current.CancellationToken);
        return root.ReplaceTokens(root.DescendantTokens(), (token, _) => token.WithAdditionalAnnotations(new SyntaxAnnotation()));
    }
}
