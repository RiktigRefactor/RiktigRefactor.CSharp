using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>What the variables of an inlined method are called in the caller.</summary>
/// <param name="newNames">The names that the caller of the refactoring chose, by the name in the method.</param>
/// <param name="usedAsTheyAre">The caller's variables that take the place of the parameters they are passed for, which get no variable of their own.</param>
public class InlinedNames(IReadOnlyList<ISymbol> variables, IReadOnlyDictionary<string, string> newNames, IReadOnlyDictionary<ISymbol, ISymbol> usedAsTheyAre)
{
    readonly Dictionary<string, ISymbol> _byAnchor = variables.ToDictionary(AnchorFor, variable => variable, StringComparer.Ordinal);

    public IReadOnlyList<ISymbol> Variables { get; } = variables;

    public IReadOnlyDictionary<ISymbol, ISymbol> UsedAsTheyAre { get; } = usedAsTheyAre;

    public static string AnchorFor(ISymbol variable) => $"inline-function-{variable.Name}-{variable.Locations[0].SourceSpan.Start}";

    /// <summary>The name of the variable in the caller, given how the method writes it.</summary>
    public string NameOf(ISymbol variable, string written) => newNames.GetValueOrDefault(variable.Name) ?? written;

    /// <summary>Gives the pieces, which copy code of the method, the names that its variables have in the caller.</summary>
    public IReadOnlyList<SourcePiece> In(IEnumerable<SourcePiece> pieces) => [.. pieces.Select(In)];

    SourcePiece In(SourcePiece piece) => piece switch
    {
        DeclarationPiece declaration => declaration with { Text = NameOf(this._byAnchor[declaration.Anchor], declaration.Text) },
        NamePiece { Expected: BindsToDeclaration { Anchor: var anchor } } name => UsedAsTheyAre.TryGetValue(this._byAnchor[anchor], out var original)
            ? new NamePiece(name.Text, new BindsToOriginal(original))
            : name with { Text = NameOf(this._byAnchor[anchor], name.Text) },
        _ => piece,
    };
}
