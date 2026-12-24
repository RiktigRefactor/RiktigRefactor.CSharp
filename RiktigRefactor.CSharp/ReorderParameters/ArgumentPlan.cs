using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>How to change the arguments of one call, so that each reaches the same parameter in the new order.</summary>
/// <param name="NewOrder">For each place in the call, the index of the argument that comes there.</param>
/// <param name="FirstNamed">The index of the first argument to write a name before, with every one after it; the number of arguments when there is none.</param>
/// <param name="ChangesEvaluationOrder">True if arguments that are not known to be independent are evaluated in another order.</param>
public record ArgumentPlan(IReadOnlyList<int> NewOrder, int FirstNamed, bool ChangesEvaluationOrder)
{
    public bool Reorders => NewOrder.Where((from, to) => from != to).Any();

    /// <param name="newOrdinals">For each parameter in the old order, its place in the new one.</param>
    /// <returns>The first form in the specification that applies, where the last one changes the order of evaluation, or null if none does.</returns>
    public static ArgumentPlan? Create(FunctionCall call, IReadOnlyList<int> newOrdinals, CancellationToken cancellationToken)
    {
        var arguments = call.Arguments.Select(argument => new Argument(
            argument,
            newOrdinals[ParameterIndex(call, argument)],
            argument.NameColon is not null,
            call.IsElement(argument))).ToList();

        // The receiver of an extension method that is called like an instance method is not in the argument list.
        var firstPlace = call.Operations.Any(call.IsReceiver) ? 1 : 0;
        var independence = new ArgumentIndependence(call.Model, cancellationToken);
        var written = Enumerable.Range(0, arguments.Count).ToList();
        var orders = new[]
        {
            written,
            [.. written.OrderBy(index => arguments[index].IsNamed).ThenBy(index => arguments[index].IsNamed ? 0 : arguments[index].NewOrdinal)],
            [.. written.OrderBy(index => arguments[index].NewOrdinal)],
        }.Where(order => AllReachTheirParameter([.. order.Select(index => arguments[index])], firstPlace)).ToList();

        if (orders.FirstOrDefault(order => KeepsEvaluationOrder(call, order, independence)) is { } independent)
        {
            return new ArgumentPlan(independent, arguments.Count, false);
        }

        var firstNamed = written.First(count => !AllReachTheirParameter([.. arguments.Take(count + 1)], firstPlace));
        if (!arguments.Skip(firstNamed).Any(argument => argument.IsElement) && !MayBeCompiledWrongWithNames(call))
        {
            return new ArgumentPlan(written, firstNamed, false);
        }

        return orders.Count > 0 ? new ArgumentPlan(orders[0], arguments.Count, true) : null;
    }

    static int ParameterIndex(FunctionCall call, ArgumentSyntax argument) => ParameterIndexOf(call.OperationOf(argument)!);

    /// <summary>The index of the parameter in the declaration, where the receiver of an extension method is the first.</summary>
    public static int ParameterIndexOf(IArgumentOperation argument)
        => argument.Parameter!.Ordinal + (argument.Parameter.ContainingSymbol is IMethodSymbol { ReducedFrom: not null } ? 1 : 0);

    /// <summary>
    /// The rules of C# for arguments without names: one is for the parameter at its place, and can follow a named one only if that is at its place too.
    /// The elements of a <c>params</c> collection are for the last parameter, from its place on.
    /// </summary>
    static bool AllReachTheirParameter(List<Argument> arguments, int firstPlace)
    {
        var allAtTheirPlace = true;
        for (var index = 0; index < arguments.Count; index++)
        {
            var argument = arguments[index];
            var isAtItsPlace = argument.IsElement
                ? argument.NewOrdinal <= firstPlace + index && (argument.NewOrdinal == firstPlace + index || arguments[index - 1].IsElement)
                : argument.NewOrdinal == firstPlace + index;
            if (!argument.IsNamed && !(isAtItsPlace && allAtTheirPlace))
            {
                return false;
            }

            allAtTheirPlace &= isAtItsPlace;
        }

        return true;
    }

    static bool KeepsEvaluationOrder(FunctionCall call, List<int> order, ArgumentIndependence independence)
    {
        for (var later = 0; later < order.Count; later++)
        {
            for (var earlier = 0; earlier < later; earlier++)
            {
                if (order[earlier] > order[later]
                    && !independence.AreIndependent(call.OperationOf(call.Arguments[order[later]])!, call.OperationOf(call.Arguments[order[earlier]])!))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// The compiler keeps the values of named arguments that are out of place in temporary variables.
    /// References can't be kept across an <c>await</c>, and it does not see that an argument can make a <c>ref</c> variable refer to something else.
    /// </summary>
    static bool MayBeCompiledWrongWithNames(FunctionCall call)
        => call.Operations.Any(operation => operation.Parameter!.RefKind != RefKind.None)
            && call.Arguments.SelectMany(argument => argument.DescendantNodes()).Any(node => node is AwaitExpressionSyntax or AssignmentExpressionSyntax { Right: RefExpressionSyntax });

    record Argument(ArgumentSyntax Syntax, int NewOrdinal, bool IsNamed, bool IsElement);
}
