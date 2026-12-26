using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>What a commit message says about one refactoring.</summary>
/// <param name="Options">The options of the request, as <see cref="RefactoringRequest.Options"/> holds them.</param>
/// <param name="RelativeFile">The file of the location, relative to the workspace's directory, using <c>/</c>.</param>
public record AppliedRefactoring(CommitDescription Description, IReadOnlyDictionary<string, object> Options, string RelativeFile, IReadOnlyList<Warning> Warnings);
