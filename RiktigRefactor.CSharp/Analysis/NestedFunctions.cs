using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Recognizes the code in a function that runs when a delegate or a local function is called, and that can capture variables. The clauses of a query are lambdas.</summary>
public static class NestedFunctions
{
    public static bool IsNestedFunction(SyntaxNode node) => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax;

    /// <summary>True if <paramref name="node"/> is in a function nested in <paramref name="outer"/>, one of its ancestors.</summary>
    public static bool IsInsideOne(SyntaxNode node, SyntaxNode outer) => node.Ancestors().TakeWhile(ancestor => ancestor != outer).Any(IsNestedFunction);

    internal static SyntaxNode FunctionAround(SyntaxNode node)
        => node.Ancestors().First(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or CompilationUnitSyntax);
}
