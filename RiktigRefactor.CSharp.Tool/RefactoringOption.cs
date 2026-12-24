namespace RiktigRefactor.CSharp.Tool;

/// <param name="Name">The name in a request, in camel case, such as <c>newName</c>.</param>
public record RefactoringOption(string Name, OptionKind Kind, string Description, bool IsRequired = false);
