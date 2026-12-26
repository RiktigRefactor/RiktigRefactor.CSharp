using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// A lambda whose parameter types are not written gets them from the delegate type of the overload that the compiler chose for it, and its body decides which overloads it fits.
/// The new method's parameter has the type the variable had in the chosen overload, and may accept the types it has in another one,
/// so after the change the lambda could fit an overload it did not, and the compiler could choose that one.
/// A call in place of the selection can also let the lambda around it fit delegates that return nothing, which it did not.
/// </summary>
public static class OverloadedLambdas
{
    public static RefusalReason? FindProblem(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        var first = plan.Selection.TopLevelNodes.First();
        var member = first.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault();
        var lambdasAround = first.AncestorsAndSelf().TakeWhile(ancestor => ancestor != member).OfType<AnonymousFunctionExpressionSyntax>().ToList();
        var crossing = plan.VariablesFromOutside.Concat(plan.VariablesReturned).ToList();
        foreach (var lambda in lambdasAround.Where(HasParametersWithoutTypes))
        {
            var typedByTheLambda = crossing.FirstOrDefault(variable => variable.DeclaringSyntaxReferences.Any(reference => reference.SyntaxTree == lambda.SyntaxTree && lambda.Span.Contains(reference.Span)));
            if (typedByTheLambda is not null && FindOverloadedCall(model, lambda, member, cancellationToken) is { } call)
            {
                return new RefusalReason(
                    RefusalCodes.BindingWouldChange,
                    $"`{typedByTheLambda.Name}` gets its type from a lambda that is an argument or operand of `{Truncate(call)}`, which has other overloads; with the new method, the lambda could fit another one, and the compiler could choose it.",
                    Ranges.FromSpan(call.SyntaxTree, call.Span),
                    "Give the lambda's parameters their types, or select the whole lambda.");
            }
        }

        if (FindLambdaThatCouldReturnNothing(model, plan, first) is { } changed && FindOverloadedCall(model, changed, member, cancellationToken) is { } overloaded)
        {
            return new RefusalReason(
                RefusalCodes.BindingWouldChange,
                $"`{Truncate(changed)}` is an argument or operand of `{Truncate(overloaded)}`, which has other overloads; with a call in place of the selection, the lambda could also fit a delegate that returns nothing, and the compiler could choose another one.",
                Ranges.FromSpan(overloaded.SyntaxTree, overloaded.Span),
                null);
        }

        return null;
    }

    /// <summary>
    /// The lambda around the selection when, with a call in its place, the lambda could fit a delegate that returns nothing although it did not:
    /// an expression body that is not a statement expression, such as `s.Length`, becomes a call, which is one;
    /// and statements whose end can't be reached, such as a `throw`, become a call whose end can, so the end of the lambda's body may become reachable.
    /// Statements with a `return` of the lambda don't: the lambda still returns a value where it did, and one that returns none fitted no delegate that returns a value.
    /// </summary>
    static AnonymousFunctionExpressionSyntax? FindLambdaThatCouldReturnNothing(SemanticModel model, ExtractionPlan plan, SyntaxNode first)
    {
        if (first.Ancestors().FirstOrDefault(ExtractionPreconditions.IsFunction) is not AnonymousFunctionExpressionSyntax lambda)
        {
            return null;
        }

        var selection = plan.Selection;
        var becomesStatementExpression = selection.Expression is { } expression && lambda.ExpressionBody == expression && !IsStatementExpression(expression);
        var endBecomesReachable = !selection.IsExpression && plan.ReturnOfFunction is null && model.AnalyzeControlFlow(selection.Statements[0], selection.Statements[^1]) is { Succeeded: true, EndPointIsReachable: false };
        return becomesStatementExpression || endBecomesReachable ? lambda : null;
    }

    static bool IsStatementExpression(ExpressionSyntax expression)
        => expression is InvocationExpressionSyntax or ObjectCreationExpressionSyntax or AssignmentExpressionSyntax or AwaitExpressionSyntax
            || expression.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression or SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression;

    static bool HasParametersWithoutTypes(AnonymousFunctionExpressionSyntax function) => function switch
    {
        SimpleLambdaExpressionSyntax => true,
        ParenthesizedLambdaExpressionSyntax lambda => lambda.ParameterList.Parameters.Any(parameter => parameter.Type is null),
        _ => false,
    };

