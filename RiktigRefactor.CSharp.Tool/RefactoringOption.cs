namespace RiktigRefactor.CSharp.Tool;

/// <param name="Name">The name in a request, in camel case, such as <c>newName</c>.</param>
/// <param name="NamesWhatExists">Whether the value names things that the workspace has, such as parameters, rather than giving new names.</param>
public record RefactoringOption(string Name, OptionKind Kind, string Description, bool IsRequired = false, bool NamesWhatExists = false);
