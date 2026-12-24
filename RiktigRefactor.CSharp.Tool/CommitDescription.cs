namespace RiktigRefactor.CSharp.Tool;

/// <param name="Name">The command's name, such as <c>rename</c>.</param>
/// <param name="Subject">The subject without the notation prefix, such as <c>Rename `Order.Totl` -> `Order.Total`</c>.</param>
/// <param name="Location">Where the refactoring was asked to act, as <c>line:column</c> or <c>line:column-line:column</c>.</param>
public record CommitDescription(string Name, string Subject, string Location);
