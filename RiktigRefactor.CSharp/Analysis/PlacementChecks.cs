using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Decides whether an expression can be evaluated at a different place in its statement, or just before it, without changing what runs.
/// It must be evaluated exactly once each time its statement runs, and everything the statement evaluates before it must be stable.
/// </summary>
public static class PlacementChecks
{
    /// <summary>Checks the placement of <paramref name="position"/> in its statement, for an expression <paramref name="evaluated"/> that is evaluated there instead of where it was.</summary>
    public static RefusalReason? Find(SemanticModel model, StableExpressions stable, ExpressionSyntax position, SyntaxNode evaluated, FileRange location)
    {
        var placement = FindPlacement(model, position, location);
        return placement.Problem ?? FindCodeThatMaySkip(model, position, location) ?? FindOrderProblem(model, stable, position, evaluated, placement.Statement!, location);
    }

    /// <summary>Walks up to the statement, refusing where the expression might be evaluated zero or several times, or where the statement can't take a statement before it.</summary>
    public static Placement FindPlacement(SemanticModel model, ExpressionSyntax expression, FileRange location)
    {
        RefusalReason Refuse(string code, string message) => new(code, message, location, null);
        SyntaxNode child = expression;
        for (var parent = expression.Parent; parent is not null; child = parent, parent = parent.Parent)
        {
            if (parent is StatementSyntax statement)
            {
                return CheckStatement(model, statement, child, expression, location);
            }

            var problem = parent switch
            {
                ParenthesizedExpressionSyntax or ArgumentSyntax or ArgumentListSyntax or EqualsValueClauseSyntax or CastExpressionSyntax or AwaitExpressionSyntax or InterpolationSyntax or InterpolatedStringExpressionSyntax or TupleExpressionSyntax or BracketedArgumentListSyntax or ElementAccessExpressionSyntax or InvocationExpressionSyntax or MemberAccessExpressionSyntax or IsPatternExpressionSyntax or ArrayCreationExpressionSyntax or ArrayTypeSyntax or ArrayRankSpecifierSyntax or VariableDeclaratorSyntax or VariableDeclarationSyntax => null,
                PrefixUnaryExpressionSyntax unary when !unary.IsKind(SyntaxKind.PreIncrementExpression) && !unary.IsKind(SyntaxKind.PreDecrementExpression) && !unary.IsKind(SyntaxKind.AddressOfExpression) && !unary.IsKind(SyntaxKind.IndexExpression) => null,
                BinaryExpressionSyntax binary when IsShortCircuit(binary) && binary.Right == child => Refuse(RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is after the first operand of a short-circuit operator."),
                BinaryExpressionSyntax binary when !binary.IsKind(SyntaxKind.AsExpression) && !binary.IsKind(SyntaxKind.IsExpression) => null,
                ConditionalExpressionSyntax conditional when conditional.Condition != child => Refuse(RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is in a branch of a conditional expression."),
                ConditionalExpressionSyntax => null,
                AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceAssignmentExpression } assignment when assignment.Right == child => Refuse(RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is assigned only if the variable is null."),
                AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) || assignment.Right == child => null,
                ConditionalAccessExpressionSyntax conditionalAccess when conditionalAccess.Expression != child => Refuse(RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is after a null-conditional operator."),
                ConditionalAccessExpressionSyntax => null,
                AnonymousFunctionExpressionSyntax => Refuse(RefusalCodes.ExpressionTreeOrQuery, "The expression is inside a lambda, which may run zero or several times."),
                QueryExpressionSyntax or QueryBodySyntax or QueryClauseSyntax or SelectOrGroupClauseSyntax => Refuse(RefusalCodes.ExpressionTreeOrQuery, "The expression is inside a query expression."),
                CheckedExpressionSyntax => Refuse(RefusalCodes.WouldIntroduceErrors, "The expression is in a `checked` or `unchecked` expression, which a local would leave."),
                InitializerExpressionSyntax or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax => Refuse(RefusalCodes.EvaluationOrder, "The expression is in an initializer, which runs after the constructor call."),
                _ => Refuse(RefusalCodes.InvalidSelection, $"The expression is inside a {parent.Kind()}, which this refactoring does not support."),
            };
            if (problem is not null)
            {
                return new Placement(null, problem);
            }
        }

        return new Placement(null, Refuse(RefusalCodes.InvalidSelection, "The expression is not in a statement."));
    }

    static bool IsShortCircuit(BinaryExpressionSyntax binary)
        => binary.IsKind(SyntaxKind.LogicalAndExpression) || binary.IsKind(SyntaxKind.LogicalOrExpression) || binary.IsKind(SyntaxKind.CoalesceExpression);

    /// <summary>
    /// The sequence of a `foreach`, the value of a `switch`, and the object of a `lock` or `using` are evaluated once, before anything else in the statement.
    /// A struct that is one of them is left out, because the statement can use the variable itself, and not only its value, as a `foreach` does when it calls `GetEnumerator`.
    /// </summary>
    static bool IsObjectThatStatementStartsWith(SemanticModel model, StatementSyntax statement, SyntaxNode child, ExpressionSyntax expression)
    {
        var start = statement switch
        {
            CommonForEachStatementSyntax { AwaitKeyword.RawKind: 0 } loop => loop.Expression,
            SwitchStatementSyntax switchStatement => switchStatement.Expression,
            LockStatementSyntax lockStatement => lockStatement.Expression,
            UsingStatementSyntax { AwaitKeyword.RawKind: 0 } usingStatement => usingStatement.Expression,
            _ => null,
        };
        return start == child && (start != expression || IsOnlyUsedAsValue(statement, model.GetTypeInfo(expression)));
    }

    static bool IsOnlyUsedAsValue(StatementSyntax statement, TypeInfo type)
        => type is { Type.IsReferenceType: true, ConvertedType.IsReferenceType: true }
            || (statement is SwitchStatementSyntax && type.Type is { TypeKind: TypeKind.Enum } or { SpecialType: >= SpecialType.System_Boolean and <= SpecialType.System_Double });

    static Placement CheckStatement(SemanticModel model, StatementSyntax statement, SyntaxNode child, ExpressionSyntax expression, FileRange location)
    {
        RefusalReason Refuse(string message) => new(RefusalCodes.InvalidSelection, message, location, null);
        if (statement.Parent is not BlockSyntax)
        {
            return new Placement(null, Refuse("The statement is not directly in a block, so no statement can go before it."));
        }

        var problem = statement switch
        {
            ExpressionStatementSyntax or ReturnStatementSyntax or ThrowStatementSyntax or YieldStatementSyntax => null,
            LocalDeclarationStatementSyntax { UsingKeyword.RawKind: not (int)SyntaxKind.None } => Refuse("A `using` declaration would change when its value is disposed."),
            LocalDeclarationStatementSyntax declaration when declaration.Modifiers.Count > 0 || declaration.Declaration.Type is RefTypeSyntax => Refuse("A `const`, `ref` or `static` declaration is not supported."),
            LocalDeclarationStatementSyntax declaration when declaration.Declaration.Variables[0] != expression.AncestorsAndSelf().OfType<VariableDeclaratorSyntax>().FirstOrDefault() => Refuse("An earlier declarator in the statement would be evaluated after the new variable."),
            LocalDeclarationStatementSyntax => null,
            IfStatementSyntax { Parent: BlockSyntax } ifStatement when ifStatement.Condition == child => null,
            _ when IsObjectThatStatementStartsWith(model, statement, child, expression) => null,
            _ => Refuse($"The expression is in a {statement.Kind()}, which this refactoring does not support."),
        };
        return problem is null ? new Placement(statement, null) : new Placement(null, problem);
    }

    /// <summary>Refuses where the compiler may leave out the evaluation of the expression, or runs code of the program before it, although nothing written there says so.</summary>
    public static RefusalReason? FindCodeThatMaySkip(SemanticModel model, ExpressionSyntax position, FileRange location)
        => FindConditionalCall(model, position, location)
            ?? FindInterpolatedStringHandler(model, position, location)
            ?? FindNameOf(model, position, location);

    /// <summary>
    /// A call of a <c>[Conditional]</c> method, and its arguments with it, is left out where its symbol is not defined, which can differ between configurations.
    /// An expression evaluated in its arguments instead of elsewhere, or elsewhere instead of in them, would run where it did not, or not run where it did.
    /// </summary>
    static RefusalReason? FindConditionalCall(SemanticModel model, ExpressionSyntax position, FileRange location)
    {
        var call = position.Ancestors()
            .TakeWhile(ancestor => ancestor is not StatementSyntax)
            .OfType<InvocationExpressionSyntax>()
            .FirstOrDefault(invocation => invocation.ArgumentList.Span.Contains(position.Span) && model.GetSymbolInfo(invocation).Symbol is IMethodSymbol method && ConditionalMethods.IsConditional(method));
        return call is null
            ? null
            : new RefusalReason(
                RefusalCodes.ConditionalCall,
                $"The expression is an argument of `{call.Expression}`, a `[Conditional]` method, which a configuration without its symbol leaves out with its arguments, so the expression would run where it did not, or not run where it did.",
                location,
                null);
    }

    /// <summary>
    /// An interpolated string that becomes a handler, such as that of `Debug.Assert`, calls the handler's constructor and `Append` methods between the holes,
    /// and does not evaluate the holes that come after a call that says so.
    /// </summary>
    static RefusalReason? FindInterpolatedStringHandler(SemanticModel model, ExpressionSyntax position, FileRange location)
    {
        for (var operation = model.GetOperation(position); operation is not null; operation = operation.Parent)
        {
            if (operation is IInterpolatedStringHandlerCreationOperation handler)
            {
                return new RefusalReason(
                    RefusalCodes.EvaluationOrder,
                    $"The expression is in an interpolated string that becomes a `{handler.Type?.Name}`, which runs code before the expression, and can leave it out.",
                    location,
                    null);
            }
        }

        return null;
    }

    static RefusalReason? FindNameOf(SemanticModel model, ExpressionSyntax position, FileRange location)
        => position.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).OfType<InvocationExpressionSyntax>().Any(invocation => model.GetOperation(invocation) is INameOfOperation)
            ? new RefusalReason(RefusalCodes.EvaluationOrder, "The expression is in `nameof`, which does not evaluate it.", location, null)
            : null;

    /// <summary>Everything the statement evaluates before the expression must be stable, so that evaluating the expression first changes nothing.</summary>
    public static RefusalReason? FindOrderProblem(SemanticModel model, StableExpressions stable, ExpressionSyntax expression, SyntaxNode evaluated, StatementSyntax statement, FileRange location)
    {
        RefusalReason Unstable(SyntaxNode node) => new(RefusalCodes.EvaluationOrder, $"`{node}` is evaluated before the expression, and might be affected by it.", location, null);
        SyntaxNode child = expression;
        for (var parent = expression.Parent; parent is not null && child != statement; child = parent, parent = parent.Parent)
        {
            if (FindFormattedBefore(model, stable, parent, child, evaluated) is { } formatted)
            {
                return new RefusalReason(RefusalCodes.EvaluationOrder, $"`{formatted}` is made into text before the expression is evaluated, which can run code, or depend on what the expression does.", location, null);
            }

            foreach (var before in EvaluatedBefore(model, parent, child))
            {
                if (!stable.IsStable(before, evaluated) || CanFailAsMethodGroup(model, before))
                {
                    return Unstable(before);
                }

                if (RunsCodeWhenConverted(model, parent, before))
                {
                    return new RefusalReason(RefusalCodes.EvaluationOrder, $"`{before}` is converted before the expression is evaluated, and a user-defined conversion runs code of the program.", location, null);
                }
            }
        }

        return null;
    }

    /// <summary>Making a delegate from `value.Method` fails when the value is null, which `this` is not.</summary>
    static bool CanFailAsMethodGroup(SemanticModel model, ExpressionSyntax before)
        => before is MemberAccessExpressionSyntax { Expression: not (ThisExpressionSyntax or BaseExpressionSyntax) } && model.GetSymbolInfo(before).Symbol is IMethodSymbol { IsStatic: false } or IMethodSymbol { ReducedFrom: not null };

    /// <summary>
    /// A stable value can still run code of the program where it is used, which happens before the next operand is evaluated: in a user-defined conversion, also of the left side of a compound assignment.
    /// The elements of a tuple literal are converted one by one, and Roslyn tells only that the tuple is.
    /// </summary>
    static bool RunsCodeWhenConverted(SemanticModel model, SyntaxNode parent, ExpressionSyntax before)
    {
        if (parent is AssignmentExpressionSyntax && model.GetOperation(parent) is ICompoundAssignmentOperation { InConversion.IsUserDefined: true })
        {
            return true;
        }

        if (parent is TupleExpressionSyntax tuple && model.GetTypeInfo(tuple) is var type && !SymbolEqualityComparer.Default.Equals(type.Type, type.ConvertedType))
        {
            return true;
        }

        for (var operation = WrittenOperations.Of(model, before, CancellationToken.None)?.Parent; operation is IConversionOperation conversion; operation = operation.Parent)
        {
            if (conversion.OperatorMethod is not null)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// An interpolated string can format each hole before it evaluates the next, so a hole whose text is not fixed by its value could see what the expression does:
    /// an object can change, and the text of a number depends on the current culture.
    /// </summary>
    static ExpressionSyntax? FindFormattedBefore(SemanticModel model, StableExpressions stable, SyntaxNode parent, SyntaxNode child, SyntaxNode evaluated)
        => parent is not InterpolatedStringExpressionSyntax interpolated || (evaluated is ExpressionSyntax expression && stable.IsStable(expression, evaluated))
            ? null
            : interpolated.Contents.OfType<InterpolationSyntax>().TakeWhile(interpolation => interpolation != child)
                .Select(interpolation => interpolation.Expression)
                .FirstOrDefault(earlier => model.GetTypeInfo(earlier).Type?.SpecialType is not (SpecialType.System_String or SpecialType.System_Char or SpecialType.System_Boolean));

    /// <summary>A method call evaluates its receiver first; a call of a delegate reads the delegate before the arguments.</summary>
    static ExpressionSyntax CalleeEvaluatedBeforeArguments(SemanticModel model, InvocationExpressionSyntax invocation)
    {
        var isMethod = model.GetSymbolInfo(invocation.Expression).Symbol is IMethodSymbol;
        return invocation.Expression is MemberAccessExpressionSyntax access && isMethod ? access.Expression : invocation.Expression;
    }

    static IEnumerable<ExpressionSyntax> EvaluatedBefore(SemanticModel model, SyntaxNode parent, SyntaxNode child)
    {
        switch (parent)
        {
            case ArgumentListSyntax list:
                foreach (var earlier in list.Arguments.TakeWhile(argument => argument != child))
                {
                    yield return earlier.Expression;
                }

                if (list.Parent is InvocationExpressionSyntax invocation)
                {
                    yield return CalleeEvaluatedBeforeArguments(model, invocation);
                }

                break;
            case BracketedArgumentListSyntax bracketed:
                foreach (var earlier in bracketed.Arguments.TakeWhile(argument => argument != child))
                {
                    yield return earlier.Expression;
                }

                if (bracketed.Parent is ElementAccessExpressionSyntax access)
                {
                    yield return access.Expression;
                }

                break;
            case BinaryExpressionSyntax binary when binary.Right == child:
                yield return binary.Left;
                break;
            case AssignmentExpressionSyntax assignment when assignment.Right == child:
                if (!assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) || assignment.Left is not IdentifierNameSyntax)
                {
                    yield return assignment.Left;
                }

                break;
            case InterpolatedStringExpressionSyntax interpolated:
                foreach (var earlier in interpolated.Contents.OfType<InterpolationSyntax>().TakeWhile(interpolation => interpolation != child))
                {
                    yield return earlier.Expression;
                }

                break;
            case TupleExpressionSyntax tuple:
                foreach (var earlier in tuple.Arguments.TakeWhile(argument => argument != child))
                {
                    yield return earlier.Expression;
                }

                break;
            case MemberAccessExpressionSyntax:
                yield break;
        }
    }

    public record Placement(StatementSyntax? Statement, RefusalReason? Problem);
}
