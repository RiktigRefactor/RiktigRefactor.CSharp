using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Finds code that changes a value that flows with the execution, such as an <c>AsyncLocal</c> or the current culture.
/// An async function puts such values back when it returns, so code after a call of it would not see a change that it saw when the code was in place.
/// It looks at the selected code and at the code of the workspace that this calls; what a library changes without saying so is a documented limitation.
/// </summary>
public class AmbientValues
{
    static readonly HashSet<string> Properties = new(StringComparer.Ordinal)
    {
        "System.Threading.AsyncLocal<T>.Value",
        "System.Globalization.CultureInfo.CurrentCulture", "System.Globalization.CultureInfo.CurrentUICulture",
        "System.Threading.Thread.CurrentCulture", "System.Threading.Thread.CurrentUICulture", "System.Threading.Thread.CurrentPrincipal",
        "System.Diagnostics.Activity.Current", "System.Transactions.Transaction.Current", "System.Web.HttpContext.Current",
        "Microsoft.AspNetCore.Http.IHttpContextAccessor.HttpContext", "Microsoft.AspNetCore.Http.HttpContextAccessor.HttpContext",
    };

    static readonly HashSet<string> Methods = new(StringComparer.Ordinal)
    {
        "System.Threading.SynchronizationContext.SetSynchronizationContext",
        "System.Threading.ExecutionContext.SuppressFlow", "System.Threading.ExecutionContext.RestoreFlow", "System.Threading.ExecutionContext.Restore",
        "System.Threading.AsyncFlowControl.Undo", "System.Threading.AsyncFlowControl.Dispose",
        "System.Diagnostics.Activity.Start", "System.Diagnostics.Activity.Stop", "System.Diagnostics.Activity.Dispose",
        "System.Runtime.Remoting.Messaging.CallContext.LogicalSetData", "System.Runtime.Remoting.Messaging.CallContext.SetData", "System.Runtime.Remoting.Messaging.CallContext.FreeNamedDataSlot",
    };

    /// <summary>Methods of logging and tracing libraries whose result ends what they begin when it is disposed.</summary>
    static readonly HashSet<string> NamesOfMethodsThatBeginScopes = new(StringComparer.Ordinal) { "BeginScope", "StartActivity", "PushProperty", "PushProperties", "PushScope", "PushNestedState" };

    readonly Solution _solution;
    readonly CancellationToken _cancellationToken;
    readonly HashSet<ISymbol> _seen = new(SymbolEqualityComparer.Default);

    AmbientValues(Solution solution, CancellationToken cancellationToken)
    {
        this._solution = solution;
        this._cancellationToken = cancellationToken;
    }

    /// <summary>Refuses an async extraction when the code after the selection could miss a change that the selection makes.</summary>
    public static async Task<RefusalReason?> FindChangeAsync(Solution solution, SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        if (plan.Awaits is null || EndsEverythingInTheFunction(plan))
        {
            return null;
        }

        var operations = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken).ToList();
        foreach (var operation in operations)
        {
            if (await new AmbientValues(solution, cancellationToken).FindAsync([operation]).ConfigureAwait(false) is { } change)
            {
                return new RefusalReason(
                    RefusalCodes.ContainsAwait,
                    $"`{ShortText.Of(change)}` changes a value that flows with the execution, and an async function puts it back when it returns, so the code after the call would not see the change.",
                    Ranges.FromSpan(operation.Syntax.SyntaxTree, operation.Syntax.Span),
                    "Shrink the selection to exclude the change, or put it in a `using` that the selection holds.");
            }
        }

