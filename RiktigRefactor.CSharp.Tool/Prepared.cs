using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>What to run on the loaded workspace, or why nothing is run.</summary>
public record Prepared(Document? Document, RunnableRefactoring? Runnable, RefactoringResult? Refusal)
{
    /// <summary>Gets the solution without the selection markers that gave the locations, or null when there are none.</summary>
    public MarkedSolution? Marked { get; init; }

    /// <summary>Gets the options of the request as the commit message writes them, with each file relative to the workspace's directory; none when there is no request.</summary>
    public IReadOnlyDictionary<string, object> TrailerOptions { get; init; } = new Dictionary<string, object>();
}