    /// <summary>
    /// The innermost call, object creation, indexer access, collection initializer or user-defined operator around the lambda that has more than one candidate that the lambda could fit.
    /// A lambda can only be an operand of a user-defined operator, which is chosen among the operators of both operands' types.
    /// Once the lambda is in a call, an object creation of a written type, an indexer access or a cast that has one candidate, which binds the same,
    /// what is around that binds the same too, since such an expression has one type wherever it is;
    /// unless it is in the body of another lambda, whose parameters can get other types from the candidates around it.
    /// </summary>
    static SyntaxNode? FindOverloadedCall(SemanticModel model, AnonymousFunctionExpressionSyntax lambda, SyntaxNode? member, CancellationToken cancellationToken)
    {
        SyntaxNode child = lambda;
        var bindsAloneHere = false;
        foreach (var ancestor in lambda.Ancestors().TakeWhile(ancestor => ancestor != member))
        {
            if (ancestor is AnonymousFunctionExpressionSyntax)
            {
                bindsAloneHere = false;
            }

            if (bindsAloneHere)
            {
                child = ancestor;
                continue;
            }

            var isOverloaded = ancestor switch
            {
                InvocationExpressionSyntax invocation when child == invocation.ArgumentList => IsOverloaded(InvocationCandidates(model, invocation, cancellationToken), invocation.ArgumentList.Arguments, lambda),
                BaseObjectCreationExpressionSyntax creation when child == creation.ArgumentList => IsOverloaded(ConstructorCandidates(model, creation, cancellationToken), creation.ArgumentList.Arguments, lambda),
                ElementAccessExpressionSyntax access when child == access.ArgumentList => IsOverloaded(IndexerCandidates(model, access, cancellationToken), access.ArgumentList.Arguments, lambda),
                InitializerExpressionSyntax initializer when initializer.IsKind(SyntaxKind.CollectionInitializerExpression) => IsOverloadedAdd(model, initializer, child, lambda, cancellationToken),
                ElementBindingExpressionSyntax or CollectionExpressionSyntax or BinaryExpressionSyntax => true,
                AssignmentExpressionSyntax assignment when child == assignment.Right && !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => IsUserDefinedOrUnknown(model.GetOperation(assignment, cancellationToken)),
                _ => false,
            };
            if (isOverloaded)
            {
                return ancestor;
            }

            bindsAloneHere = HasTypeWhereverItIs(ancestor, child);
            child = ancestor;
        }

        return null;
    }

    /// <summary>True when <paramref name="child"/> is in the arguments of a call, an object creation of a written type or an indexer access, or is the operand of a cast, whose type does not depend on where it is.</summary>
    static bool HasTypeWhereverItIs(SyntaxNode ancestor, SyntaxNode child) => ancestor switch
    {
        InvocationExpressionSyntax invocation => child == invocation.ArgumentList,
        ObjectCreationExpressionSyntax creation => child == creation.ArgumentList,
        ElementAccessExpressionSyntax access => child == access.ArgumentList,
        CastExpressionSyntax cast => child == cast.Expression,
        _ => false,
    };

    /// <summary>A compound assignment adds a lambda to an event or a delegate without choosing among overloads, but a user-defined operator is chosen among several.</summary>
    static bool IsUserDefinedOrUnknown(IOperation? assignment) => assignment switch
    {
        IEventAssignmentOperation => false,
        ICompoundAssignmentOperation { OperatorMethod: null } => false,
        _ => true,
    };

    /// <returns>Null when the candidates can't be known, such as for a call through `?.`.</returns>
    static List<ISymbol>? InvocationCandidates(SemanticModel model, InvocationExpressionSyntax invocation, CancellationToken cancellationToken)
    {
        if (model.GetSymbolInfo(invocation, cancellationToken).Symbol is not IMethodSymbol chosen)
        {
            return null;
        }

        if (chosen.MethodKind == MethodKind.DelegateInvoke)
        {
            return [chosen];
        }

        var looked = invocation.Expression switch
        {
            MemberAccessExpressionSyntax access => model.LookupSymbols(invocation.SpanStart, ReceiverType(model, access.Expression, cancellationToken), chosen.Name, includeReducedExtensionMethods: true),
            SimpleNameSyntax => model.LookupSymbols(invocation.SpanStart, null, chosen.Name),
            _ => default,
        };
        return looked.IsDefault ? null : [.. model.GetMemberGroup(invocation.Expression, cancellationToken), .. looked];
    }

    static INamespaceOrTypeSymbol? ReceiverType(SemanticModel model, ExpressionSyntax receiver, CancellationToken cancellationToken)
        => model.GetSymbolInfo(receiver, cancellationToken).Symbol as ITypeSymbol ?? model.GetTypeInfo(receiver, cancellationToken).Type;

    static List<ISymbol>? ConstructorCandidates(SemanticModel model, BaseObjectCreationExpressionSyntax creation, CancellationToken cancellationToken)
        => model.GetTypeInfo(creation, cancellationToken).Type is INamedTypeSymbol type ? [.. type.InstanceConstructors] : null;

