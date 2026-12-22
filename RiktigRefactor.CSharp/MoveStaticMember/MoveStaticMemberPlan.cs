using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>The edits that move <paramref name="Member"/>, the original spans of the qualifiers they replace, and the file of a target the move creates.</summary>
/// <param name="DelegateIdentityChange">A delegate that could be another object after the move, or have another <c>Target</c>; null if there is none.</param>
public record MoveStaticMemberPlan(ISymbol Member, IReadOnlyList<SourceEdit> Edits, IReadOnlyList<(DocumentId Document, TextSpan Span)> ReplacedQualifiers, IReadOnlyList<Warning> Warnings, IReadOnlyList<CreatedDocument> CreatedDocuments, RefusalReason? DelegateIdentityChange);
