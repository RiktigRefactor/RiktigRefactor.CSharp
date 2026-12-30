using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

internal static class Directives
{
    internal static bool HasDirective(SyntaxTriviaList trivia) => trivia.Any(item => item.IsDirective);
}
