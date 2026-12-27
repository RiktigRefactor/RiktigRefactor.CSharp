using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IntroduceParameter;

/// <summary>
/// An expression that is not a constant, which the callers will evaluate.
/// The function has to evaluate it exactly once in each call, before anything that it does or that could change the value, so that only the call itself is in between.
/// </summary>
public class MovedExpression
{
    readonly Selection _selection;
    readonly IMethodSymbol _function;
    readonly BlockSyntax? _body;
    readonly CancellationToken _cancellationToken;
    readonly IOperation? _operation;
    readonly OperationEffects _effects;

    public MovedExpression(Selection selection, IMethodSymbol function, BlockSyntax? body, CancellationToken cancellationToken)
    {
        this._selection = selection;
        this._function = function;
        this._body = body;
        this._cancellationToken = cancellationToken;
        this._operation = WrittenOperations.Of(selection.Model, selection.Expression, cancellationToken);
        this._effects = new OperationEffects(selection.Model, selection.Solution, cancellationToken);
    }

    /// <summary>Gets a value indicating whether anything but reading what other code may change happens.</summary>
    public bool RunsCode => (this._effects.Of(this._operation!, this._body!) & ~Effects.ReadsMemory) != Effects.None;

    public RefusalReason? FindProblem() => FindProblemWithFunction() ?? FindProblemWithParts() ?? FindProblemWithPlace();

    RefusalReason Refuse(string code, string message, string? suggestion = null) => new(code, message, this._selection.Location, suggestion);

    RefusalReason? FindProblemWithFunction()
    {
        if (this._body is null)
        {
            return Refuse(RefusalCodes.UnsupportedBody, "The body of the function is an expression (`=>`), and only a constant is moved out of one.");
        }

        if (this._function.IsAsync || this._function.IsIterator || SynchronizedFunctions.IsSynchronized(this._function))
        {
            return Refuse(RefusalCodes.EvaluationOrder, "The function is `async`, an iterator or synchronized, so its body does not simply run at the call, and only a constant can be moved out of it.");
        }

        return this._selection.Expression.Ancestors().TakeWhile(ancestor => ancestor != this._body).Any(ancestor => ancestor is CheckedExpressionSyntax or CheckedStatementSyntax)
            ? Refuse(RefusalCodes.ArithmeticContext, "The expression is inside `checked` or `unchecked`, which would not be around it at the calls.")
            : null;
    }

    RefusalReason? FindProblemWithParts()
    {
        if (this._operation is null)
        {
            return Refuse(RefusalCodes.UnsupportedConstruct, "The compiler does not tell how the expression is evaluated.");
        }

        foreach (var part in this._operation.DescendantsAndSelf())
        {
            if (!IntroducedExpression.IsMovable(part))
            {
                return Refuse(RefusalCodes.UnsupportedConstruct, $"`{ShortText.Of(part.Syntax)}` is not known to do the same when a caller evaluates it.");
            }

            if (part is IInstanceReferenceOperation && this._function.ContainingType.IsValueType)
            {
                return Refuse(RefusalCodes.StructThis, "The expression uses the struct that the function is called on, which can be a copy, and the caller would use another one.");
            }

            if (IntroducedExpression.ObservesTheFunction(part))
            {
                return Refuse(RefusalCodes.MethodIdentityObservable, $"`{ShortText.Of(part.Syntax)}` tells which function runs it, which would be the caller.");
            }

            if (part is IArgumentOperation { ArgumentKind: ArgumentKind.DefaultValue, Parameter: { } filledIn } && filledIn.GetAttributes().Any(attribute => attribute.AttributeClass?.ContainingNamespace.ToDisplayString() == "System.Runtime.CompilerServices"))
            {
                return Refuse(RefusalCodes.MethodIdentityObservable, $"The compiler passes `{filledIn.Name}` the name, file or line of the function, which would be those of the caller.");
            }
        }

        foreach (var name in this._selection.Expression.DescendantNodesAndSelf().OfType<SimpleNameSyntax>())
        {
            var symbol = this._selection.Model.GetSymbolInfo(name, this._cancellationToken).Symbol;
            if (symbol is IParameterSymbol { RefKind: not RefKind.None } or IParameterSymbol { Type: { IsReferenceType: false, SpecialType: SpecialType.None, TypeKind: not TypeKind.Enum } })
            {
                return Refuse(RefusalCodes.SelectionIsVariable, $"`{name}` is a parameter that is passed by reference, or of a struct type, whose members could change the caller's variable instead of the copy.");
            }
        }

        return null;
    }

    RefusalReason? FindProblemWithPlace()
    {
        var (model, expression, location) = (this._selection.Model, this._selection.Expression, this._selection.Location);
        var placement = PlacementChecks.FindPlacement(model, expression, location);
        if (placement.Statement is not { } statement)
        {
            return placement.Problem;
        }

        if (statement.Parent != this._body || !this._body!.Statements.TakeWhile(before => before != statement).All(DoesNothing))
        {
            return Refuse(RefusalCodes.EvaluationOrder, "The function does something before it evaluates the expression, or does not always evaluate it, and a caller would evaluate it first and always.");
        }

        return PlacementChecks.FindCodeThatMaySkip(model, expression, location)
            ?? PlacementChecks.FindOrderProblem(model, this._effects, expression, expression, statement, location);
    }

    /// <summary>True for a statement that runs nothing: a local that gets a constant or nothing yet, or a local function.</summary>
    bool DoesNothing(StatementSyntax statement) => statement switch
    {
        EmptyStatementSyntax or LocalFunctionStatementSyntax => true,
        LocalDeclarationStatementSyntax { UsingKeyword.RawKind: 0 } declaration => declaration.Declaration.Variables.All(variable => variable.ArgumentList is null && (variable.Initializer is null || IsPlainConstant(variable.Initializer.Value))),
        _ => false,
    };

    /// <summary>A constant that no operator of the program converts.</summary>
    bool IsPlainConstant(ExpressionSyntax value)
        => this._selection.Model.GetConstantValue(value, this._cancellationToken).HasValue && !this._selection.Model.GetConversion(value, this._cancellationToken).IsUserDefined;
}
