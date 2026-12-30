using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>
/// The code that can run after the new variable is assigned and before an occurrence that it replaces: what is written in between, and all of a loop that holds an occurrence.
/// Code in one branch of a `?:` or an `if` is not before an occurrence in the other.
/// What a function that runs there does is not included.
/// </summary>
public class CodeInTheMiddle
{
    readonly BlockSyntax _block;
    readonly IReadOnlyList<ExpressionSyntax> _occurrences;
    readonly int _start;
    readonly bool _hasGoto;

    /// <param name="first">The statement that the variable is assigned before, which is directly in a block.</param>
    /// <param name="occurrences">The occurrences, all in that statement or later ones of its block.</param>
    public CodeInTheMiddle(StatementSyntax first, IReadOnlyList<ExpressionSyntax> occurrences)
    {
        this._block = (BlockSyntax)first.Parent!;
        this._occurrences = occurrences;
        this._start = first.SpanStart;
        this._hasGoto = FunctionAround(this._block).DescendantNodes().Any(node => node is GotoStatementSyntax);
    }

    /// <summary>True if a write of a variable at <paramref name="write"/> can happen in the middle.</summary>
    public bool HasWrite(SyntaxNode write)
        => write.SpanStart >= this._start
            && !Leaves(write)
            && EndFor(write) is var (last, end)
            && write.SpanStart < end
            && !(last is not null && write.Ancestors().OfType<AssignmentExpressionSyntax>().Any(assignment => IsTargetOf(assignment, write) && assignment.Right.Span.Contains(last.Span)));

    /// <summary>The operations that run in the middle, except those of the occurrences, which are replaced.</summary>
    public IEnumerable<IOperation> OperationsOf(SemanticModel model, CancellationToken cancellationToken)
        => this._block.Statements.Where(statement => statement.SpanStart >= this._start)
            .SelectMany(statement => model.GetOperation(statement, cancellationToken) is { } operation ? OperationsIn(operation) : []);

    IEnumerable<IOperation> OperationsIn(IOperation operation)
    {
        var span = operation.Syntax.Span;
        var (last, end) = EndFor(operation.Syntax);
        if (span.Start >= end || this._occurrences.Any(occurrence => occurrence.Span.Contains(span)) || Leaves(operation.Syntax))
        {
            return [];
        }

        // The body of a lambda or a local function runs where it is called.
        var inside = operation is IAnonymousFunctionOperation or ILocalFunctionOperation ? [] : operation.ChildOperations.SelectMany(OperationsIn);
        var isAfterLast = last is not null && span.Contains(last.Span) && ActsAfterOperands(operation, last);
        return isAfterLast ? inside : inside.Prepend(operation);
    }

    /// <summary>
    /// Where the code ends that can run before an occurrence, of those that can run in the same pass through the block as <paramref name="code"/>.
    /// `Last` is the occurrence that ends it, or null if a loop or a jump back does.
    /// </summary>
    (ExpressionSyntax? Last, int End) EndFor(SyntaxNode code)
    {
        // A jump back can run anything in the block again.
        if (this._hasGoto)
        {
            return (null, this._block.Span.End);
        }

        var reachable = this._occurrences.Where(occurrence => !AreInDifferentBranches(code, occurrence)).ToList();
        if (reachable.Count == 0)
        {
            return (null, this._start);
        }

        var last = reachable.MaxBy(occurrence => occurrence.Span.End)!;
        var end = reachable.SelectMany(LoopsAround).Select(loop => loop.Span.End).Append(last.Span.End).Max();
        return (end == last.Span.End ? last : null, end);
    }

    /// <summary>True if only one of the two can run, unless the block runs again, which assigns the variable again. In a loop, the next iteration can take the other branch.</summary>
    bool AreInDifferentBranches(SyntaxNode code, ExpressionSyntax occurrence)
        => occurrence.Ancestors().TakeWhile(ancestor => ancestor != this._block)
            .Any(choice => BranchesOf(choice) is var (one, other)
                && ((one.Contains(code) && other.Contains(occurrence)) || (other.Contains(code) && one.Contains(occurrence)))
                && !LoopsAround(choice).Any());

