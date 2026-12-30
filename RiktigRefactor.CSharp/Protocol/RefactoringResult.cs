using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Protocol;

public record RefactoringResult(
    RefactoringStatus Status,
    IReadOnlyList<FileEdit> Edits,
    IReadOnlyList<Warning> Warnings,
    IReadOnlyList<RefusalReason> Reasons)
{
    /// <summary>Gets the solution after the refactoring, or null when refused.</summary>
    [JsonIgnore]
    public Solution? NewSolution { get; init; }

    /// <summary>Gets the absolute directory that every <c>file</c> in this result is relative to, or null while paths are still absolute.</summary>
    public string? WorkspaceRoot { get; init; }

    /// <summary>Gets the suggested commit message, or null when none was asked for.</summary>
    public CommitMessage? Commit { get; init; }

    /// <summary>Gets how many occurrences were replaced, counting the selection, or null when `allOccurrences` was not asked for.</summary>
    public int? ReplacedOccurrences { get; init; }

    /// <summary>Returns a copy whose file paths are relative to <paramref name="workspaceRoot"/> and use <c>/</c> on every OS.</summary>
    public RefactoringResult WithWorkspaceRelativePaths(string workspaceRoot)
    {
        string Relative(string file) => Path.GetRelativePath(workspaceRoot, file).Replace('\\', '/');
        FileRange? RelativeRange(FileRange? range) => range is null ? null : range with { File = Relative(range.File) };

        return this with
        {
            WorkspaceRoot = workspaceRoot,
            Edits = [.. Edits.Select(edit => edit with { File = Relative(edit.File) })],
            Warnings = [.. Warnings.Select(warning => warning with { Location = RelativeRange(warning.Location) })],
            Reasons = [.. Reasons.Select(reason => reason with { Location = RelativeRange(reason.Location) })],
        };
    }

    /// <summary>Returns a copy with more warnings, or the same result if it is a refusal. A declaration that every target framework compiles gives each warning once.</summary>
    public RefactoringResult WithWarnings(IEnumerable<Warning> warnings)
        => Status == RefactoringStatus.Success ? this with { Warnings = [.. Warnings.Concat(warnings).Distinct()] } : this;

    public static RefactoringResult Refuse(RefusalReason reason)
        => new(RefactoringStatus.Refused, [], [], [reason]);

    /// <summary>Refuses with every reason once. A place that every target framework compiles gives a reason for each.</summary>
    public static RefactoringResult Refuse(IEnumerable<RefusalReason> reasons)
        => new(RefactoringStatus.Refused, [], [], [.. reasons.Distinct()]);

    public static RefactoringResult Refuse(string code, string message, FileRange? location = null, string? suggestion = null)
        => Refuse(new RefusalReason(code, message, location, suggestion));

    internal static RefusalReason ReasonAt(string code, string message, Location? location, string? suggestion)
        => new(code, message, location is null ? null : Ranges.FromLocation(location), suggestion);

    internal static RefusalReason InternalFailureAt(SyntaxNode? node, string message)
        => new(RefusalCodes.InternalVerificationFailed, message, node is null ? null : Ranges.FromSpan(node.SyntaxTree, node.Span), "Please report this as a bug.");

    internal static RefusalReason InternalFailure(string message)
        => new(RefusalCodes.InternalVerificationFailed, message, null, "Please report this as a bug.");
}
