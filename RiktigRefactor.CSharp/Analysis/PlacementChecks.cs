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
    public static RefusalReason? Find(SemanticModel model, OperationEffects effects, ExpressionSyntax position, ExpressionSyntax evaluated, FileRange location)
    {
        var placement = FindPlacement(model, position, location);
        return placement.Problem ?? FindCodeThatMaySkip(model, position, location) ?? FindOrderProblem(model, effects, position, evaluated, placement.Statement!, location);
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

            if (parent is AnonymousFunctionExpressionSyntax && ExpressionTrees.IsInsideExpressionTreeOrQuery(model, expression, default))
            {
                return new Placement(null, Refuse(RefusalCodes.ExpressionTreeOrQuery, "The expression is inside an expression tree or a query expression."));
            }

            if (FindPlaceNotEvaluatedOnce(parent, child) is { } problem)
            {
                return new Placement(null, new RefusalReason(problem.Code, problem.Message, location, null));
            }
        }

        return new Placement(null, Refuse(RefusalCodes.InvalidSelection, "The expression is not in a statement."));
    }

    /// <summary>Finds why an operand is not evaluated exactly once whenever <paramref name="parent"/> is, or why a variable can't take its place.</summary>
    static (string Code, string Message)? FindPlaceNotEvaluatedOnce(SyntaxNode parent, SyntaxNode child) => parent switch
    {
        ArgumentSyntax or ArgumentListSyntax or BracketedArgumentListSyntax or EqualsValueClauseSyntax or InterpolationSyntax or ArrayTypeSyntax or ArrayRankSpecifierSyntax or VariableDeclaratorSyntax or VariableDeclarationSyntax => null,
        BinaryExpressionSyntax binary when IsShortCircuit(binary) && binary.Right == child => (RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is after the first operand of a short-circuit operator."),
        ConditionalExpressionSyntax conditional when conditional.Condition != child => (RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is in a branch of a conditional expression."),
        AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceAssignmentExpression } assignment when assignment.Right == child => (RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is assigned only if the variable is null."),
        AssignmentExpressionSyntax assignment when assignment.Left == child && !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => NotSupported(parent),
        ConditionalAccessExpressionSyntax conditionalAccess when conditionalAccess.Expression != child => (RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is after a null-conditional operator."),
        SwitchExpressionSyntax choice when choice.GoverningExpression != child => (RefusalCodes.EvaluationOrder, "The expression is not always evaluated: it is in an arm of a `switch` expression."),
        AnonymousFunctionExpressionSyntax => (RefusalCodes.EvaluationOrder, "The expression is inside a lambda, which may run later, and zero or several times."),
        QueryExpressionSyntax or QueryBodySyntax or QueryClauseSyntax or SelectOrGroupClauseSyntax => (RefusalCodes.ExpressionTreeOrQuery, "The expression is inside a query expression."),
        CheckedExpressionSyntax => (RefusalCodes.WouldIntroduceErrors, "The expression is in a `checked` or `unchecked` expression, which a local would leave."),
        InitializerExpressionSyntax initializer when !initializer.IsKind(SyntaxKind.ArrayInitializerExpression) => (RefusalCodes.EvaluationOrder, "The expression is in an initializer, which runs after the constructor call."),
        BaseObjectCreationExpressionSyntax creation when creation.ArgumentList != child => (RefusalCodes.EvaluationOrder, "The expression is in an initializer, which runs after the constructor call."),
        ExpressionSyntax expression when ReviewedExpressions.EvaluatingOperandsOnce.ContainsKey(expression.Kind()) => null,
        _ => NotSupported(parent),
    };

    static (string Code, string Message) NotSupported(SyntaxNode parent)
        => (RefusalCodes.InvalidSelection, parent is ArrowExpressionClauseSyntax
            ? "The expression is in a member whose body is an expression (`=>`), so no statement can go before it."
            : $"The expression is in `{ShortText.Of(parent)}`, where this refactoring does not support it.");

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
            _ => Refuse($"The expression is in a `{statement.GetFirstToken().Text}` statement, in a place that this refactoring does not support."),
        };
        return problem is null ? new Placement(statement, null) : new Placement(null, problem);
    }

    /// <summary>Refuses where the compiler may leave out the evaluation of the expression, although nothing written there says so.</summary>
    public static RefusalReason? FindCodeThatMaySkip(SemanticModel model, ExpressionSyntax position, FileRange location)
        => FindConditionalCall(model, position, location) ?? FindNameOf(model, position, location);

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

    static RefusalReason? FindNameOf(SemanticModel model, ExpressionSyntax position, FileRange location)
        => position.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).OfType<InvocationExpressionSyntax>().Any(invocation => model.GetOperation(invocation) is INameOfOperation)
            ? new RefusalReason(RefusalCodes.EvaluationOrder, "The expression is in `nameof`, which does not evaluate it.", location, null)
            : null;

    /// <summary>
    /// Everything that the statement evaluates before the expression must be independent of what is evaluated there instead, so that either can come first.
    /// <see cref="EvaluationSteps"/> lists it, and what is not known to keep an order is refused.
    /// </summary>
    /// <param name="position">The place in the statement.</param>
    /// <param name="evaluated">The code that is evaluated there and just before the statement, before or after the refactoring.</param>
    public static RefusalReason? FindOrderProblem(SemanticModel model, OperationEffects effects, ExpressionSyntax position, ExpressionSyntax evaluated, StatementSyntax statement, FileRange location)
    {
        RefusalReason Refuse(string message) => new(RefusalCodes.EvaluationOrder, message, location, null);
        var operand = WrittenOperations.Of(model, position, CancellationToken.None);
        var moved = WrittenOperations.Of(model, evaluated, CancellationToken.None);
        if (operand is null || moved is null)
        {
            return Refuse($"The compiler does not tell how `{evaluated}` is evaluated.");
        }

        for (; !IsWholeStatement(operand, statement); operand = operand.Parent!)
        {
            if (operand.Parent is not { } parent)
            {
                return Refuse("The compiler does not tell what the statement evaluates before the expression.");
            }

            if (EvaluationSteps.Before(parent, operand, moved) is not { } steps)
            {
                return Refuse(parent is IInterpolatedStringHandlerCreationOperation handler
                    ? $"The expression is in an interpolated string that becomes a `{handler.Type?.Name}`, which runs code before the expression, and can leave it out."
                    : $"What `{parent.Syntax}` evaluates before the expression, and what it does to it, is not known.");
            }

            if (steps.FirstOrDefault(step => !IsIndependent(effects, step, moved)) is { } before)
            {
                return Refuse(before.What == EvaluationSteps.Kind.MadeIntoText
                    ? $"`{before.Value.Syntax}` is made into text before the expression is evaluated, which can run code, or depend on what the expression does."
                    : $"`{before.Value.Syntax}` is evaluated before the expression, and might be affected by it.");
            }
        }

        return null;
    }

    static bool IsWholeStatement(IOperation operation, StatementSyntax statement) => operation.Syntax == statement && operation.Parent?.Syntax != statement;

    static bool IsIndependent(OperationEffects effects, EvaluationSteps.Step step, IOperation moved)
    {
        var before = step.What == EvaluationSteps.Kind.MadeIntoText ? OperationEffects.OfFormatting(step.Value) : effects.Of(step.Value, moved.Syntax);
        return !before.HasFlag(Effects.Unknown) && OperationEffects.AreIndependent(before, effects.Of(moved, step.Value.Syntax));
    }

    public record Placement(StatementSyntax? Statement, RefusalReason? Problem);
}
