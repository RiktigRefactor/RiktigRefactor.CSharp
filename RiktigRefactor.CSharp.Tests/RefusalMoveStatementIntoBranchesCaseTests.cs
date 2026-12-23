using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalMoveStatementIntoBranchesCaseTests
{
    // The statement comes after a loop.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task AfterLoop()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/after-loop")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A member of an anonymous type can not be checked in a second copy.
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task AnonymousTypeMember()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/anonymous-type-member")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Indenting the second line of the argument changes the text that the call passes.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The statement also runs when no branch does.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ChainWithoutElse()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/chain-without-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The innermost statement at the cursor is in the block of the one after the `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorInNestedStatement()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/cursor-in-nested-statement")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Another configuration may have a statement in between.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveBetween()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/directive-between")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Another configuration may have another branch.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInBranch()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/directive-in-branch")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The statement has an `else` in another configuration, which would stay behind.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseInOtherConfiguration()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/else-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // No branch can reach the statement, so moving it would delete it.
    [Fact]
    [Spec("C# spec §13.2 End points and reachability")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task EveryBranchLeaves()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/every-branch-leaves")
            .ExpectRefusal("unsupported-if")
            .RunAsync();

    // A label can not be in every branch.
    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledStatement()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/labeled-statement")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // A label before the declaration does not change when the branch disposes.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledUsingDeclaration()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/labeled-using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The delegates of one lambda are equal; those of two are not.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §10.7.1 General")]
    public Task Lambda()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/lambda")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The statement declares a variable, whose scope would shrink.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §7.6 Scopes")]
    public Task LocalDeclaration()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/local-declaration")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // The statement is a local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/local-function")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // A branch has a local function with the name of the method that the statement calls.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionOfBranch()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/local-function-of-branch")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A branch has a variable with the name of the field that the statement assigns.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §7.6.2.2 Hiding through nesting")]
    public Task LocalNamedLikeAssignedField()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/local-named-like-assigned-field")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The last branch, whose copy keeps the original text, has such a variable.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §7.6.2.2 Hiding through nesting")]
    public Task LocalNamedLikeAssignedFieldInLastBranch()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/local-named-like-assigned-field-in-last-branch")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, the `if` is the body of a loop, which the statement would join.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task LoopAroundIfInOtherConfiguration()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/loop-around-if-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The statement also runs when no branch does.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NoElse()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/no-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The closing braces share their lines with other code.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task OneLineBranches()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/one-line-branches")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // An `out var` of the statement declares a variable that later code could use.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    [Spec("C# spec §7.6 Scopes")]
    public Task OutVariable()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/out-variable")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // An `is` pattern in the statement declares a variable that later code could use.
    [Fact]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    [Spec("C# spec §7.6 Scopes")]
    public Task PatternVariable()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/pattern-variable")
            .ExpectRefusal("declaration-escapes")
            .RunAsync();

    // An `else if` declares a variable with the name of the field, which its branch and those after it see.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task PatternVariableOfElseIf()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/pattern-variable-of-else-if")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The statement shares its line with another.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task SharesLine()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/shares-line")
            .ExpectRefusal("unsupported-layout")
            .RunAsync();

    // A branch that would get a copy has no braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnbracedBranch()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/unbraced-branch")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The branch disposes before the statement; moved, the statement would run before the disposal.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    public Task UsingDeclaration()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // A `using` declaration would dispose at the end of the branch.
    [Fact]
    [Spec("C# spec §13.14.2 Using declaration")]
    public Task UsingDeclarationAsStatement()
        => MoveStatementIntoBranchesCase.InDirectory("refuse/using-declaration-as-statement")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();
}