        return null;
    }

    /// <summary>True if no code of the function runs after the selection: the function is async itself, and puts the values back for its callers.</summary>
    static bool EndsEverythingInTheFunction(ExtractionPlan plan)
    {
        if (plan.Selection.IsExpression || (plan.ReturnOfFunction is null && !ReturnOfFunction.EndsFunction(plan.Selection.Statements[^1])))
        {
            return false;
        }

        var function = plan.Selection.Statements[0].Ancestors().First(ExtractionPreconditions.IsFunction);
        var around = plan.Selection.Statements[0].Ancestors().TakeWhile(node => node != function).ToList();
        return !around.Exists(node => node is TryStatementSyntax or UsingStatementSyntax or CommonForEachStatementSyntax or LockStatementSyntax)
            && !function.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Any(declaration => declaration.UsingKeyword.RawKind != 0 && !plan.Selection.Span.Contains(declaration.Span));
    }

    async Task<SyntaxNode?> FindAsync(IEnumerable<IOperation> operations)
    {
        foreach (var operation in operations)
        {
            if (ChangesValue(operation))
            {
                return operation.Syntax;
            }

            foreach (var called in CalledMethods(operation))
            {
                if (await FindInMethodAsync(called).ConfigureAwait(false) is not null)
                {
                    return operation.Syntax;
                }
            }
        }

        return null;
    }

    async Task<SyntaxNode?> FindInMethodAsync(IMethodSymbol method)
    {
        var definition = method.OriginalDefinition;
        if (!this._seen.Add(definition))
        {
            return null;
        }

        IEnumerable<ISymbol> targets = [definition];
        if (definition.ContainingType?.TypeKind == TypeKind.Interface)
        {
            targets = targets.Concat(await SymbolFinder.FindImplementationsAsync(definition, this._solution, cancellationToken: this._cancellationToken).ConfigureAwait(false));
        }
        else if (definition.IsVirtual || definition.IsAbstract || definition.IsOverride)
        {
            targets = targets.Concat(await SymbolFinder.FindOverridesAsync(definition, this._solution, cancellationToken: this._cancellationToken).ConfigureAwait(false));
        }

        foreach (var reference in targets.OfType<IMethodSymbol>().Where(target => !target.IsAsync).SelectMany(target => target.DeclaringSyntaxReferences))
        {
            if (this._solution.GetDocument(reference.SyntaxTree) is not { } document)
            {
                continue;
            }

            var model = (await document.GetSemanticModelAsync(this._cancellationToken).ConfigureAwait(false))!;
            var syntax = await reference.GetSyntaxAsync(this._cancellationToken).ConfigureAwait(false);
            if (model.GetOperation(syntax, this._cancellationToken) is { } body && await FindAsync(body.DescendantsAndSelf()).ConfigureAwait(false) is { } change)
            {
                return change;
            }
        }

        return null;
    }

    static IEnumerable<IMethodSymbol> CalledMethods(IOperation operation) => operation switch
    {
        IInvocationOperation invocation => [invocation.TargetMethod],
        IObjectCreationOperation { Constructor: { } constructor } => [constructor],
        IPropertyReferenceOperation { Property: { } property } => new[] { property.GetMethod, property.SetMethod }.OfType<IMethodSymbol>(),
        IMethodReferenceOperation { Method: { } method } => [method],
        IBinaryOperation { OperatorMethod: { } method } => [method],
        IUnaryOperation { OperatorMethod: { } method } => [method],
        IConversionOperation { OperatorMethod: { } method } => [method],
        _ => [],
    };

    static bool ChangesValue(IOperation operation) => operation switch
    {
        IPropertyReferenceOperation { Property: { } property, Parent: IAssignmentOperation assignment } => assignment.Target == operation && Properties.Contains(NameOf(property)),
        IInvocationOperation { TargetMethod: { } method } => Methods.Contains(NameOf(method)) || (NamesOfMethodsThatBeginScopes.Contains(method.Name) && !IsEndedByUsing(operation)),
        IObjectCreationOperation { Type: { } type } => type.ToDisplayString() == "System.Transactions.TransactionScope" && !IsEndedByUsing(operation),
        _ => false,
    };

    static string NameOf(ISymbol member) => $"{member.OriginalDefinition.ContainingType?.ToDisplayString()}.{member.Name}";

    static bool IsEndedByUsing(IOperation operation)
    {
        var holder = operation.Parent;
        while (holder is IConversionOperation or IParenthesizedOperation or IVariableInitializerOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation)
        {
            holder = holder.Parent;
        }

        return holder is IUsingOperation or IUsingDeclarationOperation;
    }
}
