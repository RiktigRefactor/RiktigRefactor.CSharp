using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Rewriting;

/// <summary>What a refactoring checks in its result besides what <see cref="RewriteAndVerify"/> checks for all of them.</summary>
/// <param name="FindProblemAsync">Finds a reason to refuse the result.</param>
/// <param name="FindCallerInfoChangesInCopiesAsync">Finds the calls that receive other caller information in a copy of their code, which has no original text to find them by.</param>
public record FurtherChecks(
    Func<RewrittenSolution, CancellationToken, Task<RefusalReason?>> FindProblemAsync,
    Func<RewrittenSolution, CancellationToken, Task<IReadOnlyList<CallerInfoChange>>> FindCallerInfoChangesInCopiesAsync);
