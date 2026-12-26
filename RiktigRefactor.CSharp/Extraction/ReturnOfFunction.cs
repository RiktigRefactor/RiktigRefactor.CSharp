using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// How a selection returns from the function around it, when only <c>return</c> leaves it and no path goes on after it.
/// Whatever path it takes ends the function, so a call that is returned ends it the same way.
/// In a function that returns no value, that is a call with a <c>return;</c> after it, or without one where the function ends anyway.
/// </summary>
/// <param name="Function">The method, accessor, operator, local function or lambda that the selection returns from.</param>
/// <param name="ValueType">The type of the values the selection returns, which for an async function is what its task holds; null when it returns none.</param>
/// <param name="HasUnknownAsyncReturnType">True for an async function that returns a task-like type other than <c>Task</c> and <c>ValueTask</c>.</param>
/// <param name="NeedsReturnAfterCall">True when the function returns no value and has code that could run after the call.</param>
public record ReturnOfFunction(IMethodSymbol Function, ITypeSymbol? ValueType, bool HasUnknownAsyncReturnType, bool NeedsReturnAfterCall)
{
    static readonly string[] KnownTasks = ["System.Threading.Tasks.Task", "System.Threading.Tasks.Task`1", "System.Threading.Tasks.ValueTask", "System.Threading.Tasks.ValueTask`1"];

    /// <returns>Null when no <c>return</c> leaves the selection, something else does, or a path goes on after it to code that the function has there.</returns>
    public static ReturnOfFunction? Find(SemanticModel model, SelectedCode selection, CancellationToken cancellationToken)
    {
        if (selection.IsExpression || FindFunctionAround(model, selection.Statements[0], cancellationToken) is not { } function)
        {
            return null;
        }

        var controlFlow = model.AnalyzeControlFlow(selection.Statements[0], selection.Statements[^1]);
        var onlyReturnsLeave = controlFlow is { Succeeded: true, ExitPoints: [_, ..] } && controlFlow.ExitPoints.All(exit => exit is ReturnStatementSyntax);
        var isAtEnd = EndsFunction(selection.Statements[^1]);
        if (!onlyReturnsLeave || (controlFlow!.EndPointIsReachable && !isAtEnd))
        {
            return null;
        }

        var valueType = function switch
        {
            { ReturnsVoid: true } => null,
            { IsAsync: true } => (function.ReturnType as INamedTypeSymbol)?.TypeArguments.FirstOrDefault(),
            _ => function.ReturnType,
        };
        return new ReturnOfFunction(function, valueType, function is { ReturnsVoid: false, IsAsync: true } && !IsKnownTask(model.Compilation, function.ReturnType), valueType is null && !isAtEnd);
    }

    /// <summary>True if the function ends when the end of the statement is reached: it is the last one of the body, or of a block or branch of an `if` that is.</summary>
    public static bool EndsFunction(StatementSyntax statement) => statement.Parent switch
    {
        BlockSyntax block when block.Statements[^1] != statement => false,
        BlockSyntax { Parent: { } function } when ExtractionPreconditions.IsFunction(function) => true,
        BlockSyntax block => EndsFunction(block),
        IfStatementSyntax ifStatement => EndsFunction(ifStatement),
        ElseClauseSyntax { Parent: IfStatementSyntax ifStatement } => EndsFunction(ifStatement),
        _ => false,
    };

    static IMethodSymbol? FindFunctionAround(SemanticModel model, StatementSyntax statement, CancellationToken cancellationToken)
    {
        var function = statement.Ancestors().FirstOrDefault(ExtractionPreconditions.IsFunction);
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
