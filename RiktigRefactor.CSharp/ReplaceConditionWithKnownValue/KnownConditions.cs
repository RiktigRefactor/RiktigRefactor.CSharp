using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.IfStatements;

namespace RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;

/// <summary>What the <c>if</c> statements around an expression decided before it is evaluated.</summary>
public class KnownConditions
{
    readonly SemanticModel _model;
    readonly CancellationToken _cancellationToken;
    readonly List<Fact> _facts = [];
    readonly List<Fact> _used = [];
    readonly List<VariableTest> _tests = [];

    public KnownConditions(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
    {
        this._model = model;
        this._cancellationToken = cancellationToken;
        SyntaxNode child = expression;
        for (var parent = expression.Parent; parent is not null and not (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax); child = parent, parent = parent.Parent)
        {
            if (parent is IfStatementSyntax decided && child != decided.Condition)
            {
                Learn(decided, decided.Condition, child == decided.Statement);
            }
        }
    }

    /// <summary>Gets the <c>if</c> statements whose conditions the answers so far rely on, with the variable that they test.</summary>
    public IEnumerable<(IfStatementSyntax If, ISymbol Variable)> Used => this._used.Select(fact => (fact.If, fact.Test.Variable)).Distinct();

    /// <summary>Gets a value indicating whether an answer relies on what a named constant is.</summary>
    public bool ReliesOnNamedConstant => this._tests.Concat(this._used.Select(fact => fact.Test)).Any(test => test.HasNamedConstant);

    /// <summary>The value that the expression always has here, or null when it is not known, or evaluating it could do something.</summary>
    public bool? ValueOf(ExpressionSyntax expression)
    {
        var condition = AndOperands.WithoutParentheses(expression);
        if (NotOperand(condition) is { } operand)
        {
            return !ValueOf(operand);
        }

        if (Operands(condition) is not var (isAnd, left, right))
        {
            return VariableTest.Read(this._model, condition, this._cancellationToken) is { } test ? ValueOf(test) : null;
        }

        // One operand that is false makes `&&` false, and one that is true makes `||` true, if what is evaluated before it does nothing.
        var decides = !isAnd;
        var first = ValueOf(left);
        if (first == decides)
        {
            return IsHarmless(left) && MeansNothing(right) ? decides : null;
        }

        var second = ValueOf(right);
        return second == decides ? (IsHarmless(left) ? decides : null)
            : first is not null && second is not null ? !decides
            : null;
    }

    bool? ValueOf(VariableTest test)
    {
        foreach (var fact in this._facts.Where(fact => SymbolEqualityComparer.Default.Equals(fact.Test.Variable, test.Variable)))
        {
            if (test.ResultAfter(fact.Test, fact.Outcome) is { } result)
            {
                this._used.Add(fact);
                this._tests.Add(test);
                return result;
            }
        }

        return null;
    }

    /// <summary>What has a known value is harmless too, as nothing else in it runs.</summary>
    bool IsHarmless(ExpressionSyntax expression)
        => HarmlessCondition.FindProblem(this._model, expression, this._cancellationToken) is null || ValueOf(expression) is not null;

    /// <summary>True for an operand that never runs, and whose presence changes nothing else: it declares nothing, and has no function that captures variables, and no `await`.</summary>
    static bool MeansNothing(ExpressionSyntax operand)
        => !operand.ContainsDirectives
            && !operand.DescendantNodesAndSelf().Any(node => node is VariableDesignationSyntax or AnonymousFunctionExpressionSyntax or QueryExpressionSyntax or AwaitExpressionSyntax or ThrowExpressionSyntax or StackAllocArrayCreationExpressionSyntax or ImplicitStackAllocArrayCreationExpressionSyntax);

    /// <summary>After a true `&amp;&amp;` both operands are true, and after a false `||` both are false.</summary>
    void Learn(IfStatementSyntax decided, ExpressionSyntax expression, bool outcome)
    {
        var condition = AndOperands.WithoutParentheses(expression);
        if (NotOperand(condition) is { } operand)
        {
            Learn(decided, operand, !outcome);
        }
        else if (Operands(condition) is var (isAnd, left, right))
        {
            if (isAnd == outcome)
            {
                Learn(decided, left, outcome);
                Learn(decided, right, outcome);
            }
        }
        else if (VariableTest.Read(this._model, condition, this._cancellationToken) is { } test)
        {
            this._facts.Add(new Fact(decided, test, outcome));
        }
    }

    ExpressionSyntax? NotOperand(ExpressionSyntax condition)
        => this._model.GetOperation(condition, this._cancellationToken) is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null, IsLifted: false } ? ((PrefixUnaryExpressionSyntax)condition).Operand : null;

    (bool IsAnd, ExpressionSyntax Left, ExpressionSyntax Right)? Operands(ExpressionSyntax condition)
        => this._model.GetOperation(condition, this._cancellationToken) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr, OperatorMethod: null, IsLifted: false } both
            && condition is BinaryExpressionSyntax syntax
            ? (both.OperatorKind == BinaryOperatorKind.ConditionalAnd, syntax.Left, syntax.Right)
            : null;

    record Fact(IfStatementSyntax If, VariableTest Test, bool Outcome);
}
