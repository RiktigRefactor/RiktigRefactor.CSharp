namespace RiktigRefactor.CSharp.Extraction;

/// <summary>What kind of function the selected code becomes, which decides what the code may contain and how it reaches <c>this</c>.</summary>
/// <param name="Noun">What refusal messages call the function.</param>
/// <param name="PassesThisAsParameter">
/// True when the function has no <c>this</c> of its own, so the selection's <c>this</c> becomes a parameter: a copy of a struct, and no way to write <c>base</c>.
/// False when the function runs on the same <c>this</c> as the selection did.
/// </param>
/// <param name="MaxParameters">The most parameters the function can have, or null when there is no limit.</param>
/// <param name="ExtractsStatementsOutsideBlocks">True when statements of a `switch` section, or the body of an `if` or a loop without braces, may be selected.</param>
/// <param name="PassesCapturedVariablesThatNeverChange">True when a variable that a lambda or local function captures may be passed in, if it is assigned only where it is declared.</param>
public record ExtractionForm(string Noun, bool PassesThisAsParameter, int? MaxParameters, bool ExtractsStatementsOutsideBlocks, bool PassesCapturedVariablesThatNeverChange)
{
    /// <summary>An immediately-invoked <c>static</c> lambda, converted to <c>Func</c> or <c>Action</c>.</summary>
    public static ExtractionForm StaticLambda { get; } = new("lambda", PassesThisAsParameter: true, MaxParameters: 16, ExtractsStatementsOutsideBlocks: false, PassesCapturedVariablesThatNeverChange: false);

    /// <summary>A method of the type that holds the selection.</summary>
    public static ExtractionForm Method { get; } = new("method", PassesThisAsParameter: false, MaxParameters: null, ExtractsStatementsOutsideBlocks: true, PassesCapturedVariablesThatNeverChange: true);
}
