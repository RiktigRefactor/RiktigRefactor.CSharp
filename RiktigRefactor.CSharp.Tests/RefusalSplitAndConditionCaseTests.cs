using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalSplitAndConditionCaseTests
{
    // In another configuration, a call around the `if` receives its text.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task ArgumentAroundIfInOtherConfiguration()
        => SplitAndConditionCase.InDirectory("refuse/argument-around-if-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration, which has no braces around the `if`, the assignment after it is in the scope of the variable.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §7.7 Scopes")]
    public Task BracesInOneConfiguration()
        => SplitAndConditionCase.InDirectory("refuse/braces-in-one-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Indenting the second line of the argument changes the text that the call passes.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => SplitAndConditionCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // A comment between the operands would have no place.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInCondition()
        => SplitAndConditionCase.InDirectory("refuse/comment-in-condition")
            .ExpectRefusal("comment-would-be-lost")
            .RunAsync();

    // A constant operand decides what the compiler finds reachable.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task ConstantOperand()
        => SplitAndConditionCase.InDirectory("refuse/constant-operand")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // An operand converts to `bool` with an operator of its type.
    [Fact]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    [Spec("C# spec §12.17 Conditional logical operators")]
    public Task ConvertedOperand()
        => SplitAndConditionCase.InDirectory("refuse/converted-operand")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // The cursor is in the body.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorOffIf()
        => SplitAndConditionCase.InDirectory("refuse/cursor-off-if")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // Another configuration may have another body.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInBody()
        => SplitAndConditionCase.InDirectory("refuse/directive-in-body")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The run-time binder chooses the operators of a `dynamic` operand, and nesting asks it for others.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    [Spec("C# spec §12.17.3 User-defined conditional logical operators")]
    public Task DynamicOperand()
        => SplitAndConditionCase.InDirectory("refuse/dynamic-operand")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The `else` after an `else if` would have to run when either condition is false.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIfWithElse()
        => SplitAndConditionCase.InDirectory("refuse/else-if-with-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has an `else`, which would belong to the outer `if`.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseInOtherConfiguration()
        => SplitAndConditionCase.InDirectory("refuse/else-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The `else` would have to run when either condition is false.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task HasElse()
        => SplitAndConditionCase.InDirectory("refuse/has-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The condition has no `&&` to split.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NotAnd()
        => SplitAndConditionCase.InDirectory("refuse/not-and")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // The condition is an `||`; its second operand is an `&&`.
    [Fact]
    [Spec("C# spec §12.17.2 Boolean conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task OrWithAndInside()
        => SplitAndConditionCase.InDirectory("refuse/or-with-and-inside")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // A `#pragma` is a directive too.
    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task PragmaInBody()
        => SplitAndConditionCase.InDirectory("refuse/pragma-in-body")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The operators of the operands log which of them the condition calls: nesting calls others.
    [Fact]
    [Spec("C# spec §12.17.3 User-defined conditional logical operators")]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task UserDefinedAnd()
        => SplitAndConditionCase.InDirectory("refuse/user-defined-and")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // A pointer refers to a variable of the second operand.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    [Spec("C# spec §7.6 Scopes")]
    public Task VariableAliasedByPointer()
        => SplitAndConditionCase.InDirectory("refuse/variable-aliased-by-pointer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .RunAsync();

    // A `ref` local refers to a variable of the second operand.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    [Spec("C# spec §7.6 Scopes")]
    public Task VariableAliasedByRefLocal()
        => SplitAndConditionCase.InDirectory("refuse/variable-aliased-by-ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .RunAsync();

    // After the split, the assignment would mean the field instead of the variable.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §7.6.2.2 Hiding through nesting")]
    public Task VariableAssignedAfter()
        => SplitAndConditionCase.InDirectory("refuse/variable-assigned-after")
            .ExpectRefusal("variable-scope")
            .NaiveShouldFail()
            .RunAsync();

    // A jump back reuses the variable, so every lambda sees the last value; nested, each would have its own.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task VariableCapturedWithGoto()
        => SplitAndConditionCase.InDirectory("refuse/variable-captured-with-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, code after the `if` assigns the variable, and after the split it would assign the field.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §7.6 Scopes")]
    public Task VariableMentionedInLeftOutCode()
        => SplitAndConditionCase.InDirectory("refuse/variable-mentioned-in-left-out-code")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A local function assigns the variable; after the split, it would assign the field.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task VariableNamedInLocalFunction()
        => SplitAndConditionCase.InDirectory("refuse/variable-named-in-local-function")
            .ExpectRefusal("variable-scope")
            .NaiveShouldFail()
            .RunAsync();
}
