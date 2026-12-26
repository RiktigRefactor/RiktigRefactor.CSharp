using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <param name="Result">What the action did, with its share of the edits, or why it is refused. Paths are absolute, and places are those in the original files.</param>
/// <param name="ConflictsWith">The lines of the actions that a refused action conflicts with.</param>
public record ActionResult(BatchAction Action, RefactoringResult Result, IReadOnlyList<int> ConflictsWith);
