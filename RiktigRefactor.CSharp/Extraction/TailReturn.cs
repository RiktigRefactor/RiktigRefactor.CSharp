using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// How a selection returns from the function around it, when it is the end of that function's body and only <c>return</c> leaves it.
/// Whatever path it takes ends the function, so a call that is returned, or a call as the last statement of a function that returns no value, ends it the same way.
/// </summary>
/// <param name="Function">The method, accessor, operator, local function or lambda whose body the selection ends.</param>
/// <param name="ValueType">The type of the values the selection returns, which for an async function is what its task holds; null when it returns none.</param>
/// <param name="HasUnknownAsyncReturnType">True for an async function that returns a task-like type other than <c>Task</c> and <c>ValueTask</c>.</param>
public record TailReturn(IMethodSymbol Function, ITypeSymbol? ValueType, bool HasUnknownAsyncReturnType)
{
    static readonly string[] KnownTasks = ["System.Threading.Tasks.Task", "System.Threading.Tasks.Task`1", "System.Threading.Tasks.ValueTask", "System.Threading.Tasks.ValueTask`1"];

    /// <returns>Null when no <c>return</c> leaves the selection, something else does, or the selection is not a run of statements directly in a function's body up to its last one.</returns>
    public static TailReturn? Find(SemanticModel model, SelectedCode selection, CancellationToken cancellationToken)
    {
        if (selection.IsExpression || FindFunctionThatEndsWith(model, selection, cancellationToken) is not { } function)
        {
            return null;
        }

        var controlFlow = model.AnalyzeControlFlow(selection.Statements[0], selection.Statements[^1]);
        var onlyReturnsLeave = controlFlow is { Succeeded: true, ExitPoints: [_, ..] } && controlFlow.ExitPoints.All(exit => exit is ReturnStatementSyntax);
        if (!onlyReturnsLeave)
        {
            return null;
        }

        if (function.ReturnsVoid)
        {
            return new TailReturn(function, null, HasUnknownAsyncReturnType: false);
        }

        return function.IsAsync
            ? new TailReturn(function, (function.ReturnType as INamedTypeSymbol)?.TypeArguments.FirstOrDefault(), !IsKnownTask(model.Compilation, function.ReturnType))
            : new TailReturn(function, function.ReturnType, HasUnknownAsyncReturnType: false);
    }

    static IMethodSymbol? FindFunctionThatEndsWith(SemanticModel model, SelectedCode selection, CancellationToken cancellationToken)
    {
        if (selection.Statements[^1].Parent is not BlockSyntax { Parent: { } function } body || body.Statements[^1] != selection.Statements[^1])
        {
            return null;
        }

        var symbol = function switch
        {
            AnonymousFunctionExpressionSyntax lambda => model.GetSymbolInfo(lambda, cancellationToken).Symbol,
            LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax => model.GetDeclaredSymbol(function, cancellationToken),
            _ => null,
        };
        return symbol as IMethodSymbol;
    }

    static bool IsKnownTask(Compilation compilation, ITypeSymbol type)
        => KnownTasks.Any(name => SymbolEqualityComparer.Default.Equals(compilation.GetTypeByMetadataName(name), type.OriginalDefinition));
}
