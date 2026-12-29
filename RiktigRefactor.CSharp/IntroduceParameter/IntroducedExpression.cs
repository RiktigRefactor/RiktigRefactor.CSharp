using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;

namespace RiktigRefactor.CSharp.IntroduceParameter;

/// <summary>The expression that becomes a parameter, and the function that gets it.</summary>
/// <param name="Ordinal">The place of the new parameter among all, where the receiver of an extension method is the first.</param>
/// <param name="Type">The type of the new parameter.</param>
/// <param name="IsConstant">True if it can be evaluated anywhere. Otherwise the function evaluates it once in each call, before everything else that it does.</param>
/// <param name="RunsCode">True if evaluating it can run code, write something or fail, so that what else a call does before the function starts matters.</param>
/// <param name="ReplacedLocal">The local that the parameter takes the place of, when the expression is the value of the first declaration in the body, and it has the new name.</param>
public record IntroducedExpression(
    SemanticModel Model,
    ExpressionSyntax Selected,
    IMethodSymbol Function,
    ParameterListSyntax ParameterList,
    int Ordinal,
    ITypeSymbol Type,
    bool IsConstant,
    bool RunsCode,
    LocalDeclarationStatementSyntax? ReplacedDeclaration,
    ILocalSymbol? ReplacedLocal)
{
    /// <summary>
    /// What an expression that is not a constant can be made of. Each means the same in a caller, once its names, types and conversions do, which the verifiers check.
    /// Left out are assignments, `await`, lambdas, queries, patterns, `dynamic` and pointers, interpolated strings, initializers, and whatever a later version of C# adds.
    /// </summary>
    static readonly HashSet<OperationKind> MovableKinds =
    [
        OperationKind.Literal, OperationKind.DefaultValue, OperationKind.TypeOf, OperationKind.NameOf,
        OperationKind.ParameterReference, OperationKind.FieldReference, OperationKind.PropertyReference, OperationKind.InstanceReference, OperationKind.ArrayElementReference,
        OperationKind.Invocation, OperationKind.Argument, OperationKind.ObjectCreation, OperationKind.Conversion,
        OperationKind.Unary, OperationKind.Binary, OperationKind.Conditional, OperationKind.Coalesce,
        OperationKind.ConditionalAccess, OperationKind.ConditionalAccessInstance, OperationKind.Tuple,
    ];

    /// <summary>Members that tell which function runs them, or from where.</summary>
    static readonly HashSet<string> NamesThatObserveTheFunction =
    [
        with(StringComparer.Ordinal),
        "GetCurrentMethod", "GetCallingAssembly", "GetExecutingAssembly", "GetEntryAssembly", "StackTrace", "StackFrame", "GetFrame", "GetFrames",
    ];

    public static async Task<(IntroducedExpression? Expression, RefusalReason? Problem)> FindAsync(Selection selection, string newName, bool useDefaultValue, CancellationToken cancellationToken)
    {
        var (solution, model, selected, location) = selection;
        RefusalReason Refuse(string code, string message, string? suggestion = null) => new(code, message, location, suggestion);

        var around = selected.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax);
        if (around is AnonymousFunctionExpressionSyntax)
        {
            return (null, Refuse(RefusalCodes.CapturedVariable, "The expression is in a lambda, which would capture the new parameter, so that each call of the function makes another delegate."));
        }

        var (parameterList, body, expressionBody) = around switch
        {
            MethodDeclarationSyntax method => (method.ParameterList, method.Body, method.ExpressionBody),
            LocalFunctionStatementSyntax local => (local.ParameterList, local.Body, local.ExpressionBody),
            _ => (null, null, null),
        };
        if (parameterList is null || (body?.Span ?? expressionBody?.Span)?.Contains(selected.Span) != true || model.GetDeclaredSymbol(around!, cancellationToken) is not IMethodSymbol function)
        {
            return (null, Refuse(RefusalCodes.UnsupportedFunction, "The expression is not in the body of a method or a local function."));
        }

        if (await new FunctionPreconditions(solution, function, cancellationToken).FindProblemAsync().ConfigureAwait(false) is { } functionProblem)
        {
            return (null, functionProblem);
        }

        if (await FindProblemWithConfigurationAsync(selection, cancellationToken).ConfigureAwait(false) is { } configurationProblem)
        {
            return (null, configurationProblem);
        }

        var isConstant = model.GetConstantValue(selected, cancellationToken).HasValue;
        if (FindProblemWithValue(selection, function, isConstant, cancellationToken) is { } valueProblem)
        {
            return (null, valueProblem);
        }

        var declaration = FirstDeclaration(body, selected, newName);
        var replaced = declaration is null ? null : model.GetDeclaredSymbol(declaration.Declaration.Variables[0], cancellationToken) as ILocalSymbol;
        var type = replaced?.Type ?? TypeOf(model, selected, isConstant, cancellationToken);
        if (type is null || type.IsAnonymousType || type.TypeKind is TypeKind.Error or TypeKind.Dynamic)
        {
            return (null, Refuse(RefusalCodes.TargetTypedExpression, "The expression has no type that a parameter could have."));
        }

        if (useDefaultValue && FindProblemWithDefaultValue(selection, parameterList) is { } defaultProblem)
        {
            return (null, defaultProblem);
        }

        var runsCode = false;
        if (!isConstant)
        {
            var moved = new MovedExpression(selection, function, body, cancellationToken);
            if (moved.FindProblem() is { } movedProblem)
            {
                return (null, movedProblem);
            }

            runsCode = moved.RunsCode;
        }

        // An optional or `params` parameter has to come after the ones that every call passes.
        var ordinal = useDefaultValue ? parameterList.Parameters.Count : parameterList.Parameters.TakeWhile(parameter => parameter.Default is null && !parameter.Modifiers.Any(SyntaxKind.ParamsKeyword)).Count();
        return (new IntroducedExpression(model, selected, function, parameterList, ordinal, type, isConstant, runsCode, declaration, replaced), null);
    }

    public static bool IsLiteral(ExpressionSyntax expression)
        => expression is LiteralExpressionSyntax { RawKind: not (int)SyntaxKind.DefaultLiteralExpression }
            or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } };

    /// <summary>What an operation that is not a constant must be for a caller to evaluate it instead.</summary>
    public static bool IsMovable(IOperation operation)
        => MovableKinds.Contains(operation.Kind)
            && operation.Type is not (IDynamicTypeSymbol or IPointerTypeSymbol or IFunctionPointerTypeSymbol)
            && operation is not (IObjectCreationOperation { Initializer: not null } or IInvocationOperation { TargetMethod.ReturnsByRef: true });

    public static bool ObservesTheFunction(IOperation operation) => operation switch
    {
        IInvocationOperation invocation => NamesThatObserveTheFunction.Contains(invocation.TargetMethod.Name),
        IPropertyReferenceOperation property => NamesThatObserveTheFunction.Contains(property.Property.Name),
        IObjectCreationOperation creation => NamesThatObserveTheFunction.Contains(creation.Type?.Name ?? string.Empty),
        _ => false,
    };

    static RefusalReason? FindProblemWithValue(Selection selection, IMethodSymbol function, bool isConstant, CancellationToken cancellationToken)
        => FindProblemWithNames(selection, function, cancellationToken)
            ?? (isConstant ? FindProblemWithPlace(selection) : ExtractVariableRefactoring.FindProblemWithValue(selection.Model, selection.Expression, selection.Location))
            ?? ExtractVariableRefactoring.FindProblemWithUse(selection.Model, selection.Expression, selection.Location);

    /// <summary>A literal that is not converted has the same type everywhere.</summary>
    static async Task<RefusalReason?> FindProblemWithConfigurationAsync(Selection selection, CancellationToken cancellationToken)
    {
        var info = selection.Model.GetTypeInfo(selection.Expression, cancellationToken);
        var isSameEverywhere = IsLiteral(selection.Expression) && info.Type is not null && SymbolEqualityComparer.Default.Equals(info.Type, info.ConvertedType);
        var project = selection.Solution.GetDocument(selection.Expression.SyntaxTree)!.Project;
        return ConfigurationDependentCode.FindInMember(selection.Expression, selection.Solution)
            ?? (isSameEverywhere ? null : await ConfigurationDependentCode.FindRefusalAsync(project, "the expression might have another type there", cancellationToken).ConfigureAwait(false));
    }

    static RefusalReason? FindProblemWithDefaultValue(Selection selection, ParameterListSyntax parameters)
        => !IsLiteral(selection.Expression)
            ? new RefusalReason(RefusalCodes.ArgumentNotLiteral, "Only a literal number, string, character, boolean or `null` can become the default value of the parameter.", selection.Location, null)
            : parameters.Parameters.LastOrDefault()?.Modifiers.Any(SyntaxKind.ParamsKeyword) == true
            ? new RefusalReason(RefusalCodes.UnsupportedFunction, "The function has a `params` parameter, which would take the arguments after a new optional one.", selection.Location, null)
            : null;

    static RefusalReason? FindProblemWithNames(Selection selection, IMethodSymbol function, CancellationToken cancellationToken)
        => selection.Expression.DescendantNodesAndSelf().OfType<SimpleNameSyntax>()
            .Where(name => selection.Model.GetSymbolInfo(name, cancellationToken).Symbol is ILocalSymbol or IRangeVariableSymbol or IMethodSymbol { MethodKind: MethodKind.LocalFunction } or ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method } or IParameterSymbol
                && !IsParameterOf(function, selection.Model.GetSymbolInfo(name, cancellationToken).Symbol))
            .Select(name => new RefusalReason(RefusalCodes.UsesLocalDeclaration, $"`{name}` belongs to the function, or to one around it, and the callers do not have it.", selection.Location, "Select an expression that includes how the variable gets its value, or inline the variable first."))
            .FirstOrDefault();

    static bool IsParameterOf(IMethodSymbol function, ISymbol? symbol)
        => symbol is IParameterSymbol && SymbolEqualityComparer.Default.Equals(symbol.ContainingSymbol, function);

    /// <summary>`int tax = 5;` as the first statement of the body, with the value selected and the new name, as Replace Parameter with Value leaves it.</summary>
    static LocalDeclarationStatementSyntax? FirstDeclaration(BlockSyntax? body, ExpressionSyntax selected, string newName)
        => body?.Statements.FirstOrDefault() is LocalDeclarationStatementSyntax { UsingKeyword.RawKind: 0, AwaitKeyword.RawKind: 0, Modifiers.Count: 0, Declaration: { Type: not (RefTypeSyntax or ScopedTypeSyntax), Variables: [{ Initializer.Value: { } value } variable] } } declaration
            && value == selected
            && variable.Identifier.ValueText == newName
            ? declaration
            : null;

    /// <summary>A constant that has to stay one, or that has another meaning as text.</summary>
    static RefusalReason? FindProblemWithPlace(Selection selection)
    {
        var selected = selection.Expression;
        if (selected is DefaultExpressionSyntax || selected.IsKind(SyntaxKind.DefaultLiteralExpression))
        {
            return new RefusalReason(RefusalCodes.TargetTypedExpression, "The meaning of `default` depends on the type it is converted to.", selection.Location, null);
        }

        var parent = selected.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).FirstOrDefault(ancestor => ancestor is PatternSyntax or AttributeSyntax or InterpolationFormatClauseSyntax or InterpolationAlignmentClauseSyntax or CaseSwitchLabelSyntax);
        return parent is null && selected.Parent is not (GotoStatementSyntax or CaseSwitchLabelSyntax or NameColonSyntax)
            ? null
            : new RefusalReason(RefusalCodes.InvalidSelection, "The expression has to be a constant in this place, so a parameter can't take its place.", selection.Location, null);
    }

    /// <summary>
    /// A number gets the type that it is converted to, so that the conversion stays one of a constant, and `null` gets the type that it stands for.
    /// Everything else has a type of its own, and is converted where it is used, as before.
    /// </summary>
    static ITypeSymbol? TypeOf(SemanticModel model, ExpressionSyntax selected, bool isConstant, CancellationToken cancellationToken)
    {
        var info = model.GetTypeInfo(selected, cancellationToken);
        if (!isConstant)
        {
            return Annotated(model, selected, info.Type, info.Nullability.FlowState == NullableFlowState.MaybeNull);
        }

        var conversion = model.GetConversion(selected, cancellationToken);
        return info.Type is null ? Annotated(model, selected, info.ConvertedType, true)
            : conversion.IsNumeric || conversion.IsConstantExpression || conversion.IsEnumeration ? info.ConvertedType
            : info.Type;
    }

    static ITypeSymbol? Annotated(SemanticModel model, ExpressionSyntax selected, ITypeSymbol? type, bool mayBeNull)
        => type is { IsReferenceType: true } && model.GetNullableContext(selected.SpanStart).AnnotationsEnabled()
            ? type.WithNullableAnnotation(mayBeNull ? NullableAnnotation.Annotated : NullableAnnotation.NotAnnotated)
            : type;
}
