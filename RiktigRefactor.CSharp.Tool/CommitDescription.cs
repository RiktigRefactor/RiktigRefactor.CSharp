namespace RiktigRefactor.CSharp.Tool;

/// <param name="Name">The command's name, such as <c>rename</c>.</param>
/// <param name="Subject">The subject without the notation prefix, such as <c>rename `Order.Totl` -> `Order.Total`</c>.</param>
/// <param name="Location">Where the refactoring was asked to act, as <c>line:column</c> or <c>line:column-line:column</c>.</param>
/// <param name="Options">What the command was given beyond the location, such as <c>Totl -> Total</c>, or empty.</param>
public record CommitDescription(string Name, string Subject, string Location, string Options);
