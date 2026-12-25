using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.SplitVariable;

/// <summary>
/// Finds which uses of a variable can see the value of one assignment, and which can see another value, from the compiler's control flow graph.
/// It errs only by finding too many: an exception can leave a `try` before or after any assignment in it, and a `finally` that assigns may do it or not.
/// </summary>
public class AssignmentReach
{
    readonly SemanticModel _model;
    readonly ISymbol _variable;
    readonly AssignmentExpressionSyntax _assignment;
    readonly Dictionary<IdentifierNameSyntax, Values> _seen = [];

    AssignmentReach(SemanticModel model, ISymbol variable, AssignmentExpressionSyntax assignment)
    {
        this._model = model;
        this._variable = variable;
        this._assignment = assignment;
    }

    /// <summary>The values that a variable can have somewhere.</summary>
    [Flags]
    public enum Values
    {
        None = 0,

        /// <summary>The value of the assignment.</summary>
        OfAssignment = 1,

        /// <summary>What it is declared with, or gets anywhere else.</summary>
        Other = 2,
    }

    /// <summary>The uses of the variable that can run, with the values that each can see, or null when the function has no control flow graph.</summary>
    /// <param name="variable">A variable of the function that <paramref name="assignment"/> is directly in, which no other function captures.</param>
    public static IReadOnlyDictionary<IdentifierNameSyntax, Values>? Find(SemanticModel model, ISymbol variable, AssignmentExpressionSyntax assignment, CancellationToken cancellationToken)
    {
        if (FindGraph(model, assignment, cancellationToken) is not { } graph)
        {
            return null;
        }

        var reach = new AssignmentReach(model, variable, assignment);
        reach.Follow(graph);
        return reach._seen;
    }

    static ControlFlowGraph? FindGraph(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken)
    {
        if (node.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax) is not { } function)
        {
            var root = node.Ancestors().Select(ancestor => model.GetOperation(ancestor, cancellationToken)).OfType<IOperation>().FirstOrDefault(operation => operation.Parent is null);
            return root is IBlockOperation or IMethodBodyBaseOperation or IFieldInitializerOperation or IPropertyInitializerOperation or IParameterInitializerOperation ? ControlFlowGraph.Create(root.Syntax, model, cancellationToken) : null;
        }

        if (FindGraph(model, function, cancellationToken) is not { } around)
        {
            return null;
        }

        if (function is LocalFunctionStatementSyntax)
        {
            return model.GetDeclaredSymbol(function, cancellationToken) is IMethodSymbol symbol && around.LocalFunctions.Contains(symbol, SymbolEqualityComparer.Default)
                ? around.GetLocalFunctionControlFlowGraph(symbol, cancellationToken)
                : null;
        }

        var lambda = around.Blocks
            .SelectMany(block => block.Operations.Append(block.BranchValue))
            .OfType<IOperation>()
            .SelectMany(operation => operation.DescendantsAndSelf())
            .OfType<IFlowAnonymousFunctionOperation>()
            .FirstOrDefault(candidate => candidate.Syntax == function);
        return lambda is null ? null : around.GetAnonymousFunctionControlFlowGraph(lambda, cancellationToken);
    }

    /// <summary>Goes through the blocks until no block gets another value.</summary>
    void Follow(ControlFlowGraph graph)
    {
        var atEntry = new Values[graph.Blocks.Length];
        atEntry[0] = Values.Other;
        var assignedIn = new Values[graph.Blocks.Length];
        var isChanged = true;
        while (isChanged)
        {
            isChanged = false;
            foreach (var block in graph.Blocks)
            {
                var (atEnd, anywhere) = Run(block, atEntry[block.Ordinal]);
                assignedIn[block.Ordinal] = AssignedIn(block);
                foreach (var branch in new[] { block.FallThroughSuccessor, block.ConditionalSuccessor }.OfType<ControlFlowBranch>())
                {
                    var inFinally = branch.FinallyRegions.SelectMany(BlocksOf).Aggregate(Values.None, (values, ordinal) => values | assignedIn[ordinal]);
                    isChanged |= branch.Destination is { } destination && Add(destination.Ordinal, atEnd | inFinally);
                }

                foreach (var handler in HandlersAround(block.EnclosingRegion))
                {
                    isChanged |= Add(handler.FirstBlockOrdinal, anywhere);
                }
            }
        }

        bool Add(int ordinal, Values values)
        {
            var before = atEntry[ordinal];
            atEntry[ordinal] |= values;
            return atEntry[ordinal] != before;
        }
    }

    static IEnumerable<int> BlocksOf(ControlFlowRegion region) => Enumerable.Range(region.FirstBlockOrdinal, region.LastBlockOrdinal - region.FirstBlockOrdinal + 1);

    /// <summary>The `catch`, filter and `finally` regions that an exception in <paramref name="region"/> can lead to.</summary>
    static IEnumerable<ControlFlowRegion> HandlersAround(ControlFlowRegion? region)
    {
        for (; region is not null; region = region.EnclosingRegion)
        {
            if (region is { Kind: ControlFlowRegionKind.Try, EnclosingRegion: { } statement })
            {
                foreach (var handler in statement.NestedRegions.Where(nested => nested.Kind != ControlFlowRegionKind.Try))
                {
                    yield return handler;
                }
            }
        }
    }

    /// <summary>The values at the end of a block, and those that the variable can have anywhere in it.</summary>
    (Values AtEnd, Values Anywhere) Run(BasicBlock block, Values values)
    {
        // The entry block has no code, and a block that nothing leads to does not run.
        if (values == Values.None)
        {
            return (Values.None, Values.None);
        }

        var anywhere = values;
        foreach (var operation in block.Operations.Append(block.BranchValue).OfType<IOperation>().SelectMany(InOrder))
        {
            values = After(operation, values);
            anywhere |= values;
        }

        return (values, anywhere);
    }

    /// <summary>The values that the variable gets in a block. One that is only passed through is not among them.</summary>
    Values AssignedIn(BasicBlock block)
        => block.Operations.Append(block.BranchValue).OfType<IOperation>().SelectMany(InOrder).Aggregate(Values.None, (values, operation) => values | After(operation, Values.None));

    /// <summary>An operation comes after what it is made of.</summary>
    static IEnumerable<IOperation> InOrder(IOperation operation) => operation.ChildOperations.SelectMany(InOrder).Append(operation);

    Values After(IOperation operation, Values values)
    {
        if (operation is ISimpleAssignmentOperation)
        {
            return operation.Syntax switch
            {
                AssignmentExpressionSyntax assignment when assignment == this._assignment => Values.OfAssignment,
                AssignmentExpressionSyntax { Left: IdentifierNameSyntax target } when IsVariable(target) => Values.Other,
                VariableDeclaratorSyntax declarator when SymbolEqualityComparer.Default.Equals(this._model.GetDeclaredSymbol(declarator), this._variable) => Values.Other,
                _ => values,
            };
        }

        if (operation is not (ILocalReferenceOperation or IParameterReferenceOperation) || operation.Syntax is not IdentifierNameSyntax name || !IsVariable(name) || SplitVariableRefactoring.IsWhollyAssigned(name))
        {
            return values;
        }

        this._seen[name] = this._seen.GetValueOrDefault(name) | values;
        return Analysis.VariableUses.Classify(this._model, name, CancellationToken.None) == Analysis.VariableUses.Use.Reads ? values : values | Values.Other;
    }

    bool IsVariable(IdentifierNameSyntax name)
        => name.Identifier.ValueText == this._variable.Name && SymbolEqualityComparer.Default.Equals(this._model.GetSymbolInfo(name).Symbol, this._variable);
}
