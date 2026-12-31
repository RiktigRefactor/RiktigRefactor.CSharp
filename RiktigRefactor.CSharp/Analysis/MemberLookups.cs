using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>What a refactoring that gives a member another signature, name or place shares: code can find the member by its name when it runs, or in a configuration that is not compiled here.</summary>
public static class MemberLookups
{
    public static async Task<RefusalReason?> FindAsync(Solution solution, ISymbol member, CancellationToken cancellationToken)
        => await DynamicAccess.FindAsync(solution, [member.Name], cancellationToken).ConfigureAwait(false)
            ?? await UnsafeAccessors.FindAsync(solution, member.Name, member.Name, cancellationToken).ConfigureAwait(false)
            ?? (member is IMethodSymbol { MethodKind: MethodKind.LocalFunction } ? null : await ReflectionLookups.FindMemberAsync(solution, member, null, cancellationToken).ConfigureAwait(false))
            ?? await NamesWithoutMeaning.FindAsync(solution, [member.Name], cancellationToken).ConfigureAwait(false)
            ?? await FindInOtherConfigurationsAsync(solution, member.Name, cancellationToken).ConfigureAwait(false);

    static async Task<RefusalReason?> FindInOtherConfigurationsAsync(Solution solution, string name, CancellationToken cancellationToken)
        => await MethodTargets.FindDisabledTextMentioningAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } disabled
            ? new RefusalReason(RefusalCodes.PreprocessorRegion, $"A conditionally compiled region mentions `{name}`, so its references can't be updated in every configuration.", Ranges.FromLocation(disabled), null)
            : null;
}
