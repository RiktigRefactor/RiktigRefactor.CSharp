using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <param name="Result">The result, whose paths are still absolute.</param>
public record Outcome(Solution? Solution, string WorkspaceRoot, RefactoringResult Result, bool CommitFailed);
