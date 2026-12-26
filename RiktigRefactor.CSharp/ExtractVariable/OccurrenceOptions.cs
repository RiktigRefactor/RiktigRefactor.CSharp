using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>Which occurrences of the selected expression Extract Variable replaces besides the selection.</summary>
/// <param name="Additional">Those that the caller names.</param>
/// <param name="All">Every one in the function, or none if one can't be replaced.</param>
/// <param name="AllowFewerEvaluations">Also where the tool can't prove that each evaluation gives the same.</param>
public record OccurrenceOptions(IReadOnlyList<TextSpan>? Additional = null, bool All = false, bool AllowFewerEvaluations = false);
