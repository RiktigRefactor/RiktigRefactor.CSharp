using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class CommitMessagesTests
{
    static readonly Dictionary<string, object> NoOptions = [];

    [Theory]
    [InlineData("rename", "Rename")]
    [InlineData("extract-iife", "Extract IIFE")]
    [InlineData("split-and-condition", "Split And-Condition")]
    [InlineData("convert-to-instance-method", "Convert to Instance Method")]
    [InlineData("move-statement-into-branches", "Move Statement into Branches")]
    [InlineData("replace-parameter-with-value", "Replace Parameter with Value")]
    [InlineData("extract-object-from-arguments", "Extract Object from Arguments")]
    [InlineData("reorder-parameters", "Reorder Parameters")]
    public void TheBodyNamesTheRefactoringInTitleCase(string commandName, string title)
    {
        var message = CommitMessages.Build(new CommitDescription(commandName, "Subject", "1:1"), NoOptions, "Order.cs", 1, []);

        Assert.Equal($"Behavior-preserving {title} in 1 file.", message.Body);
    }

    [Fact]
    public void AResultThatReliesOnAnAllowOptionSaysThatBehaviorMayChange()
    {
        var message = CommitMessages.Build(new CommitDescription("make-method-static", "Make Static `Order.Total`", "1:1"), NoOptions, "Order.cs", 2, ["allowCallerInfoChanges"]);

        Assert.Equal("! r Make Static `Order.Total`", message.Subject);
        Assert.Equal("Make Method Static in 2 files.\nBehavior may change: relied on allowCallerInfoChanges.", message.Body);
    }
}
