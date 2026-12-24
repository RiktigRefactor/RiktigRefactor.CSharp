using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ReturnFromEachBranchCaseTests
{
    // In another configuration, the branch does not end with the assignment.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task AssignmentInOtherConfiguration()
        => ReturnFromEachBranchCase.InDirectory("refuse/assignment-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration, a `finally` reads the variable after the `return`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.11 The try statement")]
    public Task FinallyInOtherConfiguration()
        => ReturnFromEachBranchCase.InDirectory("refuse/finally-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A label before the declaration does not change when it disposes.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task LabeledUsingDeclaration()
        => ReturnFromEachBranchCase.InDirectory("refuse/labeled-using-declaration")
            .ExpectRefusal("observable-after-return")
            .RunAsync();

    // The example from the specification: an earlier assignment that a branch still reads stays, and the last assignment of each branch becomes a return.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task Score()
        => ReturnFromEachBranchCase.InDirectory("basic/score")
            .RunAsync();

    // The cursor on the target of a branch's last assignment finds the same chain and return.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task CursorOnAssignment()
        => ReturnFromEachBranchCase.InDirectory("basic/cursor-on-assignment")
            .RunAsync();

    // An ordinary value parameter is a local variable of the method, so its assignments can return directly.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task Parameter()
        => ReturnFromEachBranchCase.InDirectory("basic/parameter")
            .RunAsync();

    // Branches without braces are single statements, and the else-if chain is followed through its nested if statements.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task BracelessBranches()
        => ReturnFromEachBranchCase.InDirectory("basic/braceless-branches")
            .RunAsync();

    // The value's text is kept as it is, including line breaks, and a comment after the statement stays.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task MultilineValue()
        => ReturnFromEachBranchCase.InDirectory("basic/multiline-value")
            .RunAsync();

    // The trace shows the value expressions and the statements before them still run in the same order, the same number of times.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task EvaluationOrder()
        => ReturnFromEachBranchCase.InDirectory("basic/evaluation-order")
            .RunAsync();

    // The return leaves the loop, as it did after the chain.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task InsideLoop()
        => ReturnFromEachBranchCase.InDirectory("basic/inside-loop")
            .RunAsync();

    // The value is converted to long by the assignment before, and by the return after, so the result is the same.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task ImplicitNumericConversion()
        => ReturnFromEachBranchCase.InDirectory("basic/implicit-numeric-conversion")
            .RunAsync();

    // A variable declared in a local function is a local of that function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => ReturnFromEachBranchCase.InDirectory("basic/local-function")
            .RunAsync();

    // Statements before the last assignment of a branch stay and still run.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task OtherBranchStatementsStay()
        => ReturnFromEachBranchCase.InDirectory("basic/other-branch-statements-stay")
            .RunAsync();

    // The return is not right after an if statement.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task NoIfBeforeReturn()
        => ReturnFromEachBranchCase.InDirectory("refuse/no-if-before-return")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // A field stays assigned after the method; another method could read it.
    [Fact]
    [Spec("C# spec §15.5 Fields")]
    public Task Field()
        => ReturnFromEachBranchCase.InDirectory("refuse/field")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The caller sees the assignment through the reference.
    [Fact]
    [Spec("C# spec §15.6.2.4 Reference parameters")]
    public Task RefParameter()
        => ReturnFromEachBranchCase.InDirectory("refuse/ref-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The outer function reads the variable after the local function returns.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task EnclosingFunctionVariable()
        => ReturnFromEachBranchCase.InDirectory("refuse/enclosing-function-variable")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Without an else, the variable keeps its earlier value on the path that does not assign.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task NoElse()
        => ReturnFromEachBranchCase.InDirectory("refuse/no-else")
            .ExpectRefusal("branches-do-not-assign")
            .NaiveShouldFail()
            .RunAsync();

    // The else branch ends with a call after its assignment.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task BranchEndsWithOtherStatement()
        => ReturnFromEachBranchCase.InDirectory("refuse/branch-ends-with-other-statement")
            .ExpectRefusal("branches-do-not-assign")
            .NaiveShouldFail()
            .RunAsync();

    // The branch reads the old value, so returning only the right side would change the result.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task CompoundAssignment()
        => ReturnFromEachBranchCase.InDirectory("refuse/compound-assignment")
            .ExpectRefusal("branches-do-not-assign")
            .NaiveShouldFail()
            .RunAsync();

    // An else block that holds another if is not followed.
    [Fact]
    [Spec("C# spec §13.10.2 The if statement")]
    public Task NestedIfInElse()
        => ReturnFromEachBranchCase.InDirectory("refuse/nested-if-in-else")
            .ExpectRefusal("branches-do-not-assign")
            .NaiveShouldFail()
            .RunAsync();

    // Deleting the line would delete the closing brace sharing it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnOnSharedLine()
        => ReturnFromEachBranchCase.InDirectory("refuse/return-on-shared-line")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The method returns long, so the return would convert the value from its own type, not from the variable's.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task ReturnTypeDiffers()
        => ReturnFromEachBranchCase.InDirectory("refuse/return-type-differs")
            .ExpectRefusal("return-conversion-differs")
            .RunAsync();

    // A lambda has no natural type for an object return, so the value would not compile there.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaNeedsReturnType()
        => ReturnFromEachBranchCase.InDirectory("refuse/lambda-needs-return-type")
            .ExpectRefusal("return-conversion-differs")
            .NaiveShouldFail()
            .RunAsync();

    // An async method returns a task, not the variable's type.
    [Fact]
    [Spec("C# spec §15.15 Async functions")]
    public Task AsyncMethod()
        => ReturnFromEachBranchCase.InDirectory("refuse/async-method")
            .ExpectRefusal("return-conversion-differs")
            .RunAsync();

    // A lambda created before the if reads the variable after the method returns.
    [Fact]
    [Spec("C# spec §12.19.6 Outer variables")]
    public Task CapturedByLambda()
        => ReturnFromEachBranchCase.InDirectory("refuse/captured-by-lambda")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A local function that outlives the call reads the variable.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task CapturedByLocalFunction()
        => ReturnFromEachBranchCase.InDirectory("refuse/captured-by-local-function")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A ref argument lets other code write the variable, so the value could change without an assignment.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task PassedByRef()
        => ReturnFromEachBranchCase.InDirectory("refuse/passed-by-ref")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // The finally block reads the variable after the return value is computed.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task TryFinally()
        => ReturnFromEachBranchCase.InDirectory("refuse/try-finally")
            .ExpectRefusal("observable-after-return")
            .NaiveShouldFail()
            .RunAsync();

    // Disposal runs after the return value is computed.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingStatement()
        => ReturnFromEachBranchCase.InDirectory("refuse/using-statement")
            .ExpectRefusal("observable-after-return")
            .RunAsync();

    // A using declaration disposes after the return value is computed.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclaration()
        => ReturnFromEachBranchCase.InDirectory("refuse/using-declaration")
            .ExpectRefusal("observable-after-return")
            .RunAsync();

    // A pointer keeps the address of the variable.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    public Task AliasedInParentheses()
        => ReturnFromEachBranchCase.InDirectory("refuse/aliased-in-parentheses")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // A comment between the target and the value is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInsideAssignment()
        => ReturnFromEachBranchCase.InDirectory("basic/comment-inside-assignment")
            .RunAsync();

    // The comment goes away with the `return`, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentOnReturn()
        => ReturnFromEachBranchCase.InDirectory("basic/comment-on-return")
            .RunAsync();

    // Another configuration would use the variable after the change, which then has no value.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegionMentionsVariable()
        => ReturnFromEachBranchCase.InDirectory("refuse/preprocessor-region-mentions-variable")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Another configuration has a statement after the `if`, which would no longer run.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegionOtherElse()
        => ReturnFromEachBranchCase.InDirectory("refuse/preprocessor-region-other-else")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The directive before the `return` would go with it.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task PreprocessorRegionPragmaAtReturn()
        => ReturnFromEachBranchCase.InDirectory("refuse/preprocessor-region-pragma-at-return")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The compiler could infer another type for a lambda with other `return` statements.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task NotLocalVariableInLambda()
        => ReturnFromEachBranchCase.InDirectory("refuse/not-local-variable-in-lambda")
            .ExpectRefusal("not-local-variable")
            .RunAsync();
}
