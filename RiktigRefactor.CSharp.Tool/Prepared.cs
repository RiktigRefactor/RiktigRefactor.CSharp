using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>What to run on the loaded workspace, or why nothing is run.</summary>
public record Prepared(Document? Document, RunnableRefactoring? Runnable, RefactoringResult? Refusal);
