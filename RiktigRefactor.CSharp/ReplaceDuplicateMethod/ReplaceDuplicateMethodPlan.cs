using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>The edits that retarget every reference to the duplicate and delete it.</summary>
/// <param name="RemovedNames">Spans whose original names the edits remove on purpose: the duplicate's declaration, and the names and qualifiers of retargeted references.</param>
public record ReplaceDuplicateMethodPlan(IReadOnlyList<SourceEdit> Edits, IReadOnlyList<(DocumentId Document, TextSpan Span)> RemovedNames, IReadOnlyList<Warning> Warnings);