    static (SyntaxNode One, SyntaxNode Other)? BranchesOf(SyntaxNode choice) => choice switch
    {
        ConditionalExpressionSyntax conditional => (conditional.WhenTrue, conditional.WhenFalse),
        IfStatementSyntax { Else: { } otherwise } conditional => (conditional.Statement, otherwise.Statement),
        _ => null,
    };

    /// <summary>The loops in the block that run <paramref name="node"/> again.</summary>
    IEnumerable<SyntaxNode> LoopsAround(SyntaxNode node)
        => node.Ancestors().TakeWhile(ancestor => ancestor != this._block).Where(ancestor => IsRepeatedBy(ancestor, node));

    /// <summary>
    /// True if it is the assignment that writes the variable, or a part of it, which it does after everything else.
    /// Another write in the target, such as in the index of `items[count++] = value`, runs before the value is evaluated.
    /// </summary>
    static bool IsTargetOf(AssignmentExpressionSyntax assignment, SyntaxNode variable)
        => assignment.Left.Span.Contains(variable.Span)
            && variable.Ancestors().TakeWhile(ancestor => ancestor != assignment).All(ancestor => ancestor is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ParenthesizedExpressionSyntax or TupleExpressionSyntax or ArgumentSyntax { Parent: TupleExpressionSyntax });

    /// <summary>The collection of a `foreach` is evaluated once.</summary>
    static bool IsRepeatedBy(SyntaxNode ancestor, SyntaxNode node)
        => ancestor is ForStatementSyntax or WhileStatementSyntax or DoStatementSyntax
            || (ancestor is CommonForEachStatementSyntax loop && !loop.Expression.Span.Contains(node.Span));

    /// <summary>True for an operation that does nothing itself before all its operands are evaluated, of which <paramref name="operand"/> is a part.</summary>
    static bool ActsAfterOperands(IOperation operation, SyntaxNode operand) => operation switch
    {
        IInvocationOperation => true,
        ISimpleAssignmentOperation assignment => assignment.Value.Syntax.Span.Contains(operand.Span),
        IObjectCreationOperation creation => creation.Arguments.Any(argument => argument.Syntax.Span.Contains(operand.Span)),
        IForEachLoopOperation loop => loop.Collection.Syntax.Span.Contains(operand.Span),
        _ => false,
    };

    /// <summary>
    /// True for code in a block that ends by leaving the function, so that nothing after the block runs once it has run.
    /// A `try` around the block can hold on to an exception, and a jump out of the block can go on elsewhere.
    /// </summary>
    bool Leaves(SyntaxNode code)
    {
        foreach (var ancestor in code.AncestorsAndSelf().TakeWhile(ancestor => ancestor != this._block))
        {
            if (ancestor is TryStatementSyntax || NestedFunctions.IsNestedFunction(ancestor))
            {
                return false;
            }

            var ends = ancestor is ReturnStatementSyntax or ThrowStatementSyntax || (ancestor is BlockSyntax { Statements: [.., ReturnStatementSyntax or ThrowStatementSyntax] } && !ancestor.DescendantNodes().Any(IsJump));
            if (ends && !this._occurrences.Any(occurrence => ancestor.Span.Contains(occurrence.Span)))
            {
                return !ancestor.Ancestors().TakeWhile(around => around != this._block).Any(around => around is TryStatementSyntax || NestedFunctions.IsNestedFunction(around));
            }
        }

        return false;
    }

    static bool IsJump(SyntaxNode node) => node is BreakStatementSyntax or ContinueStatementSyntax or GotoStatementSyntax;

    static SyntaxNode FunctionAround(SyntaxNode node)
        => node.Ancestors().First(ancestor => ancestor is MemberDeclarationSyntax or CompilationUnitSyntax || NestedFunctions.IsNestedFunction(ancestor));
}
