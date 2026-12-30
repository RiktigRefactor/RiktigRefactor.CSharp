using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>
/// The code that can run after the new variable is assigned and before the last occurrence that it replaces: what is written in between, and all of a loop that holds an occurrence.
/// What a function that runs there does is not included.
/// </summary>
public class CodeInTheMiddle
{
    readonly BlockSyntax _block;
    readonly IReadOnlyList<ExpressionSyntax> _occurrences;
    readonly ExpressionSyntax? _last;
    readonly int _start;
    readonly int _end;

    /// <param name="first">The statement that the variable is assigned before, which is directly in a block.</param>
    /// <param name="occurrences">The occurrences, all in that statement or later ones of its block.</param>
    public CodeInTheMiddle(StatementSyntax first, IReadOnlyList<ExpressionSyntax> occurrences)
    {
        this._block = (BlockSyntax)first.Parent!;
        this._occurrences = occurrences;
        this._start = first.SpanStart;
        var last = occurrences.MaxBy(occurrence => occurrence.Span.End)!;
        var loops = occurrences.SelectMany(occurrence => occurrence.Ancestors().TakeWhile(ancestor => ancestor != this._block).Where(ancestor => IsRepeatedBy(ancestor, occurrence)));
        var end = loops.Select(loop => loop.Span.End).Append(last.Span.End).Max();

        // A jump back can run anything in the block again.
        var hasGoto = FunctionAround(this._block).DescendantNodes().Any(node => node is GotoStatementSyntax);
        this._end = hasGoto ? this._block.Span.End : end;
        this._last = !hasGoto && end == last.Span.End ? last : null;
    }

    /// <summary>True if a write of a variable at <paramref name="write"/> can happen in the middle.</summary>
    public bool HasWrite(SyntaxNode write)
        => write.SpanStart >= this._start
            && write.SpanStart < this._end
            && !Leaves(write)
            && !(this._last is not null && write.Ancestors().OfType<AssignmentExpressionSyntax>().Any(assignment => IsTargetOf(assignment, write) && assignment.Right.Span.Contains(this._last.Span)));

    /// <summary>The operations that run in the middle, except those of the occurrences, which are replaced.</summary>
    public IEnumerable<IOperation> OperationsOf(SemanticModel model, CancellationToken cancellationToken)
        => this._block.Statements.Where(statement => statement.SpanStart >= this._start && statement.SpanStart < this._end)
            .SelectMany(statement => model.GetOperation(statement, cancellationToken) is { } operation ? OperationsIn(operation) : []);

    IEnumerable<IOperation> OperationsIn(IOperation operation)
    {
        var span = operation.Syntax.Span;
        if (span.Start >= this._end || this._occurrences.Any(occurrence => occurrence.Span.Contains(span)) || Leaves(operation.Syntax))
        {
            return [];
        }

        // The body of a lambda or a local function runs where it is called.
        var inside = operation is IAnonymousFunctionOperation or ILocalFunctionOperation ? [] : operation.ChildOperations.SelectMany(OperationsIn);
        var isAfterLast = this._last is not null && span.Contains(this._last.Span) && ActsAfterOperands(operation, this._last);
        return isAfterLast ? inside : inside.Prepend(operation);
    }

    /// <summary>
    /// True if it is the assignment that writes the variable, or a part of it, which it does after everything else.
    /// Another write in the target, such as in the index of `items[count++] = value`, runs before the value is evaluated.
    /// </summary>
    static bool IsTargetOf(AssignmentExpressionSyntax assignment, SyntaxNode variable)
        => assignment.Left.Span.Contains(variable.Span)
            && variable.Ancestors().TakeWhile(ancestor => ancestor != assignment).All(ancestor => ancestor is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ParenthesizedExpressionSyntax or TupleExpressionSyntax or ArgumentSyntax { Parent: TupleExpressionSyntax });

    /// <summary>The collection of a `foreach` is evaluated once.</summary>
    static bool IsRepeatedBy(SyntaxNode ancestor, ExpressionSyntax occurrence)
        => ancestor is ForStatementSyntax or WhileStatementSyntax or DoStatementSyntax
            || (ancestor is CommonForEachStatementSyntax loop && !loop.Expression.Span.Contains(occurrence.Span));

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
