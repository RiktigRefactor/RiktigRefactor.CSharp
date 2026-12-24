using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>A refactoring with its arguments, ready to run on a loaded document.</summary>
/// <param name="Refactor">Runs the refactoring on the document, given its text.</param>
/// <param name="Describe">Names what the refactoring did, for the commit message.</param>
public record RunnableRefactoring(
    Func<Document, SourceText, CancellationToken, Task<RefactoringResult>> Refactor,
    Func<Document, SourceText, CancellationToken, Task<CommitDescription>> Describe);
