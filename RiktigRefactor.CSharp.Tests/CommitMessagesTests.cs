using System.Reflection;
using RiktigRefactor.CSharp.Protocol;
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
    [InlineData("introduce-parameter", "Introduce Parameter")]
    [InlineData("replace-condition-with-known-value", "Replace Condition with Known Value")]
    [InlineData("introduce-empty-conditional", "Introduce Empty Conditional")]
    [InlineData("remove-unused-returned-value", "Remove Unused Returned Value")]
    [InlineData("change-comment", "Change Comment")]
    public void TheBodyNamesTheRefactoringInTitleCase(string commandName, string title)
    {
        var message = CommitMessages.Build(new CommitDescription(commandName, "Subject", "1:1"), NoOptions, "Order.cs", 1, []);

        Assert.Equal($"Behavior-preserving {title} in 1 file.", message.Body);
    }

    [Fact]
    public void AResultThatReliesOnAnAllowOptionSaysThatBehaviorMayChange()
    {
        var message = CommitMessages.Build(new CommitDescription("make-method-static", "Make Static `Order.Total`", "1:1"), NoOptions, "Order.cs", 2, Warnings(WarningCodes.CallerInfoChanged));

        Assert.Equal("! r Make Static `Order.Total`", message.Subject);
        Assert.Equal("Make Method Static in 2 files.\nBehavior may change: relied on allowCallerInfoChanges.", message.Body);
    }

    [Fact]
    public void AChangeOfCommentsOnlyHasTheIntentionC()
    {
        var description = new CommitDescription("remove-comment", "Remove Comment in `Order.Total`", "1:1-1:9") { ChangesOnlyComments = true };

        var proven = CommitMessages.Build(description, NoOptions, "Order.cs", 1, Warnings(WarningCodes.ToolMayReadComment, WarningCodes.ToolMayReadComment));
        var allowed = CommitMessages.Build(description, NoOptions, "Order.cs", 1, Warnings(WarningCodes.CallerInfoChanged));

        Assert.Equal((". c Remove Comment in `Order.Total`", "Behavior-preserving Remove Comment in 1 file.\nOther tools may be affected: warned tool-may-read-comment."), (proven.Subject, proven.Body));
        Assert.Equal(("! c Remove Comment in `Order.Total`", "Remove Comment in 1 file.\nBehavior may change: relied on allowCallerInfoChanges."), (allowed.Subject, allowed.Body));
    }

    [Fact]
    public void ABatchThatAlsoChangesCodeHasTheIntentionR()
    {
        AppliedRefactoring comment = new(new CommitDescription("remove-comment", "Remove Comment in `Order`", "1:1-1:9") { ChangesOnlyComments = true }, NoOptions, "Order.cs", []);
        AppliedRefactoring rename = new(new CommitDescription("rename", "Rename `Order.Totl` -> `Order.Total`", "3:3"), NoOptions, "Order.cs", []);

        Assert.StartsWith(". c ", CommitMessages.Build([comment, comment], 1).Subject, StringComparison.Ordinal);
        Assert.StartsWith(". r ", CommitMessages.Build([comment, rename], 1).Subject, StringComparison.Ordinal);
    }

    [Fact]
    public void AResultThatWarnsThatSomethingMayBreakNamesEachWarningOnceInAlphabeticalOrder()
    {
        var warnings = Warnings(WarningCodes.VisibleOutsideWorkspace, WarningCodes.CommentLost, WarningCodes.FrameworkMayUse, WarningCodes.VisibleOutsideWorkspace);

        var message = CommitMessages.Build(new CommitDescription("rename", "Rename `Order.Totl` -> `Order.Total`", "1:1"), NoOptions, "Order.cs", 7, warnings);

        Assert.Equal("! r Rename `Order.Totl` -> `Order.Total`", message.Subject);
        Assert.Equal("Rename in 7 files.\nBehavior may change: warned framework-may-use, visible-outside-workspace.", message.Body);
    }

    [Fact]
    public void AWarningAboutCodeOutsideTheWorkspaceAloneKeepsTheProvenPrefix()
    {
        var message = CommitMessages.Build(new CommitDescription("rename", "Subject", "1:1"), NoOptions, "Order.cs", 1, Warnings(WarningCodes.VisibleOutsideWorkspace));

        Assert.Equal(". r Subject", message.Subject);
        Assert.Equal("Behavior-preserving Rename in 1 file.\nCode outside the workspace may be affected: warned visible-outside-workspace.", message.Body);
    }

    [Fact]
    public void AWarningAboutCodeOutsideTheWorkspaceIsNamedWithTheOptionThatTheResultReliesOn()
    {
        var message = CommitMessages.Build(new CommitDescription("rename", "Subject", "1:1"), NoOptions, "Order.cs", 1, Warnings(WarningCodes.VisibleOutsideWorkspace, WarningCodes.CallerInfoChanged));

        Assert.Equal("Rename in 1 file.\nBehavior may change: relied on allowCallerInfoChanges; warned visible-outside-workspace.", message.Body);
    }

    [Fact]
    public void AResultThatReliesOnAnOptionAndWarnsNamesBoth()
    {
        var message = CommitMessages.Build(new CommitDescription("rename", "Subject", "1:1"), NoOptions, "Order.cs", 1, Warnings(WarningCodes.NameTextChanged, WarningCodes.DynamicAccess));

        Assert.Equal("Rename in 1 file.\nBehavior may change: relied on allowDynamicAccess, allowNameTextChanges; warned dynamic-access.", message.Body);
    }

    [Theory]
    [InlineData("allowReflectionAccess", "allowReflectionAccess")]
    [InlineData("allowDynamicAccess", "allowDynamicAccess")]
    [InlineData("allowReflectionAccess allowDynamicAccess", "allowDynamicAccess")]
    [InlineData("allowReflectionAccess allowDynamicBindingAccess", "allowReflectionAccess")]
    public void NamesTheOptionForOneKindOfDynamicAccessWhenThatAllowedIt(string given, string named)
    {
        var warning = new Warning(WarningCodes.DynamicAccess, "Message", null) { AllowedBy = "allowReflectionAccess" };

        var message = CommitMessages.Build(new CommitDescription("rename", "Subject", "1:1"), given.Split(' ').ToDictionary(option => option, _ => (object)true), "Order.cs", 1, [warning]);

        Assert.Equal($"Rename in 1 file.\nBehavior may change: relied on {named}; warned dynamic-access.", message.Body);
    }

    [Theory]
    [InlineData(WarningCodes.CommentLost)]
    [InlineData(WarningCodes.CommitFailed)]
    [InlineData(WarningCodes.AccessibilityWidened)]
    [InlineData(WarningCodes.TargetCreated)]
    public void AWarningAboutSomethingElseKeepsTheProvenPrefix(string code)
    {
        var message = CommitMessages.Build(new CommitDescription("rename", "Subject", "1:1"), NoOptions, "Order.cs", 1, Warnings(code));

        Assert.Equal((". r Subject", "Behavior-preserving Rename in 1 file."), (message.Subject, message.Body));
    }

    [Fact]
    public void EveryWarningCodeHasAKind()
    {
        var codes = typeof(WarningCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);

        Assert.Equal(codes.Order(StringComparer.Ordinal), WarningKinds.All.Select(kind => kind.Code).Order(StringComparer.Ordinal));
    }

    static Warning[] Warnings(params string[] codes) => [.. codes.Select(code => new Warning(code, "Message", null))];
}
