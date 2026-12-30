using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

static class Directives
{
    internal static bool HasDirective(SyntaxTriviaList trivia) => trivia.Any(item => item.IsDirective);
}
