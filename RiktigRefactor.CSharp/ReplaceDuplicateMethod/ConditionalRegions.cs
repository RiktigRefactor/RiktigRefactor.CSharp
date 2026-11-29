using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

public static class ConditionalRegions
{
    /// <summary>True if <paramref name="node"/> is between an <c>#if</c> and its <c>#endif</c>, so it may not exist in every configuration.</summary>
    public static bool Contains(SyntaxNode node)
    {
        var openings = new Stack<int>();
        foreach (var directive in node.SyntaxTree.GetRoot().DescendantTrivia().Where(trivia => trivia.IsDirective))
        {
            if (directive.IsKind(SyntaxKind.IfDirectiveTrivia))
            {
                openings.Push(directive.SpanStart);
            }
            else if (directive.IsKind(SyntaxKind.EndIfDirectiveTrivia) && openings.TryPop(out var start) && start <= node.SpanStart && node.Span.End <= directive.Span.End)
            {
                return true;
            }
        }

        return false;
    }
}
