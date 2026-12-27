using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>An <c>if</c> with empty branches that a change adds right before the statement at <see cref="Restructuring.MemberPosition"/>.</summary>
/// <param name="FindProblem">Finds what evaluating its condition could do, in the changed file.</param>
public record AddedIf(Func<IfStatementSyntax, SemanticModel, RefusalReason?> FindProblem);