    static List<ISymbol>? IndexerCandidates(SemanticModel model, ElementAccessExpressionSyntax access, CancellationToken cancellationToken)
        => model.GetTypeInfo(access.Expression, cancellationToken).Type is IArrayTypeSymbol or IPointerTypeSymbol
            ? []
            : [.. model.GetIndexerGroup(access.Expression, cancellationToken)];

    static bool IsOverloadedAdd(SemanticModel model, InitializerExpressionSyntax initializer, SyntaxNode element, AnonymousFunctionExpressionSyntax lambda, CancellationToken cancellationToken)
    {
        var collectionType = initializer.Parent switch
        {
            BaseObjectCreationExpressionSyntax creation => model.GetTypeInfo(creation, cancellationToken).Type,
            AssignmentExpressionSyntax assignment => model.GetTypeInfo(assignment.Left, cancellationToken).Type,
            _ => null,
        };
        if (collectionType is null)
        {
            return true;
        }

        var candidates = model.LookupSymbols(initializer.SpanStart, collectionType, "Add", includeReducedExtensionMethods: true).ToList();
        var arguments = element is InitializerExpressionSyntax complexElement ? complexElement.Expressions.ToList() : [(ExpressionSyntax)element];
        return CountFitting(model, initializer, candidates, arguments, hasNames: false, lambda) != 1;
    }

    static bool IsOverloaded(List<ISymbol>? candidates, SeparatedSyntaxList<ArgumentSyntax> arguments, AnonymousFunctionExpressionSyntax lambda)
        => candidates is null
            || CountFitting(null, lambda, candidates, [.. arguments.Select(argument => argument.Expression)], arguments.Any(argument => argument.NameColon is not null), lambda) != 1;

    /// <summary>
    /// Counts the candidates that take as many arguments as there are, and, when the lambda is itself an argument in its position, a delegate with as many parameters as it has there.
    /// Anything else they would need to fit is not checked, so the count may be too high, never too low.
    /// </summary>
    static int CountFitting(SemanticModel? model, SyntaxNode at, List<ISymbol> candidates, List<ExpressionSyntax> arguments, bool hasNames, AnonymousFunctionExpressionSyntax lambda)
    {
        var lambdaPosition = hasNames ? -1 : arguments.FindIndex(argument => WithoutParentheses(argument) == lambda);
        var lambdaParameterCount = lambda switch
        {
            SimpleLambdaExpressionSyntax => 1,
            ParenthesizedLambdaExpressionSyntax parenthesized => parenthesized.ParameterList.Parameters.Count,
            _ => -1,
        };
        return candidates
            .Where(candidate => model is null || model.IsAccessible(at.SpanStart, candidate))
            .Select(candidate => (Key: Definition(candidate), Parameters: ParametersOf(candidate)))
            .Where(candidate => candidate.Parameters is not null)
            .DistinctBy(candidate => candidate.Key, SymbolEqualityComparer.Default)
            .Count(candidate => TakesArguments(candidate.Parameters!.Value, arguments.Count) && (lambdaPosition < 0 || TakesLambda(candidate.Parameters!.Value, lambdaPosition, lambdaParameterCount)));
    }

    static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;

    static ISymbol Definition(ISymbol candidate) => candidate is IMethodSymbol method ? (method.ReducedFrom ?? method).OriginalDefinition : candidate.OriginalDefinition;

    static System.Collections.Immutable.ImmutableArray<IParameterSymbol>? ParametersOf(ISymbol candidate) => candidate switch
    {
        IMethodSymbol method => method.Parameters,
        IPropertySymbol property => property.Parameters,
        _ => null,
    };

    static bool TakesArguments(System.Collections.Immutable.ImmutableArray<IParameterSymbol> parameters, int count)
    {
        var required = parameters.Count(parameter => !parameter.IsOptional && !parameter.IsParams);
        var takesAny = parameters.Length > 0 && parameters[^1].IsParams;
        return count >= required && (count <= parameters.Length || takesAny);
    }

    static bool TakesLambda(System.Collections.Immutable.ImmutableArray<IParameterSymbol> parameters, int position, int lambdaParameterCount)
    {
        if (position >= parameters.Length || parameters[position].IsParams)
        {
            return true;
        }

        var type = parameters[position].Type;
        if (type is INamedTypeSymbol { Name: "Expression", TypeArguments: [var expressed] } expression && expression.ContainingNamespace?.ToDisplayString() == "System.Linq.Expressions")
        {
            type = expressed;
        }

        return type is not INamedTypeSymbol { DelegateInvokeMethod: { } invoke } || invoke.Parameters.Length == lambdaParameterCount;
    }

    static string Truncate(SyntaxNode node)
    {
        var text = node.ToString();
        return text.Length <= 60 ? text : text[..57] + "...";
    }
}
