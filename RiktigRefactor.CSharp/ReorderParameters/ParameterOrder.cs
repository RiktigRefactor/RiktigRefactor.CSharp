using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>The new order of the parameters of a function. The receiver of an extension method stays first.</summary>
/// <param name="OldIndexes">For each place in the new order, the index of the parameter in the old one.</param>
public record ParameterOrder(IReadOnlyList<int> OldIndexes)
{
    /// <summary>Gets, for each parameter in the old order, its place in the new one.</summary>
    public IReadOnlyList<int> NewIndexes { get; } = [.. Enumerable.Range(0, OldIndexes.Count).OrderBy(place => OldIndexes[place])];

    /// <param name="names">All the parameters in the new order, without the receiver of an extension method.</param>
    /// <returns>The order, or why it is not a valid one.</returns>
    public static (ParameterOrder? Order, string? Problem) Create(IMethodSymbol function, IReadOnlyList<string> names)
    {
        var listed = function.Parameters.Skip(function.IsExtensionMethod ? 1 : 0).ToList();
        var parameters = new List<IParameterSymbol>();
        foreach (var name in names)
        {
            if (listed.FirstOrDefault(parameter => parameter.Name == name.TrimStart('@')) is not { } found)
            {
                return (null, function.IsExtensionMethod && function.Parameters[0].Name == name.TrimStart('@')
                    ? $"`{name}` is the receiver of the extension method, which stays first and is not listed."
                    : $"The function has no parameter named `{name}`.");
            }

            if (parameters.Contains(found, SymbolEqualityComparer.Default))
            {
                return (null, $"The parameter `{name}` is named twice.");
            }

            parameters.Add(found);
        }

        if (listed.Except(parameters, SymbolEqualityComparer.Default).FirstOrDefault() is { } missing)
        {
            return (null, $"The parameter `{missing.Name}` is missing: name every parameter, in the new order.");
        }

        return FindProblem(listed, parameters) is { } problem
            ? (null, problem)
            : (new ParameterOrder([.. function.Parameters.Except(listed, SymbolEqualityComparer.Default).Concat(parameters).Select(parameter => ((IParameterSymbol)parameter!).Ordinal)]), null);
    }

    static string? FindProblem(List<IParameterSymbol> oldOrder, List<IParameterSymbol> newOrder)
    {
        if (newOrder.SequenceEqual(oldOrder, SymbolEqualityComparer.Default))
        {
            return "The parameters are already in this order.";
        }

        if (newOrder.SkipLast(1).FirstOrDefault(parameter => parameter.IsParams) is { } collection)
        {
            return $"The `params` parameter `{collection.Name}` must stay last.";
        }

        return newOrder.SkipWhile(parameter => !parameter.IsOptional).FirstOrDefault(parameter => !parameter.IsOptional && !parameter.IsParams) is { } required
            ? $"The parameter `{required.Name}` has no default value, so it can't come after one that has."
            : null;
    }
}
