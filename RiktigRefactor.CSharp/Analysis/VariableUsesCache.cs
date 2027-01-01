using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>The uses of the variables of one file, each found once.</summary>
public class VariableUsesCache(SemanticModel model, CancellationToken cancellationToken)
{
    readonly Dictionary<ISymbol, VariableUses> _uses = [with(SymbolEqualityComparer.Default)];

    public VariableUses Of(ISymbol variable)
    {
        if (!this._uses.TryGetValue(variable, out var uses))
        {
            uses = new VariableUses(model, variable, cancellationToken);
            this._uses[variable] = uses;
        }

        return uses;
    }
}
