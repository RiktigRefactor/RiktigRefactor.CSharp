using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class CommitMessagesTests
{
    [Theory]
    [InlineData("rename", "Rename")]
    [InlineData("extract-iife", "Extract IIFE")]
    [InlineData("split-and-condition", "Split And-Condition")]
    [InlineData("convert-to-instance-method", "Convert to Instance Method")]
    [InlineData("move-statement-into-branches", "Move Statement into Branches")]
    [InlineData("replace-parameter-with-value", "Replace Parameter with Value")]
    [InlineData("extract-object-from-arguments", "Extract Object from Arguments")]
    public void TheBodyNamesTheRefactoringInTitleCase(string commandName, string title)
    {
        var message = CommitMessages.Build(new CommitDescription(commandName, "Subject", "1:1", string.Empty), "Order.cs", 1);

        Assert.Equal($"Behavior-preserving {title} in 1 file.", message.Body);
    }
}
