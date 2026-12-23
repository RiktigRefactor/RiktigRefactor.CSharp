using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalJoinNestedIfsCaseTests
{
    // Un-indenting the second line of the argument changes the text that the call passes.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => JoinNestedIfsCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // A comment after the inner `if` would have no place.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAfterInnerIf()
        => JoinNestedIfsCase.InDirectory("refuse/comment-after-inner-if")
            .ExpectRefusal("comment-would-be-lost")
            .RunAsync();

    // A comment between the headers would have no place.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentBetweenHeaders()
        => JoinNestedIfsCase.InDirectory("refuse/comment-between-headers")
            .ExpectRefusal("comment-would-be-lost")
            .RunAsync();

    // A constant condition decides what the compiler finds reachable.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    [Spec("C# spec §13.2 End points and reachability")]
    public Task ConstantCondition()
        => JoinNestedIfsCase.InDirectory("refuse/constant-condition")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // A condition converts to `bool` with an operator of its type.
    [Fact]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    [Spec("C# spec §12.17 Conditional logical operators")]
    public Task ConvertedCondition()
        => JoinNestedIfsCase.InDirectory("refuse/converted-condition")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // The body of the inner `if` is not an `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorOnInnerIf()
        => JoinNestedIfsCase.InDirectory("refuse/cursor-on-inner-if")
            .ExpectRefusal("unsupported-if")
            .RunAsync();

    // Another configuration may have another body.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DirectiveInBody()
        => JoinNestedIfsCase.InDirectory("refuse/directive-in-body")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The run-time binder chooses the operators of a `dynamic` condition, and `&&` asks it for others.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    [Spec("C# spec §12.17.3 User-defined conditional logical operators")]
    public Task DynamicCondition()
        => JoinNestedIfsCase.InDirectory("refuse/dynamic-condition")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has an `else`, which would also run when only the inner condition is false.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseInOtherConfiguration()
        => JoinNestedIfsCase.InDirectory("refuse/else-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The `else` of the inner `if` would run when the outer condition is false too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task InnerElse()
        => JoinNestedIfsCase.InDirectory("refuse/inner-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // A label on the inner `if` would have no place.
    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task LabeledInnerIf()
        => JoinNestedIfsCase.InDirectory("refuse/labeled-inner-if")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The `else` of the outer `if` would run when the inner condition is false too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task OuterElse()
        => JoinNestedIfsCase.InDirectory("refuse/outer-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // A `#pragma` is a directive too.
    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task PragmaBetweenIfs()
        => JoinNestedIfsCase.InDirectory("refuse/pragma-between-ifs")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The outer body does something else too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task StatementAfterInnerIf()
        => JoinNestedIfsCase.InDirectory("refuse/statement-after-inner-if")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The `else` after two headers belongs to the inner `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnbracedElse()
        => JoinNestedIfsCase.InDirectory("refuse/unbraced-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // Each `if` calls `operator true` of its condition; `&&` calls `operator false` and `&`.
    [Fact]
    [Spec("C# spec §12.17.3 User-defined conditional logical operators")]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task UserDefinedTrue()
        => JoinNestedIfsCase.InDirectory("refuse/user-defined-true")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // Each round has its own variable for its lambda; joined, a jump back would reuse one.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task VariableCapturedWithGoto()
        => JoinNestedIfsCase.InDirectory("refuse/variable-captured-with-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A block in a later `if` declares a variable with the same name, which would clash.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task VariableDeclaredByLaterIf()
        => JoinNestedIfsCase.InDirectory("refuse/variable-declared-by-later-if")
            .ExpectRefusal("variable-scope")
            .NaiveShouldFail()
            .RunAsync();

    // The outer condition reads a field with the name of the variable.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task VariableNamedInOuterCondition()
        => JoinNestedIfsCase.InDirectory("refuse/variable-named-in-outer-condition")
            .ExpectRefusal("variable-scope")
            .NaiveShouldFail()
            .RunAsync();

    // Code after the `if` assigns a field with the name of the variable, which would capture it.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §7.6.2.2 Hiding through nesting")]
    public Task VariableNamedLikeAssignedField()
        => JoinNestedIfsCase.InDirectory("refuse/variable-named-like-assigned-field")
            .ExpectRefusal("variable-scope")
            .NaiveShouldFail()
            .RunAsync();
}
