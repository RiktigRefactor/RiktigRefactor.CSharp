using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalConsolidateConditionalFragmentsCaseTests
{
    // `await using` disposes at the end of the branch too.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    public Task AwaitUsingDeclaration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/await-using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The `if` is the body of a loop, without braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task BodyOfLoop()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/body-of-loop")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // One branch ends with a `return` instead of the statement.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BranchReturns()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/branch-returns")
            .ExpectRefusal("branches-end-differently")
            .NaiveShouldFail()
            .RunAsync();

    // Un-indenting the second line of the argument changes the text that the call passes.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The copies pass different texts, so the kept one can not take the place of both.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionSpacedDifferently()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/caller-argument-expression-spaced-differently")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The statement would also run when no branch does.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ChainWithoutElse()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/chain-without-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The cursor is not on the first `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorOnElseIf()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/cursor-on-else-if")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Only one copy has the comment.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task DifferentComments()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/different-comments")
            .ExpectRefusal("comment-would-be-lost")
            .RunAsync();

    // Another configuration may have another branch.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInBranch()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/directive-in-branch")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The declaration has two labels.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledAwaitUsingDeclaration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/labeled-await-using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The duplicate has a label.
    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledStatement()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/labeled-statement")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // A label before the declaration does not change when the branch disposes.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledUsingDeclaration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/labeled-using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The delegates of the two lambdas are not equal; those of one are.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §10.7.1 General")]
    public Task Lambda()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/lambda")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The same name is a field in the last branch, and a variable in the first.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §7.6.2.2 Hiding through nesting")]
    public Task LastBranchUsesField()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/last-branch-uses-field")
            .ExpectRefusal("branches-end-differently")
            .NaiveShouldFail()
            .RunAsync();

    // The duplicate declares a variable, whose scope would become larger.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §7.6 Scopes")]
    public Task LocalDeclaration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/local-declaration")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // The duplicate is a local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/local-function")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // Each copy uses a variable of its own branch.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task LocalOfBranch()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/local-of-branch")
            .ExpectRefusal("branches-end-differently")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, the `if` is the body of a loop, which the statement would leave.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task LoopAroundIfInOtherConfiguration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/loop-around-if-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The statement would also run when no branch does.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NoElse()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/no-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The statement shares its line with the braces.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task OneLineBranches()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/one-line-branches")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // An `out var` of the duplicate declares a variable into the branch.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    [Spec("C# spec §7.6 Scopes")]
    public Task OutVariable()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/out-variable")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // An `is` pattern in the duplicate declares a variable into the branch.
    [Fact]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    [Spec("C# spec §7.6 Scopes")]
    public Task PatternVariable()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/pattern-variable")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // The `else if` declares a variable that has the name of a field.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task PatternVariableOfElseIf()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/pattern-variable-of-else-if")
            .ExpectRefusal("branches-end-differently")
            .NaiveShouldFail()
            .RunAsync();

    // A query makes delegates too.
    [Fact]
    [Spec("C# spec §12.23.3 Query expression translation")]
    public Task Query()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/query")
            .ExpectRefusal("method-identity-observable")
            .RunAsync();

    // One branch has no braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnbracedBranch()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/unbraced-branch")
            .ExpectRefusal("branches-end-differently")
            .RunAsync();

    // The branch disposes after the statement; moved, the statement would run after the disposal.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    public Task UsingDeclaration()
        => ConsolidateConditionalFragmentsCase.InDirectory("refuse/using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();
}
