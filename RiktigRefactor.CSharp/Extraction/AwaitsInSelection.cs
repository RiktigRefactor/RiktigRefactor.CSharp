using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// The <c>await</c>s of a selection, which make the new function async and its call awaited.
/// Where the code after an <c>await</c> runs, such as on the thread of a user interface, depends on how the awaited object goes on, so the call must go on as the last <c>await</c> of the selection did.
/// </summary>
/// <param name="First">The first <c>await</c>.</param>
/// <param name="GoesOnAnywhere">True when every <c>await</c> has <c>ConfigureAwait(false)</c>, as the one of the call then needs; false when none has.</param>
/// <param name="Problem">Why no single way to await the call goes on like the selection, or null.</param>
public record AwaitsInSelection(SyntaxNode First, bool GoesOnAnywhere, RefusalReason? Problem)
{
    static readonly string[] KnownTasks = ["System.Threading.Tasks.Task", "System.Threading.Tasks.Task`1", "System.Threading.Tasks.ValueTask", "System.Threading.Tasks.ValueTask`1"];

    /// <summary>What <c>ConfigureAwait</c> gives.</summary>
    static readonly string[] Configured =
    [
        "System.Runtime.CompilerServices.ConfiguredTaskAwaitable", "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1",
        "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable", "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1",
        "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1", "System.Runtime.CompilerServices.ConfiguredAsyncDisposable",
    ];

    const string YieldAwaitable = "System.Runtime.CompilerServices.YieldAwaitable";

    /// <returns>Null when the selection awaits nothing itself; what its lambdas and local functions await does not count.</returns>
    public static AwaitsInSelection? Find(SemanticModel model, SelectedCode selection, CancellationToken cancellationToken)
    {
        var awaits = selection.TopLevelNodes
            .SelectMany(node => node.DescendantNodesAndSelf(child => !ExtractionPreconditions.IsFunction(child)))
            .Where(IsAwait)
            .ToList();
        if (awaits.Count == 0)
        {
            return null;
        }

        var goOnAnywhere = awaits.ConvertAll(node => GoesOnAnywhereAfter(model, node, cancellationToken));
        if (goOnAnywhere.IndexOf(null) is >= 0 and var unknown)
        {
            return new(awaits[0], false, Refuse(awaits[unknown], "The code after this `await` goes on where the awaited object decides, which is not known here, and after the call it could go on somewhere else."));
        }

        return goOnAnywhere.Distinct().Count() == 1
            ? new(awaits[0], goOnAnywhere[0]!.Value, null)
            : new(awaits[0], false, Refuse(awaits[0], "The selection has `ConfigureAwait(false)` on some of its `await`s, so whether the code after it goes on in the captured context depends on how they run."));
    }

    public static bool IsAwait(SyntaxNode node) => node switch
    {
        AwaitExpressionSyntax => true,
        CommonForEachStatementSyntax loop => loop.AwaitKeyword.RawKind != 0,
        UsingStatementSyntax statement => statement.AwaitKeyword.RawKind != 0,
        LocalDeclarationStatementSyntax declaration => declaration.AwaitKeyword.RawKind != 0,
        _ => false,
    };

    public static bool IsKnownTask(Compilation compilation, ITypeSymbol type) => IsOneOf(compilation, type, KnownTasks);

    static bool IsOneOf(Compilation compilation, ITypeSymbol type, params string[] names)
        => names.Any(name => SymbolEqualityComparer.Default.Equals(compilation.GetTypeByMetadataName(name), type.OriginalDefinition));

    /// <returns>Null when that is not known.</returns>
    static bool? GoesOnAnywhereAfter(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken) => node switch
    {
        AwaitExpressionSyntax awaited => GoesOnAnywhereAfterAwaiting(model, awaited.Expression, model.GetTypeInfo(awaited.Expression, cancellationToken).Type, cancellationToken),
        CommonForEachStatementSyntax loop when model.GetTypeInfo(loop.Expression, cancellationToken).Type is { } type
            => IsOneOf(model.Compilation, type, Configured)
                ? IsConfiguredToGoOnAnywhere(model, loop.Expression, cancellationToken)
                : model.GetForEachStatementInfo(loop) is { MoveNextMethod.ReturnType: { } step } info && IsKnownTask(model.Compilation, step) && (info.DisposeMethod is null || IsKnownTask(model.Compilation, info.DisposeMethod.ReturnType)) ? false : null,
        UsingStatementSyntax { Expression: { } resource } => GoesOnAnywhereAfterDisposing(model, resource, cancellationToken),
        UsingStatementSyntax { Declaration: { } declaration } => GoesOnAnywhereAfterDisposing(model, declaration, cancellationToken),
        LocalDeclarationStatementSyntax { Declaration: { } declaration } => GoesOnAnywhereAfterDisposing(model, declaration, cancellationToken),
        _ => null,
    };

    static bool? GoesOnAnywhereAfterAwaiting(SemanticModel model, ExpressionSyntax expression, ITypeSymbol? type, CancellationToken cancellationToken) => type switch
    {
        null => null,
        _ when IsKnownTask(model.Compilation, type) || IsOneOf(model.Compilation, type, YieldAwaitable) => false,
        _ when IsOneOf(model.Compilation, type, Configured) => IsConfiguredToGoOnAnywhere(model, expression, cancellationToken),
        _ => null,
    };

    static bool? GoesOnAnywhereAfterDisposing(SemanticModel model, VariableDeclarationSyntax declaration, CancellationToken cancellationToken)
        => declaration.Variables is [{ Initializer.Value: { } resource }] ? GoesOnAnywhereAfterDisposing(model, resource, cancellationToken) : null;

    /// <summary>`IAsyncDisposable` returns a `ValueTask`; a type with only a `DisposeAsync` of its own is not known.</summary>
    static bool? GoesOnAnywhereAfterDisposing(SemanticModel model, ExpressionSyntax resource, CancellationToken cancellationToken)
    {
        var type = model.GetTypeInfo(resource, cancellationToken).Type;
        if (type is null)
        {
            return null;
        }

        if (IsOneOf(model.Compilation, type, Configured))
        {
            return IsConfiguredToGoOnAnywhere(model, resource, cancellationToken);
        }

        var disposable = model.Compilation.GetTypeByMetadataName("System.IAsyncDisposable");
        return type.AllInterfaces.Append(type).Contains(disposable, SymbolEqualityComparer.Default) ? false : null;
    }

    /// <summary>Reads the constant that `ConfigureAwait` is given in a chain of calls such as `items.ConfigureAwait(false).WithCancellation(token)`.</summary>
    static bool? IsConfiguredToGoOnAnywhere(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => IsConfiguredToGoOnAnywhere(model, parenthesized.Expression, cancellationToken),
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "ConfigureAwait" }, ArgumentList.Arguments: [var argument] }
            => model.GetConstantValue(argument.Expression, cancellationToken).Value is bool continuesOnCapturedContext ? !continuesOnCapturedContext : null,
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "WithCancellation" } access }
            => model.GetTypeInfo(access.Expression, cancellationToken).Type is { } type && IsOneOf(model.Compilation, type, Configured) ? IsConfiguredToGoOnAnywhere(model, access.Expression, cancellationToken) : false,
        _ => null,
    };

    static RefusalReason Refuse(SyntaxNode at, string message)
        => new(RefusalCodes.ContainsAwait, message, Ranges.FromSpan(at.SyntaxTree, at.Span), "Shrink the selection to exclude the `await`.");
}
